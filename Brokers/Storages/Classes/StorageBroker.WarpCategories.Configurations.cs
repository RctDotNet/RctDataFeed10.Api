// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.WarpCategories;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddWarpCategoriesConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WarpCategory>(entity =>
            {
                entity.ToTable("LUWarpCategory");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.Description).HasMaxLength(50);
            });
        }
    }
}
