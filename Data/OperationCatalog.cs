using System.Security.Claims;
using Gestion_De_Clinique.Models;

namespace Gestion_De_Clinique.Data;

public sealed record OperationField(string Name, string Label, string Kind, bool Required, int MaxLength, string[]? Options = null);
public sealed record OperationDefinition(string Key, string Title, string Pole, Type EntityType, string ReadRoles, string WriteRoles, string[] Statuses, OperationField[] Fields)
{
    public bool CanRead(ClaimsPrincipal user) => ReadRoles.Split(',').Any(user.IsInRole);
    public bool CanWrite(ClaimsPrincipal user) => WriteRoles.Split(',').Any(user.IsInRole);
    public bool HasPatient => Fields.Any(f => f.Kind == "patient");
}
public static class OperationCatalog
{
    public static readonly OperationDefinition[] All =
    [
        new("prescriptions", "Prescriptions", "medecine", typeof(PrescriptionRecord), ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ClinicRoles.DoctorRoles, ["Brouillon", "Validée", "Délivrée", "Annulée"],
            [new("PatientId", "Patient", "patient", true, 0), new("DoctorId", "Prescripteur", "doctor", true, 0), new("Medication", "Médicament", "text", true, 160), new("Directions", "Prescription saisie par le médecin", "textarea", true, 1500), new("IssuedOn", "Date de prescription", "date", true, 0)]),
        new("hospitalisations", "Hospitalisations", "soins", typeof(HospitalizationRecord), ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles + "," + ClinicRoles.Secretary, ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles + "," + ClinicRoles.Secretary, ["Admission prévue", "Hospitalisé", "Sorti", "Annulé"],
            [new("PatientId", "Patient", "patient", true, 0), new("BedId", "Chambre et lit", "bed", true, 0), new("AdmittedAt", "Admission", "datetime", true, 0), new("DischargedAt", "Sortie", "datetime", false, 0), new("Reason", "Motif administratif", "textarea", false, 500)]),
        new("chambres-lits", "Chambres et lits", "soins", typeof(BedRecord), ClinicRoles.CareRoles + "," + ClinicRoles.Secretary, ClinicRoles.CareRoles, ["Disponible", "Indisponible", "Maintenance"],
            [new("RoomNumber", "Numéro de chambre", "text", true, 160), new("BedNumber", "Numéro de lit", "text", true, 160), new("Ward", "Unité", "text", true, 160), new("BedType", "Type", "select", true, 15, ["Standard", "Soins intensifs", "Isolement"])]),
        new("urgences", "Urgences", "soins", typeof(EmergencyRecord), ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ["En attente", "En prise en charge", "Orienté", "Clôturé"],
            [new("PatientId", "Patient", "patient", true, 0), new("ArrivedAt", "Arrivée", "datetime", true, 0), new("Priority", "Priorité saisie par le soignant", "select", true, 11, ["Non évaluée", "Prioritaire", "Urgente", "Critique"]), new("Reason", "Motif", "textarea", true, 500), new("Orientation", "Orientation", "text", false, 160)]),
        new("laboratoire", "Laboratoire", "medecine", typeof(LabExamRecord), ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ["Demandé", "Prélèvement effectué", "Résultat saisi", "Annulé"],
            [new("PatientId", "Patient", "patient", true, 0), new("ExamName", "Analyse demandée", "text", true, 160), new("RequestedAt", "Date de demande", "datetime", true, 0), new("SampleReference", "Référence du prélèvement", "text", false, 100), new("Result", "Résultat saisi", "textarea", false, 1500)]),
        new("radiologie", "Radiologie", "medecine", typeof(ImagingRecord), ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ["Demandé", "Planifié", "Compte rendu saisi", "Annulé"],
            [new("PatientId", "Patient", "patient", true, 0), new("ExamName", "Examen demandé", "text", true, 160), new("ScheduledAt", "Date de l’examen", "datetime", false, 0), new("Report", "Compte rendu saisi", "textarea", false, 1500)]),
        new("pharmacie", "Pharmacie", "soins", typeof(DrugStockRecord), ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ClinicRoles.CareRoles, ["En stock", "En rupture", "Retiré"],
            [new("Medication", "Médicament", "text", true, 160), new("Batch", "Numéro de lot", "text", true, 160), new("Quantity", "Quantité disponible", "int", true, 0), new("AlertThreshold", "Seuil d’alerte", "int", true, 0), new("ExpiryDate", "Date d’expiration", "date", true, 0)]),
        new("bloc-operatoire", "Bloc opératoire", "medecine", typeof(SurgeryRecord), ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ClinicRoles.DoctorRoles + "," + ClinicRoles.CareRoles, ["Planifiée", "En cours", "Terminée", "Annulée"],
            [new("PatientId", "Patient", "patient", true, 0), new("DoctorId", "Médecin responsable", "doctor", true, 0), new("Procedure", "Intervention prévue", "text", true, 160), new("OperatingRoom", "Salle", "text", true, 160), new("StartsAt", "Début prévu", "datetime", true, 0), new("EndsAt", "Fin prévue", "datetime", true, 0)]),
        new("equipements", "Équipements", "administration", typeof(EquipmentRecord), ClinicRoles.Administrator, ClinicRoles.Administrator, ["Opérationnel", "Maintenance", "Hors service", "Retiré"],
            [new("AssetCode", "Code inventaire", "text", true, 160), new("Name", "Désignation", "text", true, 160), new("Location", "Localisation", "text", true, 160), new("LastMaintenance", "Dernière maintenance", "date", false, 0), new("NextMaintenance", "Prochaine maintenance", "date", false, 0)]),
        new("fournisseurs", "Fournisseurs et approvisionnement", "finances", typeof(SupplierOrderRecord), ClinicRoles.Accountant, ClinicRoles.Accountant, ["À commander", "Commandée", "Livrée", "Annulée"],
            [new("SupplierName", "Fournisseur", "text", true, 160), new("OrderNumber", "Référence commande", "text", true, 160), new("Item", "Article", "text", true, 160), new("Quantity", "Quantité", "positive", true, 0), new("TotalAmount", "Montant (MAD)", "decimal", true, 0), new("OrderedOn", "Date commande", "date", true, 0), new("Contact", "Contact fournisseur", "text", false, 200)]),
        new("facturation", "Facturation et paiements", "finances", typeof(InvoiceRecord), ClinicRoles.Accountant, ClinicRoles.Accountant, ["Émise", "Partiellement réglée", "Réglée", "Annulée"],
            [new("PatientId", "Patient", "patient", true, 0), new("InvoiceNumber", "Numéro facture", "text", true, 160), new("Description", "Prestation administrative", "text", true, 160), new("TotalAmount", "Total (MAD)", "decimal", true, 0), new("IssuedOn", "Date facture", "date", true, 0)]),
        new("assurances", "Assurances et mutuelles", "finances", typeof(InsuranceClaimRecord), ClinicRoles.Accountant, ClinicRoles.Accountant, ["À constituer", "Transmise", "Acceptée", "Refusée", "Remboursée"],
            [new("PatientId", "Patient", "patient", true, 0), new("InvoiceId", "Facture liée", "invoice", true, 0), new("Insurer", "Organisme assureur", "text", true, 160), new("ClaimReference", "Référence demande", "text", true, 160), new("RequestedAmount", "Montant demandé (MAD)", "decimal", true, 0), new("ReimbursedAmount", "Montant remboursé (MAD)", "decimal", true, 0), new("SubmittedOn", "Date de dépôt", "date", false, 0)]),
        new("plannings", "Plannings et gardes", "administration", typeof(ShiftRecord), string.Join(",", ClinicRoles.All), ClinicRoles.Administrator, ["Prévu", "Confirmé", "Effectué", "Annulé"],
            [new("StaffProfileId", "Membre du personnel", "staff", true, 0), new("ShiftType", "Type", "select", true, 10, ["Horaire", "Garde", "Permanence", "Congé"]), new("StartsAt", "Début", "datetime", true, 0), new("EndsAt", "Fin", "datetime", true, 0), new("Location", "Lieu", "text", false, 160)]),
    ];
    public static OperationDefinition? Find(string? key) => All.FirstOrDefault(m => m.Key == key);
}