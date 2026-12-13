using AddisEats.Api.Dtos;
using AddisEats.Api.Models;
using AddisEats.Api.Services.OrderServices;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Common;
using AddisEats.Api.Filters;
using Microsoft.AspNetCore.Authorization;
using AddisEats.Api.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

/// <summary>
/// Provides endpoints for creating, retrieving, and updating orders.
/// </summary>

[ApiController]
[Route("api/v1/orders")]
[ServiceFilter(typeof(AuditActionFilter))]
[EnableRateLimiting("General")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;

    public OrdersController(IOrderService orderService, IAuthorizationService authorizationService)
    {
        _orderService = orderService;
        _authorizationService = authorizationService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var order = _orderService.GetById(id);
        if (!order.IsSuccess)
            return order.ToActionResult(this);

        var result = await _authorizationService.AuthorizeAsync(
            User, 
            order.Value!, 
            OrderOperations.Read);

        if (!result.Succeeded)
        {
            return Forbid();
        }

        return Ok(order.Value!.ToDto());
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
    
    [Authorize(Roles = "Customer")]
    public IActionResult Create([FromBody] CreateOrderRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var customerId))
        {
            return Unauthorized();
        }
        
        var result = _orderService.Place(request, customerId);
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