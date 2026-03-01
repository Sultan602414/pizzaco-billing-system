namespace Pizzaco.Core
{
    public class BillItem
    {
        public int Id { get; set; }
        
        public int BillId { get; set; }
        public Bill? Bill { get; set; }
        
        public int MenuItemId { get; set; }
        public MenuItem? MenuItem { get; set; }
        
        public string ItemName { get; set; } = string.Empty;
        
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
