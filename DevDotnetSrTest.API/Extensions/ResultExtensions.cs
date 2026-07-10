using System.Diagnostics;
using DevDotnetSrTest.Domain.Common;

namespace DevDotnetSrTest.API.Extensions;

public static class ResultExtensions
{
    public static IResult ToOk<T>(this Result<T> result)
    {
        return result.IsSuccess ? Results.Ok(result.Value) : ToProblem(result.Error!);
    }

    public static IResult ToCreated<T>(this Result<T> result, Func<T, string> location)
    {
        return result.IsSuccess ? Results.Created(location(result.Value!), result.Value) : ToProblem(result.Error!);
    }

    public static IResult ToNoContent(this Result result)
    {
        return result.IsSuccess ? Results.NoContent() : ToProblem(result.Error!);
    }

    private static IResult ToProblem(Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unexpected => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status500InternalServerError
        };

        return Results.Problem(
            title: error.Message,
            statusCode: statusCode,
            type: $"https://httpstatuses.io/{statusCode}",
            extensions: new Dictionary<string, object?>
            {
                ["code"] = error.Code,
                ["traceId"] = Activity.Current?.Id
            });
    }
}
