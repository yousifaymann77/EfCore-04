using EfCore_04Assign.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_04Assign.Configurations
{
    internal class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(a => a.AccountNumber);

            builder.Property(a => a.AccountNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(a => a.CurrentBalance)
                   .IsRequired()
                   .HasPrecision(18, 2);

            builder.Property(a => a.AccountType)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(a => a.OpeningDate)
                   .IsRequired();

            builder.HasOne(a => a.Branch)
                   .WithMany(b => b.Accounts)
                   .HasForeignKey(a => a.BranchCode)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(a => a.Transactions)
                   .WithOne(t => t.Account)
                   .HasForeignKey(t => t.AccountNumber)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(a => a.CustomerAccounts)
                   .WithOne(ca => ca.Account)
                   .HasForeignKey(ca => ca.AccountNumber)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
