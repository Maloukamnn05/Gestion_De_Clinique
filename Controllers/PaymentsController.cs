using System.Data;
using System.Security.Claims;
using Gestion_De_Clinique.Data;
using Gestion_De_Clinique.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gestion_De_Clinique.Controllers;

[Authorize(Roles = ClinicRoles.FinancialDirector + "," + ClinicRoles.Accountant + "," + ClinicRoles.BillingManager)]
public sealed class PaymentsController(ClinicDbContext db) : Controller
{
    public static readonly string[] Methods = ["Espèces", "Carte", "Virement", "Chèque", "Autre"];
    [HttpGet]
    public async Task<IActionResult> Index(int invoiceId)
    {
        var invoice = await db.Set<InvoiceRecord>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == invoiceId);
        if (invoice is null) return NotFound();
        var payments = await db.Set<ClinicPayment>().AsNoTracking().Where(x => x.InvoiceId == invoiceId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync();
        return View(new PaymentsPage(invoice, payments));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Record(int invoiceId, string reference, string method, decimal amount)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(reference) || reference.Trim().Length > 80 ||
            !Methods.Contains(method) || amount <= 0 || decimal.Round(amount, 2) != amount)
        {
            TempData["Error"] = "Vérifiez le montant, la référence et le mode de paiement.";
            return RedirectToAction(nameof(Index), new { invoiceId });
        }
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var invoice = await db.Set<InvoiceRecord>().FindAsync(invoiceId);
        if (invoice is null) return NotFound();
        if (invoice.Status == "Annulée" || amount > invoice.TotalAmount - invoice.PaidAmount)
        {
            TempData["Error"] = "Le paiement dépasse le solde ou la facture est annulée.";
            return RedirectToAction(nameof(Index), new { invoiceId });
        }
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        db.Set<ClinicPayment>().Add(new ClinicPayment { InvoiceId = invoiceId, Amount = amount, Reference = reference.Trim(),
            Method = method, CreatedAtUtc = DateTime.UtcNow, RecordedByUserId = userId });
        invoice.PaidAmount += amount;
        invoice.Status = invoice.PaidAmount >= invoice.TotalAmount ? "Réglée" : "Partiellement réglée";
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        NotificationsService.Add(db, userId, "Facturation", "Un paiement a été enregistré.", "facturation");
        try { await db.SaveChangesAsync(); await transaction.CommitAsync(); TempData["Success"] = "Paiement enregistré."; }
        catch (DbUpdateException) { await transaction.RollbackAsync(); TempData["Error"] = "Paiement non enregistré : référence déjà utilisée ou fiche modifiée."; }
        return RedirectToAction(nameof(Index), new { invoiceId });
    }
}
public sealed record PaymentsPage(InvoiceRecord Invoice, IReadOnlyList<ClinicPayment> Payments);
