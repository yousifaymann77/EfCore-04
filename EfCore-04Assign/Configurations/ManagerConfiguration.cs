using EfCore_04Assign.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_04Assign.Configurations
{
    internal class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Managers");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(m => m.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(m => m.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(m => m.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(m => m.HireDate)
                   .IsRequired();

            builder.HasOne(m => m.Branch)
                   .WithOne(b => b.Manager)
                   .HasForeignKey<Manager>(m => m.BranchCode)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                    new Manager
                    {
                        Id = 1,
                        FullName = "Yousif Ayman",
                        Email = "Yousef@bank.com",
                        PhoneNumber = "01012345678",
                        HireDate = new DateTime(2020, 1, 15),
                        BranchCode = "MNF-01"
                    },
                    new Manager
                    {
                        Id = 2,
                        FullName = "Mohamed Ahmed",
                        Email = "mohamed@bank.com",
                        PhoneNumber = "01098765432",
                        HireDate = new DateTime(2021, 5, 10),
                        BranchCode = "ALX-01"
                    });
        }
    }
}
