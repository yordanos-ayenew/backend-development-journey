using AddisEats.Api.Dtos;
using AddisEats.Api.Services.MenuServices;
using AddisEats.Api.Services.RestaurantServices;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
[EnableRateLimiting("General")]
public class RestaurantController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;
    private readonly IMenuService _menuService;

    public RestaurantController(
        IRestaurantService restaurantService,
        IMenuService menuService)
    {
        _restaurantService = restaurantService;
        _menuService = menuService;
    }

    [HttpGet]
    public ActionResult<PagedResult<RestaurantDto>> GetAll(
    [FromQuery] RestaurantQuery query)
    {
        if (query.Page < 1 || query.Limit < 1)
            return BadRequest("Page and limit must be greater than zero.");

        if (query.Limit > RestaurantQuery.MaxLimit)
        {
            query.Limit = RestaurantQuery.MaxLimit;
        }
        var restaurants = _restaurantService.Search(query);

        var data = restaurants
            .Select(r => r.ToDto())
            .ToList();

        var total = _restaurantService.CountAll(query);

        return Ok(new
        {
            data,
            query.Page,
            query.Limit,
            total
        });
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var restaurant = _restaurantService.GetById(id);

        if (restaurant is null)
            return NotFound(new ApiError(
                "RESTAURANT_NOT_FOUND",
                $"Restaurant with ID {id} was not found."
            ));

        return Ok(restaurant.ToDto());
    }

    [Authorize(Policy = "VerifiedCustomer")]
    [HttpGet("{id:int}/menu")]
    public IActionResult GetMenu(
        int id,
        [FromQuery] string? category)
    {
        var restaurant = _restaurantService.GetById(id);

        if (restaurant is null)
            return NotFound(new ApiError(
                "RESTAURANT_NOT_FOUND",
                $"Restaurant with ID {id} was not found."
            ));

        var menu = _menuService.GetForRestaurant(id, category);

        return Ok(menu);
    }
}