// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.CustomerBalances;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddCustomerBalancesConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerBalance>(entity =>
            {
                entity.ToTable("CustomerBalance");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.AccountNumber).HasMaxLength(8);
                entity.Property(f => f.ReportDate).ValueGeneratedOnAdd();
            });
        }
    }
}
