using HotelReservationMVC.Models;
using Microsoft.AspNetCore.Identity;

namespace HotelReservationMVC.Data
{
    public class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            //Role
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("User"))
            {
                await roleManager.CreateAsync(new IdentityRole("User"));
            }

            //Admin

            if (await userManager.FindByEmailAsync("admin@hotel.pl") == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = "admin@hotel.pl",
                    Email = "admin@hotel.pl",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            //Uzytkownik
            if (await userManager.FindByEmailAsync("user@hotel.pl") == null)
            {
                var user = new IdentityUser
                {
                    UserName = "user@hotel.pl",
                    Email = "user@hotel.pl",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(user, "User123!");
                await userManager.AddToRoleAsync(user, "User");
            }

            //Dane dla pustej bazy danych
            if (!context.Hotels.Any())
            {
                context.Hotels.Add(new Hotel
                {
                    Name = "Hotel Pod Wawelem",
                    City = "Kraków",
                    Address = "plac Na Groblach 22",
                    Stars = 3,
                    Description = "Hotel o swobodnej atmosferze z widokiem na Wisłę.",
                    Rooms = new List<Room>
                    {
                        new Room { RoomNumber = "101A", Type = "Pojedynczy", PricePerNight = 150, Capacity = 1 },
                        new Room { RoomNumber = "102B", Type = "Podwójny", PricePerNight = 250, Capacity = 2 },
                        new Room { RoomNumber = "103S", Type = "Apartament", PricePerNight = 400, Capacity = 4 }
                    }
                });

                await context.SaveChangesAsync();
            }
        }
    }
}
    