using RestaurantCRM.Api.Domain.Entities;

namespace RestaurantCRM.Api.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(RestaurantDbContext context)
    {
        if (context.Tables.Any())
            return;

        var tables = new List<Table>
        {
            new() { Number = "1", Capacity = 2, IsAvailable = true },
            new() { Number = "2", Capacity = 2, IsAvailable = true },
            new() { Number = "3", Capacity = 4, IsAvailable = true },
            new() { Number = "4", Capacity = 4, IsAvailable = true },
            new() { Number = "5", Capacity = 6, IsAvailable = true },
            new() { Number = "6", Capacity = 6, IsAvailable = true },
            new() { Number = "7", Capacity = 8, IsAvailable = true },
            new() { Number = "VIP1", Capacity = 4, IsAvailable = true }
        };
        await context.Tables.AddRangeAsync(tables);
        await context.SaveChangesAsync();

        var menuItems = new List<MenuItem>
        {
            new() { Name = "Spaghetti Carbonara", Description = "Klasyczne włoskie spaghetti z boczkiem, jajkiem i parmezanem", Price = 32.00m, Category = "Dania główne", IsAvailable = true },
            new() { Name = "Pizza Margherita", Description = "Tradycyjna pizza z sosem pomidorowym, mozzarellą i bazylią", Price = 28.00m, Category = "Pizza", IsAvailable = true },
            new() { Name = "Pizza Pepperoni", Description = "Pizza z pikantnym salami pepperoni", Price = 34.00m, Category = "Pizza", IsAvailable = true },
            new() { Name = "Stek z polędwicy wołowej", Description = "Soczysty stek z grilla z ziemniakami i warzywami", Price = 65.00m, Category = "Dania główne", IsAvailable = true },
            new() { Name = "Łosoś grillowany", Description = "Filet z łososia z ryżem i szparagami", Price = 52.00m, Category = "Dania główne", IsAvailable = true },
            new() { Name = "Sałatka Cezar", Description = "Sałata rzymska, kurczak, grzanki, sos Cezar, parmezan", Price = 24.00m, Category = "Przystawki", IsAvailable = true },
            new() { Name = "Zupa pomidorowa", Description = "Domowa zupa pomidorowa z makaronem", Price = 14.00m, Category = "Zupy", IsAvailable = true },
            new() { Name = "Tiramisu", Description = "Włoski deser kawowy", Price = 18.00m, Category = "Desery", IsAvailable = true },
            new() { Name = "Cheesecake", Description = "Sernik nowojorski z sosem owocowym", Price = 16.00m, Category = "Desery", IsAvailable = true },
            new() { Name = "Woda mineralna", Description = "Woda gazowana lub niegazowana 0.5l", Price = 6.00m, Category = "Napoje", IsAvailable = true },
            new() { Name = "Kawa Espresso", Description = "Aromatyczna kawa espresso", Price = 8.00m, Category = "Napoje", IsAvailable = true },
            new() { Name = "Wino czerwone", Description = "Lampka czerwonego wina (150ml)", Price = 22.00m, Category = "Napoje", IsAvailable = true }
        };
        await context.MenuItems.AddRangeAsync(menuItems);
        await context.SaveChangesAsync();

        var today = DateTime.Today;
        var reservations = new List<Reservation>
        {
            new()
            {
                CustomerName = "Jan Kowalski",
                CustomerEmail = "jan.kowalski@example.com",
                CustomerPhone = "123456789",
                ReservationDate = today.AddDays(1),
                ReservationTime = new TimeSpan(18, 0, 0),
                NumberOfGuests = 2,
                TableId = tables[0].Id,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                CustomerName = "Anna Nowak",
                CustomerEmail = "anna.nowak@example.com",
                CustomerPhone = "987654321",
                ReservationDate = today.AddDays(1),
                ReservationTime = new TimeSpan(19, 30, 0),
                NumberOfGuests = 4,
                TableId = tables[2].Id,
                CreatedAt = DateTime.UtcNow
            }
        };
        await context.Reservations.AddRangeAsync(reservations);
        await context.SaveChangesAsync();

        var order = new Order
        {
            ReservationId = reservations[0].Id,
            Status = OrderStatus.New,
            CreatedAt = DateTime.UtcNow,
            Notes = "Proszę bez czosnku",
            OrderItems = new List<OrderItem>
            {
                new() { MenuItemId = menuItems[0].Id, Quantity = 1, Price = menuItems[0].Price },
                new() { MenuItemId = menuItems[5].Id, Quantity = 1, Price = menuItems[5].Price },
                new() { MenuItemId = menuItems[9].Id, Quantity = 2, Price = menuItems[9].Price }
            }
        };
        await context.Orders.AddAsync(order);
        await context.SaveChangesAsync();
    }
}
