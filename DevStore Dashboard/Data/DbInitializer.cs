using DevStore_Dashboard.Models;

namespace DevStore_Dashboard.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Categories.Any()) return; // إذا كانت البيانات موجودة مسبقاً لا تضف شيئاً

            var electronics = new Category { Name = "إلكترونيات", Description = "أجهزة ومعدات إلكترونية" };
            var accessories = new Category { Name = "إكسسوارات", Description = "ملحقات الحاسوب والموبايل" };

            context.Categories.AddRange(electronics, accessories);
            context.SaveChanges();

            var p1 = new Product { Name = "شاشة قيمنق 27 بوصة", SKU = "DISP-27-001", Price = 1250.00m, StockQuantity = 15, CategoryId = electronics.Id };
            var p2 = new Product { Name = "كيبورد ميكانيكي RGB", SKU = "KEY-RGB-002", Price = 350.00m, StockQuantity = 40, CategoryId = accessories.Id };
            var p3 = new Product { Name = "ماوس وايرليس احترافي", SKU = "MOU-WL-003", Price = 220.00m, StockQuantity = 4, CategoryId = accessories.Id };

            context.Products.AddRange(p1, p2, p3);
            context.SaveChanges();

            var order = new Order
            {
                CustomerName = "أحمد علي",
                CustomerEmail = "ahmed@example.com",
                OrderDate = DateTime.Now.AddDays(-2),
                Status = OrderStatus.Delivered,
                TotalAmount = 1600.00m
            };

            context.Orders.Add(order);
            context.SaveChanges();
        }
    }
}