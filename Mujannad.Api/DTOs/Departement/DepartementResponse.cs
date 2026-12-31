namespace Mujannad.Api.DTOs.Departement;

public record DepartementResponse
(
    int Id,
    string Name,
    DepartementType Type,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
