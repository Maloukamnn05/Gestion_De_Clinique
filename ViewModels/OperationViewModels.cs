using Gestion_De_Clinique.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gestion_De_Clinique.ViewModels;

public sealed record OperationRow(int Id, string Status, string[] Values, DateTime UpdatedAtUtc);
public sealed record OperationListModel(OperationDefinition Definition, IReadOnlyList<OperationRow> Rows, bool CanWrite, string? Search, string? Status, int Page, bool HasNext);
public sealed record OperationInput(OperationField Field, string Value, IReadOnlyList<SelectListItem> Choices);
public sealed record OperationFormModel(OperationDefinition Definition, int Id, string Status, string Version, IReadOnlyList<OperationInput> Fields, bool CanWrite);
