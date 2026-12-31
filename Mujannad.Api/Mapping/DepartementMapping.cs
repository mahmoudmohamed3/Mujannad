namespace Mujannad.Api.Mapping;

public static class DepartementMapping
{
    public static DepartementResponse ToDepartementResponse(this Departement departement)
    {
        return new DepartementResponse(
            departement.Id,
            departement.Name,
            departement.Type,
            departement.CreatedAt,
            departement.UpdatedAt
        );
    }

    public static Departement ToDepartement(this DepartementRequest request)
    {
        return new Departement
        {
            Name = request.Name,
            Type = request.Type,
        };
    }
}
