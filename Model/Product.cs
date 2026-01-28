namespace Product_Management.Model
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public bool IsActive { get; set; }
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
    }
}
