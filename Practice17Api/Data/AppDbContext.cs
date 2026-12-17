using Microsoft.EntityFrameworkCore;
using Practice17Api.Models;

namespace Practice17Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Dish>()
                .HasOne(d => d.Category)
                .WithMany(c => c.Dishes)
                .HasForeignKey(d => d.CategoryId);


            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId);


            modelBuilder.Entity<Order>()
                .HasMany(o => o.Dishes)
                .WithMany(d => d.Orders);

            modelBuilder.Entity<Category>().HasData(
          new Category { Id = 1, Name = "Пицца", Description = "Итальянская выпечка" },
          new Category { Id = 2, Name = "Бургеры", Description = "Мясные сэндвичи" },
          new Category { Id = 3, Name = "Суши", Description = "Японская кухня" },
          new Category { Id = 4, Name = "Напитки", Description = "Холодные и горячие" },
          new Category { Id = 5, Name = "Десерты", Description = "Сладкое" }
      );

            modelBuilder.Entity<Dish>().HasData(
                new Dish { Id = 1, Name = "Маргарита", Price = 550, Description = "Томаты, моцарелла", CategoryId = 1 },
                new Dish { Id = 2, Name = "Пепперони", Price = 650, Description = "Острая колбаса", CategoryId = 1 },
                new Dish { Id = 3, Name = "Чизбургер", Price = 350, Description = "Говядина, сыр", CategoryId = 2 },
                new Dish { Id = 4, Name = "Филадельфия", Price = 700, Description = "Лосось, сыр", CategoryId = 3 },
                new Dish { Id = 5, Name = "Кола", Price = 150, Description = "0.5 л", CategoryId = 4 }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, FullName = "Иван Иванов", Phone = "+79001112233", Address = "ул. Ленина, 1" },
                new Customer { Id = 2, FullName = "Петр Петров", Phone = "+79004445566", Address = "ул. Мира, 5" },
                new Customer { Id = 3, FullName = "Анна Смирнова", Phone = "+79007778899", Address = "пр. Победы, 10" },
                new Customer { Id = 4, FullName = "Елена Кузнецова", Phone = "+79002223344", Address = "ул. Гагарина, 3" },
                new Customer { Id = 5, FullName = "Дмитрий Соколов", Phone = "+79005556677", Address = "ул. Советская, 7" }
            );
            modelBuilder.Entity<Order>().HasData(
         new Order { Id = 1, OrderDate = DateTime.Parse("2026-12-01"), Status = "Доставлен", TotalAmount = 550, CustomerId = 1 },
         new Order { Id = 2, OrderDate = DateTime.Parse("2026-12-02"), Status = "В пути", TotalAmount = 650, CustomerId = 2 },
         new Order { Id = 3, OrderDate = DateTime.Parse("2026-12-03"), Status = "Создан", TotalAmount = 350, CustomerId = 3 },
         new Order { Id = 4, OrderDate = DateTime.Parse("2026-12-04"), Status = "Доставлен", TotalAmount = 700, CustomerId = 4 },
         new Order { Id = 5, OrderDate = DateTime.Parse("2026-12-05"), Status = "Отменен", TotalAmount = 150, CustomerId = 5 }
     );
          
            modelBuilder.Entity("DishOrder").HasData(
                new { OrdersId = 1, DishesId = 1 },
                new { OrdersId = 2, DishesId = 2 },
                new { OrdersId = 3, DishesId = 3 },
                new { OrdersId = 4, DishesId = 4 },
                new { OrdersId = 5, DishesId = 5 }
            );
        }
        
        
    }


}
