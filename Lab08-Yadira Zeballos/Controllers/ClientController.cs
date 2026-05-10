using Lab08_Yadira_Zeballos.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly IClientService _service;

    public ClientController(IClientService service)
    {
        _service = service;
    }

    [HttpGet("buscar")]
    public IActionResult GetClients(string name)
    {
        return Ok(_service.GetClientsByName(name));
    }
    
    [HttpGet("top")]
    public IActionResult GetTopClient()
    {
        return Ok(_service.GetClientWithMostOrders());
    }
    
    [HttpGet("por-producto/{id}")]
    public IActionResult GetClientsByProduct(int id)
    {
        return Ok(_service.GetClientsByProduct(id));
    }
}