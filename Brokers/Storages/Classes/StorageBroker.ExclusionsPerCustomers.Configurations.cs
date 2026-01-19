// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddExclusionsPerCustomerConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExclusionsPerCustomer>(entity =>
            {
                entity.ToTable("RctDataFeedExclusionsPerCustomer");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.AccountNumber).HasMaxLength(8);
                entity.Property(f => f.ProductLine).HasMaxLength(50);
            });
        }
    }
}
