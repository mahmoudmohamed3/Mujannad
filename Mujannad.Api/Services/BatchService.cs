namespace Mujannad.Api.Services;

public class BatchService (ApplicationDbContext context) : IBatchService
{
    public async Task<IEnumerable<BatchResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var batches = await context.Batches
            .OrderByDescending(x => x.Date)
            .Select(x => new BatchResponse
            (
                x.Id,
                x.Date,
                x.CreatedAt,
                x.UpdatedAt
            ))
            .ToListAsync(cancellationToken);



        return batches;
    }

    public async Task<Result<BatchResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var batch = await context.Batches
            .Where(x => x.Id == id)
            .Select(x => new BatchResponse
            (
                x.Id,
                x.Date,
                x.CreatedAt,
                x.UpdatedAt
            )).FirstOrDefaultAsync(cancellationToken);

        if (batch is null)
        {
            return Result.Failure<BatchResponse>(BatchErrors.BatchNotFound);
        }

        return Result.Success(batch);
    }

    public async Task<Result<BatchResponse>> CreateAsync(BatchRequest request, CancellationToken cancellationToken = default)
    {
        var batchExists = await context.Batches.AnyAsync(x=> x.Date == request.Date, cancellationToken);

        if(batchExists)
        {
            return Result.Failure<BatchResponse>(BatchErrors.DuplicatedBatchDate);
        }

        
        var batch = request.ToBatch();

        batch.CreatedAt = DateTime.UtcNow;

        context.Batches.Add(batch);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(batch.ToBatchResponse());
    }

    public async Task<Result> UpdateAsync(int id, BatchRequest request, CancellationToken cancellationToken = default)
    {
        var batch = await context.Batches.FindAsync([id], cancellationToken);

        if (batch is null)
        {
            return Result.Failure(BatchErrors.BatchNotFound);
        }

        var batchExists = await context.Batches.AnyAsync(x => x.Date == request.Date && x.Id != id, cancellationToken);

        if (batchExists)
        {
            return Result.Failure(BatchErrors.DuplicatedBatchDate);
        }

        batch.Date = request.Date;
        batch.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var batch = await context.Batches.FindAsync([id], cancellationToken);
        if (batch is null)
        {
            return Result.Failure(BatchErrors.BatchNotFound);
        }

        batch.IsDeleted = true;
        batch.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }


}
