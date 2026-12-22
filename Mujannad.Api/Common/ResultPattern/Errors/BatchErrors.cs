namespace Mujannad.Api.Common.ResultPattern.Errors;

public class BatchErrors
{
    public static readonly Error DuplicatedBatchDate 
        = new("DuplicatedBatchDate", "The batch date already exists.", 400);
}
