using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Pizzaco.Core;
using Pizzaco.Data;

namespace Pizzaco.Services
{
    public class MenuService
    {
        public List<MenuItem> GetAllMenuItems()
        {
            using var context = new PizzacoDbContext();
            return context.MenuItems.ToList();
        }

        public List<MenuItem> SearchMenuItems(string searchTerm, string category)
        {
            using var context = new PizzacoDbContext();
            var query = context.MenuItems.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var lowerSearchTerm = searchTerm.ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(lowerSearchTerm));
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "All")
            {
                query = query.Where(m => m.Category == category);
            }

            return query.ToList();
        }

        public List<string> GetCategories()
        {
            using var context = new PizzacoDbContext();
            var categories = context.MenuItems
                .Select(m => m.Category)
                .Distinct()
                .ToList();
            
            categories.Insert(0, "All");
            return categories;
        }
    }
}
