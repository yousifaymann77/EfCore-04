using EfCore_04Assign.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore_04Assign
{
    internal class BankDbContext : DbContext
    {

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=NationalBankDB;Trusted_Connection=True;TrustServerCertificate=True");
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.ApplyConfigurationsFromAssembly(
                    typeof(Account).Assembly);
            }

            public DbSet<Branch> Branches { get; set; }
            public DbSet<Manager> Managers { get; set; }
            public DbSet<Account> Accounts { get; set; }
            public DbSet<Customer> Customers { get; set; }
            public DbSet<Transaction> Transactions { get; set; }
            public DbSet<CustomerAccount> CustomerAccounts { get; set; }
    }
}



