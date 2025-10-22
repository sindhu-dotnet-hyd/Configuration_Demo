using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Configuration_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly IConfiguration _config;

        public ApiController(IConfiguration config)
        {
            _config = config;
        }
    

    [HttpGet]
        public IActionResult GetAppSettings()
        {
            var appName = _config["AppSettings:ApplicationName"];
            var Version = _config["AppSettings:Version"];
            return Ok(new {appName, Version });
        }
    }
}
