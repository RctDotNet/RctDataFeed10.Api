// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddProductToExcludePerUserIdConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductToExcludePerUserId>(entity =>
            {
                entity.ToTable("RctDatFeedProductToExcludePerUserId");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.UserId).ValueGeneratedOnAdd();
                entity.Property(f => f.Code).HasMaxLength(64);
            });
        }
    }
}
