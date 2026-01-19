// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.WarpSubCategories;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddWarpSubCategoriesConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WarpSubCategory>(entity =>
            {
                entity.ToTable("LUWarpSubCategory");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.WarpCategoryId).ValueGeneratedOnAdd();
                entity.Property(f => f.Description).HasMaxLength(50);
            });
        }
    }
}
