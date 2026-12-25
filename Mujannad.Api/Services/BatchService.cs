using Microsoft.EntityFrameworkCore;
using Mujannad.Api.Common.ResultPattern;
using Mujannad.Api.Common.ResultPattern.Errors;
using Mujannad.Api.Data;
using Mujannad.Api.DTOs.Batches;
using Mujannad.Api.Entities;
using Mujannad.Api.Mapping;

namespace Mujannad.Api.Services;

public class BatchService (ApplicationDbContext context) : IBatchService
{

    public async Task<Result<BatchResponse>> CreateAsync(CreateBatchRequest request, CancellationToken cancellationToken = default)
    {
        var batchExists = await context.Batches.AnyAsync(x=> x.Date == request.Date, cancellationToken);

        if(batchExists)
        {
            return Result.Failure<BatchResponse>(BatchErrors.DuplicatedBatchDate);
        }

        var batch = request.ToBatch();

        context.Batches.Add(batch);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(batch.ToBatchResponse());
    }
}
