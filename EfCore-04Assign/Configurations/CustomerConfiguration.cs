using EfCore_04Assign.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_04Assign.Configurations
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(c => c.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(c => c.NationalId)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.DateOfBirth)
                   .IsRequired();

            builder.Property(c => c.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(c => c.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.Address)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.CustomerType)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasMany(c => c.CustomerAccounts)
                   .WithOne(ca => ca.Customer)
                   .HasForeignKey(ca => ca.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
