
namespace Mujannad.Api.Services;

public interface IDepartementService
{
    Task<IEnumerable<DepartementResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<DepartementResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<DepartementResponse>> CreateAsync(DepartementRequest request, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(int id, DepartementRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
