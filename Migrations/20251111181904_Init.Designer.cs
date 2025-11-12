using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PharmacyApp.Data;

#nullable disable

namespace PharmacyApp.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20251111181904_Init")]
    partial class Init
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "7.0.11");

            modelBuilder.Entity("PharmacyApp.Models.Customer", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("City")
                        .HasColumnType("TEXT");

                    b.Property<string>("Email")
                        .HasColumnType("TEXT");

                    b.Property<string>("FullName")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<string>("Phone")
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("Customers");
                });

            modelBuilder.Entity("PharmacyApp.Models.Medicine", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<string>("ImageUrl")
                        .HasColumnType("TEXT");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<decimal>("Price")
                        .HasColumnType("TEXT");

                    b.Property<int>("Stock")
                        .HasColumnType("INTEGER");

                    b.Property<int?>("SupplierId")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("SupplierId");

                    b.ToTable("Medicines");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            Description = "Облекчава болка и температура. Подходящ за възрастни и деца над 6 години. Използва се при главоболие, настинки и грип.",
                            ImageUrl = "aspirin.jpg",
                            Name = "Парацетамол 500mg",
                            Price = 6.00m,
                            Stock = 20
                        },
                        new
                        {
                            Id = 2,
                            Description = "Комбинирано обезболяващо при умерена до силна болка. Съдържа парацетамол и трамадол. Да се приема само по лекарско предписание.",
                            ImageUrl = "doreta.jpg",
                            Name = "Дорета",
                            Price = 15.00m,
                            Stock = 10
                        },
                        new
                        {
                            Id = 3,
                            Description = "Подсилва защитните сили на организма. Подходящ при настинки, вируси и отпадналост. Съдържа витамини и растителни екстракти.",
                            ImageUrl = "Имуностимулатор.jpg",
                            Name = "Имуностимулатор",
                            Price = 25.00m,
                            Stock = 30
                        },
                        new
                        {
                            Id = 4,
                            Description = "Помагат за регулиране на нивата на кръвната захар. Подходящи за хора с диабет тип 2. Да се приемат по схема, препоръчана от лекар.",
                            ImageUrl = "diabet.jpg",
                            Name = "Таблетки за диабет",
                            Price = 9.00m,
                            Stock = 25
                        },
                        new
                        {
                            Id = 5,
                            Description = "Класическо лекарство за облекчаване на болка, възпаление и температура. Също така подпомага кръвообращението при определени състояния.",
                            ImageUrl = "aspirin.jpg",
                            Name = "Аспирин",
                            Price = 5.50m,
                            Stock = 50
                        },
                        new
                        {
                            Id = 6,
                            Description = "Нестероидно противовъзпалително средство. Помага при болка, настинка, зъбобол и температура. Да не се използва при стомашни проблеми.",
                            ImageUrl = "ibuprofen.jpg",
                            Name = "Ибупрофен",
                            Price = 8.00m,
                            Stock = 40
                        },
                        new
                        {
                            Id = 7,
                            Description = "Облекчава главоболие, зъбобол и мускулни болки. Подходящ за настинка и грип. Съдържа ибупрофен с бързо действие.",
                            ImageUrl = "nurofen.jpeg",
                            Name = "Нурофен",
                            Price = 7.50m,
                            Stock = 35
                        },
                        new
                        {
                            Id = 8,
                            Description = "Използва се при високо кръвно налягане и сърдечни заболявания. Намалява натоварването на сърцето и стабилизира пулса.",
                            ImageUrl = "konkor.jpg",
                            Name = "Конкор",
                            Price = 12.00m,
                            Stock = 18
                        });
                });

            modelBuilder.Entity("PharmacyApp.Models.Order", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("TEXT");

                    b.Property<int?>("CustomerId")
                        .HasColumnType("INTEGER");

                    b.HasKey("Id");

                    b.HasIndex("CustomerId");

                    b.ToTable("Orders");
                });

            modelBuilder.Entity("PharmacyApp.Models.OrderItem", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<int>("MedicineId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("OrderId")
                        .HasColumnType("INTEGER");

                    b.Property<int>("Quantity")
                        .HasColumnType("INTEGER");

                    b.Property<decimal>("UnitPrice")
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.HasIndex("MedicineId");

                    b.HasIndex("OrderId");

                    b.ToTable("OrderItems");
                });

            modelBuilder.Entity("PharmacyApp.Models.Supplier", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<string>("Phone")
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("Suppliers");
                });

            modelBuilder.Entity("PharmacyApp.Models.User", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("TEXT");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<string>("Username")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("Users");
                });

            modelBuilder.Entity("PharmacyApp.Models.Medicine", b =>
                {
                    b.HasOne("PharmacyApp.Models.Supplier", "Supplier")
                        .WithMany("Medicines")
                        .HasForeignKey("SupplierId");

                    b.Navigation("Supplier");
                });

            modelBuilder.Entity("PharmacyApp.Models.Order", b =>
                {
                    b.HasOne("PharmacyApp.Models.Customer", "Customer")
                        .WithMany()
                        .HasForeignKey("CustomerId");

                    b.Navigation("Customer");
                });

            modelBuilder.Entity("PharmacyApp.Models.OrderItem", b =>
                {
                    b.HasOne("PharmacyApp.Models.Medicine", "Medicine")
                        .WithMany("OrderItems")
                        .HasForeignKey("MedicineId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("PharmacyApp.Models.Order", "Order")
                        .WithMany("OrderItems")
                        .HasForeignKey("OrderId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Medicine");

                    b.Navigation("Order");
                });

            modelBuilder.Entity("PharmacyApp.Models.Medicine", b =>
                {
                    b.Navigation("OrderItems");
                });

            modelBuilder.Entity("PharmacyApp.Models.Order", b =>
                {
                    b.Navigation("OrderItems");
                });

            modelBuilder.Entity("PharmacyApp.Models.Supplier", b =>
                {
                    b.Navigation("Medicines");
                });
#pragma warning restore 612, 618
        }
    }
}
