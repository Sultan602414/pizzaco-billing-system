using System;
using System.Collections.Generic;

namespace Pizzaco.Core
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = string.Empty;
        
        // Optional path or URL for image (can be left null or empty)
        public string ImagePath { get; set; } = string.Empty;
    }
}
