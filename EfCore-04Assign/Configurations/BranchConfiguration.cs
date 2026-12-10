using EfCore_04Assign.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_04Assign.Configurations
{
    internal class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Entities.Branch> builder)
        {
            builder.ToTable("Branches");

            builder.HasKey(b => b.Code);

            builder.Property(b => b.Code)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.Property(b => b.Name)
                       .IsRequired()
                       .HasMaxLength(100);

            builder.Property(b => b.Address)
                       .IsRequired()
                       .HasMaxLength(200);

            builder.Property(b => b.PhoneNumber)
                       .IsRequired()
                       .HasMaxLength(20);

            builder.HasOne(b => b.Manager)
                       .WithOne(m => m.Branch)
                       .HasForeignKey<Manager>(m => m.BranchCode)
                       .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(b => b.Accounts)
                       .WithOne(a => a.Branch)
                       .HasForeignKey(a => a.BranchCode)
                       .OnDelete(DeleteBehavior.Restrict);


            builder.HasData(
                            new Branch
                            {
                                Code = "MNF-01",
                                Name = "Menofia Main Branch",
                                Address = "Paris street , ShebinElkom",
                                PhoneNumber = "0223456789"
                            },
                            new Branch
                            {
                                Code = "ALX-01",
                                Name = "Alexandria Branch",
                                Address = "Stanley, Alexandria",
                                PhoneNumber = "0334567890"
                            });

        }
    }
}
