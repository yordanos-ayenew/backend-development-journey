using AddisEats.Api.Dtos;
using AddisEats.Api.Models;
using AddisEats.Api.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Common;
using AddisEats.Api.Filters;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Controllers;

/// <summary>
/// Provides endpoints for creating, retrieving, and updating orders.
/// </summary>
[Authorize]
[ApiController]
[Route("api/v1/orders")]
[ServiceFilter(typeof(AuditActionFilter))]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("{id:int}")]
    public IActionResult GetOne(int id)
    {
        var result = _orderService.GetById(id);
        if (!result.IsSuccess)
            return result.ToActionResult(this);

        return Ok(result.Value!.ToDto());
    }

    /// <summary>
    /// Places a new order for delivery.
    /// </summary>
    /// 
    /// <param name="request">
    /// Contains the restaurant, delivery area and order items.
    /// </param>
    /// 
    /// <response code="201">
    /// The order was successfully placed.
    /// </response>
    /// 
    /// <response code="400">
    /// The submitted request contains invalid data.
    /// </response>
    /// 
    /// <response code="404">
    /// The requested restaurant was not found.
    /// </response>
    ///  
    /// <response code="409">
    /// The order conflicts with the current restaurant state.
    /// </response>
 
    [HttpPost]
    
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    
    public IActionResult Create([FromBody] CreateOrderRequest request)
    {
        var result = _orderService.Place(request);
        if (!result.IsSuccess)
            return result.ToActionResult(this);

        var order = result.Value!;

        return CreatedAtAction(
            nameof(GetOne),
            new { id = order.Id },
            order.ToDto()
        );
    }

    [HttpPatch("{id:int}/status")]
    public IActionResult UpdateStatus(
        int id,
        UpdateOrderStatusRequest request)
    {
        var result = _orderService.UpdateStatus(id, request.Status);
        if (!result.IsSuccess)
            return result.ToActionResult(this);

        return Ok(result.Value!.ToDto());
    }
}