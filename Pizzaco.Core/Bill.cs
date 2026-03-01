using System;
using System.Collections.Generic;

namespace Pizzaco.Core
{
    public class Bill
    {
        public int Id { get; set; }
        public string BillNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        
        public ICollection<BillItem> BillItems { get; set; } = new List<BillItem>();
    }
}
