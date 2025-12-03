using Microsoft.AspNetCore.Mvc;
using Reservation.Model.DTO;
using System.Net;

namespace Reservation.Api.Functions
{
    public static class GeneralFunctions
    {
        public static IActionResult StatusCodeResult<TEntity>(ControllerBase controller, DataResult<TEntity>? dataResult) where TEntity : class
        {
            Response<TEntity> response = new()
            {
                Data = dataResult?.Data,
                Message = dataResult?.Message,
                ListData = dataResult?.ListData
            };
            return dataResult.StatusCode switch
            {
                HttpStatusCode.OK => controller.Ok(response),
                HttpStatusCode.Created => controller.Created("", response),
                HttpStatusCode.NoContent => controller.NoContent(),
                HttpStatusCode.NotFound => controller.NotFound(response),
                HttpStatusCode.BadRequest => controller.BadRequest(response),
                HttpStatusCode.Conflict => controller.Conflict(response),
                HttpStatusCode.Forbidden => controller.Forbid(),
                HttpStatusCode.Unauthorized => controller.Unauthorized(),
                _ => controller.StatusCode((int)dataResult.StatusCode, dataResult.Message)
            };
        }
    }
}
