using Mujannad.Api.Common.ResultPattern;
using Mujannad.Api.DTOs.Batches;

namespace Mujannad.Api.Services;

public interface IBatchService
{
    Task<IEnumerable<BatchResponse>> GetAllAsync (CancellationToken cancellationToken = default);
    Task<Result<BatchResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<BatchResponse>> CreateAsync (BatchRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int id, BatchRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync (int id, CancellationToken cancellationToken = default);
}
