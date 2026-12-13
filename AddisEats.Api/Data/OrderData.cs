using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class OrderData
{
    public static List<Order> Items { get; } = new()
    {
        new Order
        {
            Id = 1,
            RestaurantId = 1,
            CustomerId = 1,
            Area = "Bole",
            Phone = "0912345678",
            Items = new List<OrderLine>
            {
                new OrderLine
                {
                    MenuItemId = 1,
                    MenuItemName = "Cheeseburger",
                    Qty = 2,
                    UnitPriceEtb = 50.00m,
                    LineTotalEtb = 100.00m
                }
            },
            SubtotalEtb = 120.00m,
            DeliveryFeeEtb = 10.00m,
            TotalEtb = 130.00m,
            Status = OrderStatus.Placed
        },

        new Order
        {
            Id = 2,
            RestaurantId = 2,
            CustomerId = 2,
            Area = "Kazanchis",
            Phone = "0912345679",
            Items = new List<OrderLine>
            {
                new OrderLine
                {
                    MenuItemId = 3,
                    MenuItemName = "Pizza",
                    Qty = 1,
                    UnitPriceEtb = 80.00m,
                    LineTotalEtb = 80.00m
                }
            },
            SubtotalEtb = 80.00m,
            DeliveryFeeEtb = 15.00m,
            TotalEtb = 95.00m,
            Status = OrderStatus.Preparing
        }
    };
}