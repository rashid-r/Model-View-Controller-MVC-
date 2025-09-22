namespace MVC_Learning.Models
{
    public class ProductEntity
    {
        public Guid Id { get; set; }=new Guid();
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal Stock { get; set; }

    }
}
