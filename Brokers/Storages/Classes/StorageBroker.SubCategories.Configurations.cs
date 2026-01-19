// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.SubCategories;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddSubCategoriesConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SubCategory>(entity =>
            {
                entity.ToTable("LUSubCategory");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.StudioId).HasMaxLength(4);
                entity.Property(f => f.ClassId).HasMaxLength(4);
                entity.Property(f => f.Code).HasMaxLength(50);
                entity.Property(f => f.Description).HasMaxLength(50);
            });
        }
    }
}
