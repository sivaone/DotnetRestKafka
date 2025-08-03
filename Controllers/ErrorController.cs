using Microsoft.AspNetCore.Mvc;

namespace RestKafka.Controllers
{
    [ApiController]
    [Route("error")]
    public class ErrorController : ControllerBase
    {
        [Route("{statusCode}")]
        [AcceptVerbs("GET", "POST")]
        public IActionResult Handle(int statusCode)
        {
            return statusCode switch
            {
                404 => NotFound(new { Message = "Resource not found" }),
                500 => StatusCode(500, new { Message = "Internal server error" }),
                _ => StatusCode(statusCode, new { Message = "An error occurred" }),
            };
        }

    }
}
