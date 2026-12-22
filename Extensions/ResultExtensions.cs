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
        var body = new { code = error.Code, message = error.Message };

        return error.Type switch
        {
            ErrorType.Validation => Results.BadRequest(body),
            ErrorType.NotFound => Results.NotFound(body),
            ErrorType.Conflict => Results.Conflict(body),
            _ => Results.Json(body, statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}