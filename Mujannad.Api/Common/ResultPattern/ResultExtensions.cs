using Microsoft.AspNetCore.Mvc;

namespace Mujannad.Api.Common.ResultPattern;

public static class ResultExtensions
{
    public static ObjectResult ToProblem(this Result result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException("Cannot convert success result to a problem");

        var problemDetails = TypedResults.Problem(
            statusCode: result.Error.StatusCode,
            detail: result.Error.Description).ProblemDetails;

        problemDetails.Extensions["code"] = result.Error.Code;

        return new ObjectResult(problemDetails);
    }
}