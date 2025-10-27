using GetEnvironmentInfo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GetEnvironmentInfo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentController : ControllerBase
    {
        private readonly CityEnvironmentService _service;

        public EnvironmentController(CityEnvironmentService service)
        {
            _service = service;
        }

        [HttpGet("{city}")]
        public async Task<IActionResult> GetEnvironment(string city)
        {
            var result = await _service.GetCityEnvironmentAsync(city);
            if (result == null)
                return NotFound("City not found or data unavailable.");

            return Ok(result);
        }
    }
}
