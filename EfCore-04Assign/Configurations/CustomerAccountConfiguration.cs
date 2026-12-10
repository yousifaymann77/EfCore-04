using EfCore_04Assign.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_04Assign.Configurations
{
    internal class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.ToTable("CustomerAccounts");

            builder.HasKey(ca => new{ ca.CustomerId, ca.AccountNumber});

            builder.Property(ca => ca.OwnershipType)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(ca => ca.OwnershipStartDate)
                   .IsRequired();

            builder.Property(ca => ca.AccountStatus)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasOne(ca => ca.Customer)
                   .WithMany(c => c.CustomerAccounts)
                   .HasForeignKey(ca => ca.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ca => ca.Account)
                   .WithMany(a => a.CustomerAccounts)
                   .HasForeignKey(ca => ca.AccountNumber)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
