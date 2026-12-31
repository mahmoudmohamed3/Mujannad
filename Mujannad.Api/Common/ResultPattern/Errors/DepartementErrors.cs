namespace Mujannad.Api.Common.ResultPattern.Errors;

public static class DepartementErrors
{
    public static readonly Error DuplicatedDepartementName 
        = new("Departement.DuplicatedName", "The departement name already exists.", StatusCodes.Status409Conflict);

    public static readonly Error DepartementNotFound 
        = new("Departement.NotFound", "The departement was not found.", StatusCodes.Status404NotFound);
}
