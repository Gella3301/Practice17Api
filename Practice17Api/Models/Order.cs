namespace Practice17Api.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Создан";
        public decimal TotalAmount { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        // Связь многие-ко-многим с блюдами
        public List<Dish> Dishes { get; set; } = new();
    }
}
