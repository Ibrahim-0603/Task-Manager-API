using System.ComponentModel.DataAnnotations;
using TaskManagerApi.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;
namespace TaskManagerApi.Api.Middleware
{
      public class GlobalExceptionMiddleware
      {
            private readonly RequestDelegate _next;
            private readonly ILogger<GlobalExceptionMiddleware> __logger;

            public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
            {
                  _next = next;
                  __logger = logger;
            }

            public async Task InvokeAsync(HttpContext ctx)
            {
                  try
                  {
                        await _next(ctx);
                  }
                  catch (NotFoundException e)
                  {
                        await WriteProblemDetails(ctx, 404, "Resource not found", e.Message);
                  }
                  catch (ValidationException e)
                  {
                        await WriteProblemDetails(ctx, 422, "Validation failed", e.Message);
                  }
                  catch (ConflictException e)
                  {
                        await WriteProblemDetails(ctx, 409, "Conflict error", e.Message);
                  }
                  catch (Exception e)
                  {
                        __logger.LogError(e, "Unhandled Exception");
                        await WriteProblemDetails(ctx, 500, "An unexpected error occured", "Please contact support with the trace ID");
                  }

            }
            private static async Task WriteProblemDetails(HttpContext ctx, int status, string title, string detail)
            {
                  ctx.Response.StatusCode = status;
                  ctx.Response.ContentType = "application/problem+json";
                  var problem = new ProblemDetails
                  {
                        Status = status,
                        Title = title,
                        Detail = detail
                  };
                  await ctx.Response.WriteAsJsonAsync(problem);
            }

      }
}