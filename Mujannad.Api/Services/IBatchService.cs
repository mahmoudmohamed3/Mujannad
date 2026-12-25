using Mujannad.Api.Common.ResultPattern;
using Mujannad.Api.DTOs.Batches;

namespace Mujannad.Api.Services;

public interface IBatchService
{
    Task<Result<BatchResponse>> CreateAsync (CreateBatchRequest request, CancellationToken cancellationToken = default);
}
