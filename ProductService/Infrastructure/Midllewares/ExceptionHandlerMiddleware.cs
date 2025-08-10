
using Application.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;


using System.Xml;
using Formatting = Newtonsoft.Json.Formatting;

namespace Infrastructure.Midllewares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlerMiddleware(RequestDelegate next)
        {
            this._next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                var statusCode = StatusCodes.Status500InternalServerError;
                object errorResponse;


                switch (ex)
                {
                    case NotFoundException:
                        statusCode = StatusCodes.Status404NotFound;
                        errorResponse = new { error = ex.Message };
                        break;
                    case ArgumentException argEx:
                        statusCode = StatusCodes.Status400BadRequest;
                        errorResponse = new { error = ex.Message, fields = argEx.ParamName };
                        break;
                    //case BadRequestException:
                    //    statusCode = StatusCodes.Status400BadRequest;
                    //    errorResponse = new { error = ex.Message };
                    //    break;
                    case InvalidOperationException:
                        statusCode = StatusCodes.Status409Conflict;
                        errorResponse = new { error = ex.Message, result = "nok" };
                        break;
                    case ValidationException validationEx:
                        statusCode = StatusCodes.Status400BadRequest;
                        var validationJson = JsonConvert.SerializeObject(validationEx.Errors);
                        errorResponse = JsonConvert.SerializeObject(new { error = "Error", data = JsonConvert.DeserializeObject(validationJson) }, Formatting.None);
                        break;
                    default:
                        //_logger.LogError(ex, "Unhandled exception occurred.");
                        errorResponse = new { error = "An unexpected error occurred." };
                        break;
                }
                response.StatusCode = statusCode;
                var json = JsonConvert.SerializeObject(errorResponse, Formatting.None);
                await response.WriteAsync(json);
            }
        }

    }
}
