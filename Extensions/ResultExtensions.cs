using Clinic.Domain.Results;

namespace Clinic.Extensions;

public static class ResultExtensions
{
    public static IResult ToOk<T>(this Result<T> result)
    {
        return result.IsSuccess ? Results.Ok(result.Value) : result.Error.ToProblem();
    }

    public static IResult ToCreated<T>(this Result<T> result, Func<T, string> uri)
    {
        return result.IsSuccess ? Results.Created(uri(result.Value!), result.Value) : result.Error.ToProblem();
    }

    public static IResult ToNoContent(this Result result)
    {
        return result.IsSuccess ? Results.NoContent() : result.Error.ToProblem();
    }

    public static IResult ToProblem(this Error error)
    {
        var extensions = new Dictionary<string, object?> { ["code"] = error.Code };

        if (error.FieldErrors is not null)
            return Results.ValidationProblem(error.FieldErrors, detail: error.Message, extensions: extensions);

        var statusCode = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Results.Problem(detail: error.Message, statusCode: statusCode, extensions: extensions);
    }
}
