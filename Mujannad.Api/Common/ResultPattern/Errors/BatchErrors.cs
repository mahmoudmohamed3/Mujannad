namespace Mujannad.Api.Common.ResultPattern.Errors;

public static class BatchErrors
{
    public static readonly Error DuplicatedBatchDate 
        = new("Batch.DuplicatedDate", "The batch date already exists.", StatusCodes.Status409Conflict);
}
