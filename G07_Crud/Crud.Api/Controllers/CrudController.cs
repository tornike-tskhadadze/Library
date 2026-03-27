using Microsoft.AspNetCore.Mvc;

namespace Crud.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CrudController : ControllerBase
    {
        private readonly ILogger<CrudController> _logger;

        public CrudController(ILogger<CrudController> logger)
        {
            _logger = logger;
        }
    }
}
