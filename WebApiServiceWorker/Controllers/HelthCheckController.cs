using Microsoft.AspNetCore.Mvc;

namespace WebApiServiceWorker.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HelthCheckController : Controller
    {
        [HttpGet]
        public IActionResult Get()
        {
            var retornoHelthCheck = new
            {
                status = "ok",
                hora = DateTime.Now
            };

            return Ok(retornoHelthCheck);
        }
    }
}
