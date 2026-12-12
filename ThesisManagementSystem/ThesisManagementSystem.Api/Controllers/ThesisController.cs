using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ThesisManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ThesisController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ThesisController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


    }
}
