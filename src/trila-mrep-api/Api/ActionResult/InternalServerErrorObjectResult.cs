using Microsoft.AspNetCore.Mvc;
using Microsoft.JSInterop;

namespace Api.ActionResult
{
    public class InternalServerErrorObjectResult : ObjectResult
    {
        public InternalServerErrorObjectResult(object error)
             : base(error)
        {
            StatusCode = StatusCodes.Status500InternalServerError;
        }
    }
}
