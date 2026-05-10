using Lab08_Yadira_Zeballos.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab08_Yadira_Zeballos.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/order")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _service;

    public OrderController(IOrderService service)
    {
        _service = service;
    }

    [HttpGet("detalle")]
    public IActionResult GetOrderDetails(int orderId)
    {
        return Ok(_service.GetOrderDetails(orderId));
    }

    [HttpGet("total/{id}")]
    public IActionResult GetTotalProducts(int id)
    {
        return Ok(_service.GetTotalProducts(id));
    }

    [HttpGet("fecha")]
    public IActionResult GetOrdersByDate(DateTime date)
    {
        return Ok(_service.GetOrdersAfterDate(date));
    }

    [HttpGet("todos")]
    public IActionResult GetAllOrders()
    {
        return Ok(_service.GetOrdersWithDetails());
    }

    [HttpGet("cliente/{id}")]
    public IActionResult GetProductsByClient(int id)
    {
        return Ok(_service.GetProductsByClient(id));
    }
}