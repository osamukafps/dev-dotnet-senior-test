using System.Diagnostics;

namespace DevDotnetSrTest.API.Extensions;

public static class ProblemResults
{
    public static IResult Validation(string title) => Problem(title, StatusCodes.Status400BadRequest);

    public static IResult Unauthorized(string title) => Problem(title, StatusCodes.Status401Unauthorized);

    private static IResult Problem(string title, int statusCode)
    {
        return Results.Problem(
            title: title,
            statusCode: statusCode,
            type: $"https://httpstatuses.io/{statusCode}",
            extensions: new Dictionary<string, object?>
            {
                ["traceId"] = Activity.Current?.Id
            });
    }
}
