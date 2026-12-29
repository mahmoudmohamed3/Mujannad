using Mujannad.Api.DTOs.Batches;
using Mujannad.Api.Entities;

namespace Mujannad.Api.Mapping;

public static class BatchMapping
{
    public static BatchResponse ToBatchResponse(this Batch batch)
    {
        return new BatchResponse(
            batch.Id,
            batch.Date,
            batch.CreatedAt,
            batch.UpdatedAt
        );
    }

    public static Batch ToBatch(this BatchRequest request)
    {
        return new Batch
        {
            Date = request.Date,
        };
    }
}
