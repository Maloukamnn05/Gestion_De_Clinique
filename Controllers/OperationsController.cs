using System.Data;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Gestion_De_Clinique.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize]
public sealed class OperationsController(ClinicDbContext db) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public Task<IActionResult> Index(string module, string? search, string? status, int page = 1) =>
        Dispatch(module, "list", 0, search, status, Math.Clamp(page, 1, 10000));

    [HttpGet]
    public Task<IActionResult> Create(string module) => Dispatch(module, "create");

    [HttpGet]
    public Task<IActionResult> Details(string module, int id) => Dispatch(module, "details", id);

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Save(string module, int id = 0) => Dispatch(module, "save", id);

    private Task<IActionResult> Dispatch(string module, string action, int id = 0, string? search = null, string? status = null, int page = 1)
    {
        var definition = OperationCatalog.Find(module);
        if (definition is null) return Task.FromResult<IActionResult>(NotFound());
        if (!definition.CanRead(User) || ((action == "create" || action == "save") && !definition.CanWrite(User)))
            return Task.FromResult<IActionResult>(Forbid());
        var method = typeof(OperationsController).GetMethod(nameof(Execute), BindingFlags.Instance | BindingFlags.NonPublic)!;
        return (Task<IActionResult>)method.MakeGenericMethod(definition.EntityType).Invoke(this, [definition, action, id, search, status, page])!;
    }

    private async Task<int?> CurrentDoctorId() => await db.StaffProfiles.Where(s => s.UserId == UserId && s.IsActive)
        .Select(s => s.DoctorId).FirstOrDefaultAsync();

    private async Task<IQueryable<T>> Scope<T>(OperationDefinition def) where T : class, IOperationRecord
    {
        IQueryable<T> query = db.Set<T>();
        if (def.HasPatient && ClinicRoles.IsDoctor(User))
        {
            var doctor = await CurrentDoctorId();
            if (doctor is null) return query.Where(x => false);
            query = query.Where(x => db.Appointments.Any(a => a.PatientId == EF.Property<int>(x, "PatientId") && a.DoctorId == doctor));
            if (def.Key == "prescriptions" || def.Key == "bloc-operatoire")
                query = query.Where(x => EF.Property<int>(x, "DoctorId") == doctor);
        }
        if (def.Key == "plannings" && !ClinicRoles.HrRoles.Split(',').Any(User.IsInRole))
            query = query.Where(x => db.StaffProfiles.Any(s => s.Id == EF.Property<int>(x, "StaffProfileId") && s.UserId == UserId));
        return query;
    }

    private async Task<IActionResult> Execute<T>(OperationDefinition def, string action, int id, string? search, string? status, int page)
        where T : class, IOperationRecord, new()
    {
        var query = await Scope<T>(def);
        if (action == "list")
        {
            if (def.Statuses.Contains(status)) query = query.Where(x => x.Status == status);
            // Search by reference or the first short textual field (never by clinical narrative).
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                if (int.TryParse(search, out int key)) query = query.Where(x => x.Id == key);
                else if (def.Fields.FirstOrDefault(f => f.Kind == "text") is { } field)
                    query = query.Where(x => EF.Property<string>(x, field.Name).Contains(search));
                else query = query.Where(x => false);
            }
            var items = await query.AsNoTracking().OrderByDescending(x => x.UpdatedAtUtc).ThenByDescending(x => x.Id)
                .Skip((page - 1) * 50).Take(51).ToListAsync();
            var choices = await Choices(def);
            List<int> occupiedBeds = def.Key == "chambres-lits" ? await db.Set<HospitalizationRecord>().Where(x => x.Status == "Hospitalisé").Select(x => x.BedId).ToListAsync() : [];
            var rows = items.Take(50).Select(x => new OperationRow(x.Id, x is BedRecord && occupiedBeds.Contains(x.Id) ? "Occupé" :
                x is DrugStockRecord drug && drug.Status != "Retiré" && drug.ExpiryDate.Date < DateTime.Today ? "Expiré" :
                x is DrugStockRecord stock && stock.Status != "Retiré" && stock.Quantity <= stock.AlertThreshold ? stock.Status + " · seuil atteint" : x.Status,
                def.Fields.Where(f => f.Kind != "textarea").Take(4).Select(f => Display(x, f, choices)).ToArray(), x.UpdatedAtUtc)).ToArray();
            return View("Index", new OperationListModel(def, rows, def.CanWrite(User), search, status, page, items.Count > 50));
        }
        var entity = id == 0 ? new T { Status = def.Statuses[0] } : await query.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null || (action == "details" && id <= 0)) return NotFound();
        if (action != "save") return View("Form", await Form(def, entity, def.CanWrite(User)));
        if (id < 0) return BadRequest();
        var form = await Request.ReadFormAsync();
        var posted = def.Fields.ToDictionary(f => f.Name, f => form[f.Name].ToString().Trim());
        var newStatus = form["Status"].ToString();
        if (!def.Statuses.Contains(newStatus)) ModelState.AddModelError("Status", "Sélectionnez un état valide.");
        else entity.Status = newStatus;
        foreach (var field in def.Fields) Bind(entity, field, posted[field.Name]);
        entity.UpdatedAtUtc = DateTime.UtcNow;
        if (id == 0) { entity.CreatedByUserId = UserId; entity.CreatedAtUtc = entity.UpdatedAtUtc; }
        else
        {
            var version = form["Version"].ToString();
            try
            {
                var bytes = Convert.FromBase64String(version);
                if (bytes.Length != 8) return BadRequest();
                db.Entry(entity).Property(x => x.RowVersion).OriginalValue = bytes;
            }
            catch (FormatException) { return BadRequest(); }
        }
        // Serializable transactions make overlap checks and dependent-state checks atomic.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (ModelState.IsValid) await Validate(def, entity);
        if (!ModelState.IsValid)
            return View("Form", await Form(def, entity, true, posted));
        if (id == 0) db.Set<T>().Add(entity);
        // Notifications carry no medical or financial data and are private to their recipient.
        NotificationsService.Add(db, UserId, def.Title, id == 0 ? "Un enregistrement a été créé." : "Un enregistrement a été mis à jour.", def.Key);
        if (entity is ShiftRecord shift)
        {
            var recipient = await db.StaffProfiles.Where(s => s.Id == shift.StaffProfileId).Select(s => s.UserId).FirstOrDefaultAsync();
            if (recipient is not null && recipient != UserId)
                NotificationsService.Add(db, recipient, "Planning", "Votre planning a été mis à jour.", def.Key);
        }
        try
        {
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Cette fiche a été modifiée entre-temps. Vérifiez la version actuelle.";
            return RedirectToAction(nameof(Details), new { module = def.Key, id });
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            ModelState.AddModelError("", "L’enregistrement est impossible : référence déjà utilisée, créneau occupé ou relation non valide.");
            return View("Form", await Form(def, entity, true, posted));
        }
        TempData["Success"] = "Enregistrement effectué.";
        return RedirectToAction(nameof(Index), new { module = def.Key });
    }

    private void Bind<T>(T entity, OperationField f, string raw)
    {
        var prop = typeof(T).GetProperty(f.Name)!;
        if (raw.Length == 0)
        {
            if (f.Required) ModelState.AddModelError(f.Name, "Ce champ est obligatoire.");
            else prop.SetValue(entity, null);
            return;
        }
        object? value = null;
        if (f.Kind is "text" or "textarea" or "select")
        {
            if (raw.Length <= f.MaxLength && (f.Options is null || f.Options.Contains(raw))) value = raw;
        }
        else if (f.Kind is "date" or "datetime")
        {
            if (DateTime.TryParseExact(raw, f.Kind == "date" ? "yyyy-MM-dd" : "yyyy-MM-ddTHH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)) value = date;
        }
        else if (f.Kind == "decimal")
        {
            if (decimal.TryParse(raw.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount)
                && amount >= 0 && amount <= 9999999999999999.99m && decimal.Round(amount, 2) == amount) value = amount;
        }
        else if (int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out int number)
                 && number >= (f.Kind == "int" ? 0 : 1)) value = number;
        if (value is null) ModelState.AddModelError(f.Name, "Valeur invalide.");
        else prop.SetValue(entity, value);
    }

    private async Task Validate<T>(OperationDefinition def, T entity) where T : class, IOperationRecord
    {
        foreach (var f in def.Fields)
        {
            if (typeof(T).GetProperty(f.Name)!.GetValue(entity) is not int key) continue;
            bool valid = f.Kind switch
            {
                "patient" => await db.Patients.AnyAsync(x => x.Id == key),
                "doctor" => await db.Doctors.AnyAsync(x => x.Id == key && x.IsActive),
                "bed" => await db.Set<BedRecord>().AnyAsync(x => x.Id == key),
                "invoice" => await db.Set<InvoiceRecord>().AnyAsync(x => x.Id == key),
                "staff" => await db.StaffProfiles.AnyAsync(x => x.Id == key && x.IsActive),
                _ => true
            };
            if (!valid) ModelState.AddModelError(f.Name, "La référence sélectionnée est invalide.");
            if (f.Kind == "patient" && ClinicRoles.IsDoctor(User))
            {
                var doctor = await CurrentDoctorId();
                if (doctor is null || !await db.Appointments.AnyAsync(a => a.DoctorId == doctor && a.PatientId == key))
                    ModelState.AddModelError(f.Name, "Patient non associé à votre agenda.");
            }
            if (f.Kind == "doctor" && ClinicRoles.IsDoctor(User) && key != await CurrentDoctorId())
                ModelState.AddModelError(f.Name, "Sélectionnez votre propre profil médecin.");
        }

        switch (entity)
        {
            case HospitalizationRecord h:
                if (h.DischargedAt < h.AdmittedAt || (h.Status == "Sorti" && h.DischargedAt is null))
                    ModelState.AddModelError("DischargedAt", "Indiquez une sortie postérieure à l’admission.");
                if (h.Status == "Hospitalisé" && (!await db.Set<BedRecord>().AnyAsync(b => b.Id == h.BedId && b.Status == "Disponible")
                    || await db.Set<HospitalizationRecord>().AnyAsync(x => x.Id != h.Id && x.Status == "Hospitalisé" && (x.BedId == h.BedId || x.PatientId == h.PatientId))))
                    ModelState.AddModelError("BedId", "Ce lit est indisponible ou le patient est déjà hospitalisé.");
                break;
            case BedRecord b when b.Status != "Disponible":
                if (await db.Set<HospitalizationRecord>().AnyAsync(x => x.BedId == b.Id && x.Status == "Hospitalisé"))
                    ModelState.AddModelError("Status", "Ce lit est actuellement occupé.");
                break;
            case SurgeryRecord s:
                if (s.EndsAt <= s.StartsAt) ModelState.AddModelError("EndsAt", "La fin doit suivre le début.");
                if (s.Status != "Annulée" && await db.Set<SurgeryRecord>().AnyAsync(x => x.Id != s.Id && x.Status != "Annulée" &&
                    (x.OperatingRoom == s.OperatingRoom || x.DoctorId == s.DoctorId || x.PatientId == s.PatientId) &&
                    x.StartsAt < s.EndsAt && x.EndsAt > s.StartsAt))
                    ModelState.AddModelError("StartsAt", "La salle, le médecin ou le patient a déjà une intervention sur ce créneau.");
                break;
            case ShiftRecord s:
                if (s.EndsAt <= s.StartsAt) ModelState.AddModelError("EndsAt", "La fin doit suivre le début.");
                if (s.Status != "Annulé" && await db.Set<ShiftRecord>().AnyAsync(x => x.Id != s.Id && x.StaffProfileId == s.StaffProfileId &&
                    x.Status != "Annulé" && x.StartsAt < s.EndsAt && x.EndsAt > s.StartsAt))
                    ModelState.AddModelError("StartsAt", "Ce membre a déjà un planning sur ce créneau.");
                break;
            case InvoiceRecord invoice:
                if (invoice.Id != 0 && await db.Set<InsuranceClaimRecord>().AnyAsync(c => c.InvoiceId == invoice.Id && (c.PatientId != invoice.PatientId || c.RequestedAmount > invoice.TotalAmount || invoice.Status == "Annulée")))
                    ModelState.AddModelError("PatientId", "La facture est associée à une demande d’assurance incompatible.");
                if (invoice.Id != 0 && invoice.PaidAmount > 0 && db.Entry(invoice).Property(x => x.PatientId).OriginalValue != invoice.PatientId)
                    ModelState.AddModelError("PatientId", "Le patient d’une facture ayant des paiements ne peut pas être modifié.");
                if (invoice.PaidAmount > invoice.TotalAmount) ModelState.AddModelError("PaidAmount", "Le paiement ne peut pas dépasser la facture.");
                if (invoice.Status != "Annulée")
                    invoice.Status = invoice.PaidAmount >= invoice.TotalAmount ? "Réglée" : invoice.PaidAmount > 0 ? "Partiellement réglée" : "Émise";
                else if (invoice.PaidAmount > 0) ModelState.AddModelError("Status", "Une facture avec paiement ne peut pas être annulée.");
                break;
            case InsuranceClaimRecord claim:
                var related = await db.Set<InvoiceRecord>().FindAsync(claim.InvoiceId);
                if (related is null || related.PatientId != claim.PatientId || related.Status == "Annulée" || claim.RequestedAmount > related.TotalAmount)
                    ModelState.AddModelError("InvoiceId", "La facture doit être valide, associée au patient et couvrir le montant demandé.");
                if (claim.ReimbursedAmount > claim.RequestedAmount) ModelState.AddModelError("ReimbursedAmount", "Le remboursement dépasse le montant demandé.");
                break;
            case DrugStockRecord drug:
                if (drug.Status != "Retiré") drug.Status = drug.Quantity == 0 ? "En rupture" : "En stock";
                break;
            case LabExamRecord lab when lab.Status == "Résultat saisi" && string.IsNullOrWhiteSpace(lab.Result):
                ModelState.AddModelError("Result", "Saisissez le résultat avant de clôturer.");
                break;
            case ImagingRecord imaging when imaging.Status == "Compte rendu saisi" && string.IsNullOrWhiteSpace(imaging.Report):
                ModelState.AddModelError("Report", "Saisissez le compte rendu.");
                break;
            case EquipmentRecord equipment when equipment.NextMaintenance < equipment.LastMaintenance:
                ModelState.AddModelError("NextMaintenance", "La prochaine maintenance doit suivre la précédente.");
                break;
        }
    }

    private async Task<Dictionary<string, IReadOnlyList<SelectListItem>>> Choices(OperationDefinition def)
    {
        var result = new Dictionary<string, IReadOnlyList<SelectListItem>>();
        foreach (var f in def.Fields)
        {
            List<SelectListItem> list = [];
            if (f.Options is not null) list.AddRange(f.Options.Select(o => new SelectListItem(o, o)));
            if (f.Kind == "patient")
            {
                var patients = db.Patients.AsNoTracking().AsQueryable();
                if (ClinicRoles.IsDoctor(User))
                {
                    var doctor = await CurrentDoctorId();
                    patients = patients.Where(p => doctor != null && p.Appointments.Any(a => a.DoctorId == doctor));
                }
                list.AddRange(await patients.OrderBy(x => x.LastName).Select(x => new SelectListItem(x.LastName + " " + x.FirstName, x.Id.ToString())).ToListAsync());
            }
            if (f.Kind == "doctor")
            {
                var doctors = db.Doctors.Where(x => x.IsActive);
                if (ClinicRoles.IsDoctor(User)) { var current = await CurrentDoctorId(); doctors = doctors.Where(x => x.Id == current); }
                list.AddRange(await doctors.OrderBy(x => x.LastName).Select(x => new SelectListItem(x.LastName + " " + x.FirstName, x.Id.ToString())).ToListAsync());
            }
            if (f.Kind == "bed") list.AddRange(await db.Set<BedRecord>().OrderBy(x => x.RoomNumber)
                .Select(x => new SelectListItem(x.RoomNumber + " / " + x.BedNumber + " — " + x.Status, x.Id.ToString())).ToListAsync());
            if (f.Kind == "invoice") list.AddRange(await db.Set<InvoiceRecord>().OrderBy(x => x.InvoiceNumber)
                .Select(x => new SelectListItem(x.InvoiceNumber, x.Id.ToString())).ToListAsync());
            if (f.Kind == "staff")
            {
                var staff = db.StaffProfiles.AsQueryable();
                if (!ClinicRoles.HrRoles.Split(',').Any(User.IsInRole)) staff = staff.Where(s => s.UserId == UserId);
                list.AddRange(await staff.OrderBy(x => x.LastName)
                    .Select(x => new SelectListItem(x.LastName + " " + x.FirstName, x.Id.ToString())).ToListAsync());
            }
            result[f.Name] = list;
        }
        return result;
    }
    private static string Value<T>(T entity, OperationField f)
    {
        var value = typeof(T).GetProperty(f.Name)!.GetValue(entity);
        if (value is DateTime d) return d == default ? "" : d.ToString(f.Kind == "date" ? "yyyy-MM-dd" : "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
        return value is int n && n == 0 && (f.Kind is "patient" or "doctor" or "bed" or "invoice" or "staff") ? "" : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
    }
    private static string Display<T>(T entity, OperationField f, Dictionary<string, IReadOnlyList<SelectListItem>> choices)
    {
        var raw = Value(entity, f);
        return choices[f.Name].FirstOrDefault(x => x.Value == raw)?.Text ??
            (f.Kind == "datetime" ? raw.Replace('T', ' ') : raw);
    }
    private async Task<OperationFormModel> Form<T>(OperationDefinition def, T entity, bool write, Dictionary<string, string>? posted = null)
        where T : IOperationRecord
    {
        var choices = await Choices(def);
        return new(def, entity.Id, entity.Status, Convert.ToBase64String(entity.RowVersion),
            def.Fields.Select(f => new OperationInput(f, posted?.GetValueOrDefault(f.Name) ?? Value(entity, f), choices[f.Name])).ToArray(), write);
    }
}
