namespace Mujannad.Api.Common.ResultPattern.Errors;

public static class BatchErrors
{
    public static readonly Error DuplicatedBatchDate 
        = new("Batch.DuplicatedDate", "The batch date already exists.", StatusCodes.Status409Conflict);

    public static readonly Error BatchNotFound 
        = new("Batch.NotFound", "The batch was not found.", StatusCodes.Status404NotFound);
}
