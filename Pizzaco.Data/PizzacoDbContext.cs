using Microsoft.EntityFrameworkCore;
using Pizzaco.Core;

namespace Pizzaco.Data
{
    public class PizzacoDbContext : DbContext
    {
        public DbSet<MenuItem> MenuItems { get; set; } = null!;
        public DbSet<Bill> Bills { get; set; } = null!;
        public DbSet<BillItem> BillItems { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=pizzaco.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MenuItem>().HasData(
                // TEA & Coffee
                new MenuItem { Id = 1, Name = "Simple Chai", Price = 110m, Category = "Tea & Coffee" },
                new MenuItem { Id = 2, Name = "Karak Chai", Price = 120m, Category = "Tea & Coffee" },
                new MenuItem { Id = 3, Name = "Gur Wali Chai", Price = 130m, Category = "Tea & Coffee" },
                new MenuItem { Id = 4, Name = "Masala Chai", Price = 130m, Category = "Tea & Coffee" },
                new MenuItem { Id = 5, Name = "Simple Coffee", Price = 250m, Category = "Tea & Coffee" },
                new MenuItem { Id = 6, Name = "Black Coffee", Price = 300m, Category = "Tea & Coffee" },
                new MenuItem { Id = 7, Name = "Cappuccino Coffee", Price = 350m, Category = "Tea & Coffee" },

                // Milk Shakes (S and L)
                new MenuItem { Id = 8, Name = "Mango Shake (S)", Price = 200m, Category = "Milk Shakes" },
                new MenuItem { Id = 9, Name = "Mango Shake (L)", Price = 250m, Category = "Milk Shakes" },
                new MenuItem { Id = 10, Name = "Banana Shake (S)", Price = 200m, Category = "Milk Shakes" },
                new MenuItem { Id = 11, Name = "Banana Shake (L)", Price = 250m, Category = "Milk Shakes" },
                new MenuItem { Id = 12, Name = "Strawberry Shake (S)", Price = 200m, Category = "Milk Shakes" },
                new MenuItem { Id = 13, Name = "Strawberry Shake (L)", Price = 250m, Category = "Milk Shakes" },
                new MenuItem { Id = 14, Name = "Mint Margarita (S)", Price = 200m, Category = "Milk Shakes" },
                new MenuItem { Id = 15, Name = "Mint Margarita (L)", Price = 250m, Category = "Milk Shakes" },
                new MenuItem { Id = 16, Name = "Musami Juice (S)", Price = 200m, Category = "Milk Shakes" },
                new MenuItem { Id = 17, Name = "Musami Juice (L)", Price = 250m, Category = "Milk Shakes" },
                new MenuItem { Id = 18, Name = "Greet Fruit Juice (S)", Price = 200m, Category = "Milk Shakes" },
                new MenuItem { Id = 19, Name = "Greet Fruit Juice (L)", Price = 250m, Category = "Milk Shakes" },
                new MenuItem { Id = 20, Name = "Apple Juice (S)", Price = 250m, Category = "Milk Shakes" },
                new MenuItem { Id = 21, Name = "Apple Juice (L)", Price = 350m, Category = "Milk Shakes" },
                new MenuItem { Id = 22, Name = "Dry Fruits Shakes (S)", Price = 750m, Category = "Milk Shakes" },
                new MenuItem { Id = 23, Name = "Dry Fruits Shakes (L)", Price = 1000m, Category = "Milk Shakes" },
                new MenuItem { Id = 24, Name = "Anaar (S)", Price = 799m, Category = "Milk Shakes" },
                new MenuItem { Id = 25, Name = "Anaar (L)", Price = 1200m, Category = "Milk Shakes" },

                // Parathas
                new MenuItem { Id = 26, Name = "Sada Paratha", Price = 110m, Category = "Parathas" },
                new MenuItem { Id = 27, Name = "Aloo Wala Paratha", Price = 150m, Category = "Parathas" },
                new MenuItem { Id = 28, Name = "Omellete Paratha", Price = 180m, Category = "Parathas" },
                new MenuItem { Id = 29, Name = "Chicken Paratha", Price = 299m, Category = "Parathas" },
                new MenuItem { Id = 30, Name = "Chicken Cheese Paratha", Price = 399m, Category = "Parathas" },

                // Burger Zone
                new MenuItem { Id = 31, Name = "Omlete Burger", Price = 200m, Category = "Burgers" },
                new MenuItem { Id = 32, Name = "Chicken Burger", Price = 300m, Category = "Burgers" },
                new MenuItem { Id = 33, Name = "Zinger Burger", Price = 399m, Category = "Burgers" },
                new MenuItem { Id = 34, Name = "Special Zinger Tower Burger", Price = 650m, Category = "Burgers" },
                new MenuItem { Id = 35, Name = "Zinger Cheese Burger", Price = 500m, Category = "Burgers" },
                new MenuItem { Id = 36, Name = "Chapli Burger", Price = 350m, Category = "Burgers" },
                new MenuItem { Id = 37, Name = "Zinger Tower Burger", Price = 600m, Category = "Burgers" },

                // Appetizers
                new MenuItem { Id = 38, Name = "Fries (S)", Price = 150m, Category = "Appetizers" },
                new MenuItem { Id = 39, Name = "Fries (M)", Price = 250m, Category = "Appetizers" },
                new MenuItem { Id = 40, Name = "Fries (L)", Price = 400m, Category = "Appetizers" },
                new MenuItem { Id = 41, Name = "Mayo Fries (S)", Price = 200m, Category = "Appetizers" },
                new MenuItem { Id = 42, Name = "Mayo Fries (M)", Price = 350m, Category = "Appetizers" },
                new MenuItem { Id = 43, Name = "Mayo Fries (L)", Price = 500m, Category = "Appetizers" },
                new MenuItem { Id = 44, Name = "Loaded Fries (M)", Price = 500m, Category = "Appetizers" },
                new MenuItem { Id = 45, Name = "Loaded Fries (L)", Price = 750m, Category = "Appetizers" },
                new MenuItem { Id = 46, Name = "10 Hot Wings", Price = 650m, Category = "Appetizers" },
                new MenuItem { Id = 47, Name = "10 Hot Shot", Price = 500m, Category = "Appetizers" },
                new MenuItem { Id = 48, Name = "10 Nughuts", Price = 500m, Category = "Appetizers" },
                new MenuItem { Id = 49, Name = "1 Leg/Chest Piece", Price = 399m, Category = "Appetizers" },
                new MenuItem { Id = 50, Name = "10 Special Wings", Price = 749m, Category = "Appetizers" },

                // Roll Corner
                new MenuItem { Id = 51, Name = "Chicken Shawarma", Price = 299m, Category = "Roll Corner" },
                new MenuItem { Id = 52, Name = "Zinger Shawarma", Price = 399m, Category = "Roll Corner" },
                new MenuItem { Id = 53, Name = "Kabab Shawarma", Price = 280m, Category = "Roll Corner" },
                new MenuItem { Id = 54, Name = "Zinger Paratha", Price = 399m, Category = "Roll Corner" },
                new MenuItem { Id = 55, Name = "Zinger Cheese Paratha", Price = 449m, Category = "Roll Corner" },
                new MenuItem { Id = 56, Name = "Kabab Paratha", Price = 349m, Category = "Roll Corner" },

                // Pizza (Representing main types avoiding DB bloat with every size combination for every flavor)
                new MenuItem { Id = 57, Name = "Chicken Tikka (S)", Price = 550m, Category = "Pizza" },
                new MenuItem { Id = 58, Name = "Chicken Tikka (M)", Price = 1050m, Category = "Pizza" },
                new MenuItem { Id = 59, Name = "Chicken Tikka (L)", Price = 1400m, Category = "Pizza" },
                new MenuItem { Id = 60, Name = "Chicken Tikka (F)", Price = 1800m, Category = "Pizza" },
                new MenuItem { Id = 61, Name = "Chicken Fajita (M)", Price = 1050m, Category = "Pizza" },
                new MenuItem { Id = 62, Name = "Achari Pizza (L)", Price = 1400m, Category = "Pizza" },
                new MenuItem { Id = 63, Name = "Hot n Spicy (F)", Price = 1800m, Category = "Pizza" },
                new MenuItem { Id = 64, Name = "Veggie Pizza (S)", Price = 650m, Category = "Pizza" },
                new MenuItem { Id = 65, Name = "Malai Boti Pizza (M)", Price = 1150m, Category = "Pizza" },
                new MenuItem { Id = 66, Name = "Chicken Supreme (L)", Price = 1600m, Category = "Pizza" },
                new MenuItem { Id = 67, Name = "Cheese Lover (F)", Price = 2000m, Category = "Pizza" },

                // Special Pizza
                new MenuItem { Id = 68, Name = "Behari Kabab (S)", Price = 730m, Category = "Special Pizza" },
                new MenuItem { Id = 69, Name = "Stuff Crust Pizza (M)", Price = 1249m, Category = "Special Pizza" },
                new MenuItem { Id = 70, Name = "Pizzaco Special (L)", Price = 1750m, Category = "Special Pizza" },
                new MenuItem { Id = 71, Name = "Double Cheese (F)", Price = 2449m, Category = "Special Pizza" },
                new MenuItem { Id = 72, Name = "Crown Crust (M)", Price = 1249m, Category = "Special Pizza" },
                new MenuItem { Id = 73, Name = "Lazania (M)", Price = 1249m, Category = "Special Pizza" },
                new MenuItem { Id = 74, Name = "Pizzaco Special 4 Flavours (F)", Price = 2499m, Category = "Special Pizza" },

                // Pasta
                new MenuItem { Id = 75, Name = "Special Pasta (Half)", Price = 499m, Category = "Pasta" },
                new MenuItem { Id = 76, Name = "Special Pasta (Full)", Price = 749m, Category = "Pasta" },
                new MenuItem { Id = 77, Name = "Creamy Pasta (Half)", Price = 499m, Category = "Pasta" },
                new MenuItem { Id = 78, Name = "Creamy Pasta (Full)", Price = 799m, Category = "Pasta" },
                new MenuItem { Id = 79, Name = "Crunchy Pasta (Half)", Price = 499m, Category = "Pasta" },
                new MenuItem { Id = 80, Name = "Crunchy Pasta (Full)", Price = 799m, Category = "Pasta" },

                // Deals
                new MenuItem { Id = 81, Name = "Pizza Deal 1", Price = 1249m, Category = "Deals" },
                new MenuItem { Id = 82, Name = "Pizza Deal 2", Price = 1499m, Category = "Deals" },
                new MenuItem { Id = 83, Name = "Everyday Deal (Small)", Price = 1249m, Category = "Deals" },
                new MenuItem { Id = 84, Name = "Everyday Deal (Medium)", Price = 1499m, Category = "Deals" },
                new MenuItem { Id = 85, Name = "Everyday Deal (Large)", Price = 2199m, Category = "Deals" },
                new MenuItem { Id = 86, Name = "Everyday Deal (X-Large)", Price = 2649m, Category = "Deals" },
                new MenuItem { Id = 87, Name = "2 Person Deal", Price = 899m, Category = "Deals" },
                new MenuItem { Id = 88, Name = "3 Person Deal", Price = 1099m, Category = "Deals" },
                new MenuItem { Id = 89, Name = "5 Person Deal", Price = 2199m, Category = "Deals" },
                new MenuItem { Id = 90, Name = "Special Deal 1249", Price = 1249m, Category = "Deals" },

                // Dip Sauce
                new MenuItem { Id = 91, Name = "Dip Sauce", Price = 50m, Category = "Sauces" },
                new MenuItem { Id = 92, Name = "Smooke Sauce", Price = 50m, Category = "Sauces" },
                new MenuItem { Id = 93, Name = "Special Sauce", Price = 50m, Category = "Sauces" },

                // Beverages
                new MenuItem { Id = 94, Name = "Regular Drink", Price = 80m, Category = "Beverages" },
                new MenuItem { Id = 95, Name = "Tin Pack", Price = 120m, Category = "Beverages" },
                new MenuItem { Id = 96, Name = "500ml Drink", Price = 120m, Category = "Beverages" },
                new MenuItem { Id = 97, Name = "1 Liter Drink", Price = 160m, Category = "Beverages" },
                new MenuItem { Id = 98, Name = "1.5 Liter Drink", Price = 220m, Category = "Beverages" },
                new MenuItem { Id = 99, Name = "Small Mineral Water", Price = 60m, Category = "Beverages" },
                new MenuItem { Id = 100, Name = "Large Mineral Water", Price = 100m, Category = "Beverages" }
            );
        }
    }
}
