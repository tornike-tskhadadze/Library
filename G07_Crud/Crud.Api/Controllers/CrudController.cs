using Crud.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Crud.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CrudController : ControllerBase
{
    private readonly IMyInterface _myClass;
    private readonly IPersonRepository _personRepository;
    private readonly ILogger<CrudController> _logger;

    public CrudController(IMyInterface myClass, IPersonRepository personRepository, ILogger<CrudController> logger)
    {
        _myClass = myClass;
        _personRepository = personRepository;
        _logger = logger;
    }

    [HttpGet("Number")]
    public IActionResult GetNumber()
    {
        return Ok(_myClass.Value);
    }
}