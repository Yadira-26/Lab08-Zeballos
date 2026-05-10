using Lab08_Yadira_Zeballos.Services;
using Lab08_Yadira_Zeballos.Services.Implements;
using Microsoft.AspNetCore.Mvc;

namespace Lab08_Yadira_Zeballos.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/product")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;

    public ProductController(IProductService service)
    {
        _service = service;
    }
    
    [HttpGet("precio")]
    public IActionResult GetProducts(decimal price)
    {
        return Ok(_service.GetProductsByPrice(price));
    }
    
    [HttpGet("caro")]
    public IActionResult GetMostExpensive()
    {
        return Ok(_service.GetMostExpensive());
    }
    
    [HttpGet("promedio")]
    public IActionResult GetAverage()
    {
        return Ok(_service.GetAveragePrice());
    }
    [HttpGet("sin-descripcion")]
    public IActionResult GetWithoutDescription()
    {
        return Ok(_service.GetWithoutDescription());
    }
}