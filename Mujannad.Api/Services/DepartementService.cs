namespace Mujannad.Api.Services;

public class DepartementService (ApplicationDbContext context) : IDepartementService
{
    public async Task<IEnumerable<DepartementResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var departements = await context.Departements
            .OrderBy(x => x.Name)
            .Select(x => new DepartementResponse
            (
                x.Id,
                x.Name,
                x.Type,
                x.CreatedAt,
                x.UpdatedAt
            ))
            .ToListAsync(cancellationToken);

        return departements;
    }

    public async Task<Result<DepartementResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var departement = await context.Departements
            .Where(x => x.Id == id)
            .Select(x => new DepartementResponse
            (
                x.Id,
                x.Name,
                x.Type,
                x.CreatedAt,
                x.UpdatedAt
            )).FirstOrDefaultAsync(cancellationToken);

        if (departement is null)
        {
            return Result.Failure<DepartementResponse>(DepartementErrors.DepartementNotFound);
        }

        return Result.Success(departement);
    }

    public async Task<Result<DepartementResponse>> CreateAsync(DepartementRequest request, CancellationToken cancellationToken = default)
    {
        var departementExists = await context.Departements.AnyAsync(x => x.Name == request.Name, cancellationToken);

        if (departementExists)
        {
            return Result.Failure<DepartementResponse>(DepartementErrors.DuplicatedDepartementName);
        }

        var departement = request.ToDepartement();

        departement.CreatedAt = DateTime.UtcNow;

        context.Departements.Add(departement);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(departement.ToDepartementResponse());
    }

    public async Task<Result> UpdateAsync(int id, DepartementRequest request, CancellationToken cancellationToken = default)
    {
        var departement = await context.Departements.FindAsync([id], cancellationToken);

        if (departement is null)
        {
            return Result.Failure(DepartementErrors.DepartementNotFound);
        }

        var departementExists = await context.Departements.AnyAsync(x => x.Name == request.Name && x.Id != id, cancellationToken);

        if (departementExists)
        {
            return Result.Failure(DepartementErrors.DuplicatedDepartementName);
        }

        departement.Name = request.Name;
        departement.Type = request.Type;
        departement.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var departement = await context.Departements.FindAsync([id], cancellationToken);

        if (departement is null)
        {
            return Result.Failure(DepartementErrors.DepartementNotFound);
        }

        departement.IsDeleted = true;
        departement.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
