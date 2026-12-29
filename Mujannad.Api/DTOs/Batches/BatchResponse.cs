namespace Mujannad.Api.DTOs.Batches;

public record BatchResponse(
    int Id,
    DateOnly Date,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
