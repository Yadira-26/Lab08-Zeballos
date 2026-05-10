using Lab08_Yadira_Zeballos.Services;

namespace Lab08_Yadira_Zeballos.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/order-detail")]
public class OrderDetailController : ControllerBase
{
    private readonly IOrderService _service;

    public OrderDetailController(IOrderService service)
    {
        _service = service;
    }

    [HttpGet("orden/{id}")]
    public IActionResult GetOrderDetails(int id)
    {
        return Ok(_service.GetOrderDetails(id));
    }

    // ✅ EJERCICIO 4 → total de productos por orden
    [HttpGet("total/{id}")]
    public IActionResult GetTotalProducts(int id)
    {
        return Ok(_service.GetTotalProducts(id));
    }

    // ✅ EJERCICIO 10 → todos los detalles de órdenes
    [HttpGet("todos")]
    public IActionResult GetAllDetails()
    {
        return Ok(_service.GetOrdersWithDetails());
    }
}