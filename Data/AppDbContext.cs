using Microsoft.EntityFrameworkCore;
using PharmacyApp.Models;

namespace PharmacyApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

      
        public DbSet<Medicine> Medicines { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;
        public DbSet<Supplier> Suppliers { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

         
            modelBuilder.Entity<Medicine>().HasData(
                new Medicine
                {
                    Id = 1,
                    Name = "Парацетамол 500mg",
                    Description = "Облекчава болка и температура. Подходящ за възрастни и деца над 6 години. Използва се при главоболие, настинки и грип.",
                    Price = 6.00m,
                    Stock = 20,
                    ImageUrl = "aspirin.jpg"
                },
                new Medicine
                {
                    Id = 2,
                    Name = "Дорета",
                    Description = "Комбинирано обезболяващо при умерена до силна болка. Съдържа парацетамол и трамадол. Да се приема само по лекарско предписание.",
                    Price = 15.00m,
                    Stock = 10,
                    ImageUrl = "doreta.jpg"
                },
                new Medicine
                {
                    Id = 3,
                    Name = "Имуностимулатор",
                    Description = "Подсилва защитните сили на организма. Подходящ при настинки, вируси и отпадналост. Съдържа витамини и растителни екстракти.",
                    Price = 25.00m,
                    Stock = 30,
                    ImageUrl = "Имуностимулатор.jpg"
                },
                new Medicine
                {
                    Id = 4,
                    Name = "Таблетки за диабет",
                    Description = "Помагат за регулиране на нивата на кръвната захар. Подходящи за хора с диабет тип 2. Да се приемат по схема, препоръчана от лекар.",
                    Price = 9.00m,
                    Stock = 25,
                    ImageUrl = "diabet.jpg"
                },
                new Medicine
                {
                    Id = 5,
                    Name = "Аспирин",
                    Description = "Класическо лекарство за облекчаване на болка, възпаление и температура. Също така подпомага кръвообращението при определени състояния.",
                    Price = 5.50m,
                    Stock = 50,
                    ImageUrl = "aspirin.jpg"
                },
                new Medicine
                {
                    Id = 6,
                    Name = "Ибупрофен",
                    Description = "Нестероидно противовъзпалително средство. Помага при болка, настинка, зъбобол и температура. Да не се използва при стомашни проблеми.",
                    Price = 8.00m,
                    Stock = 40,
                    ImageUrl = "ibuprofen.jpg"
                },
                new Medicine
                {
                    Id = 7,
                    Name = "Нурофен",
                    Description = "Облекчава главоболие, зъбобол и мускулни болки. Подходящ за настинка и грип. Съдържа ибупрофен с бързо действие.",
                    Price = 7.50m,
                    Stock = 35,
                    ImageUrl = "nurofen.jpeg"
                },
                new Medicine
                {
                    Id = 8,
                    Name = "Конкор",
                    Description = "Използва се при високо кръвно налягане и сърдечни заболявания. Намалява натоварването на сърцето и стабилизира пулса.",
                    Price = 12.00m,
                    Stock = 18,
                    ImageUrl = "konkor.jpg"
                }
            );
        }
    }
}
