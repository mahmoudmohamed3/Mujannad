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
    public async Task<IEnumerable<BatchResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var batches = await context.Batches
            .Select(x => new BatchResponse
            (
                x.Id,
                x.Date
            )).ToListAsync(cancellationToken);


        return batches;
    }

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

    public async Task<Result<BatchResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var batch = await context.Batches
            .Where(x=> x.Id == id)
            .Select(x=> new BatchResponse
            (
                x.Id,
                x.Date
            )).FirstOrDefaultAsync(cancellationToken);

        if (batch is null)
        {
            return Result.Failure<BatchResponse>(BatchErrors.BatchNotFound);
        }

        return Result.Success(batch);
    }
}
