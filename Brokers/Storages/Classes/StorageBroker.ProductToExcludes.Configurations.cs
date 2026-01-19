// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductToExcludes;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddProductToExcludeConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductToExclude>(entity =>
            {
                entity.ToTable("RctDatFeedProductToExclude");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.Code).HasMaxLength(64);
            });
        }
    }
}
