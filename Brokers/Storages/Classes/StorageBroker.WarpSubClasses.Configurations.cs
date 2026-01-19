// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.WarpSubClasses;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddWarpSubClassesConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WarpSubClass>(entity =>
            {
                entity.ToTable("LUWarpSubClasses");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.SubClassId).HasMaxLength(50);
                entity.Property(f => f.SubClass).HasMaxLength(100);
                entity.Property(f => f.SubCategory).HasMaxLength(50);
                entity.Property(f => f.Category).HasMaxLength(50);
                entity.Property(f => f.WarpCategoryId).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.WarpSubCategoryId).ValueGeneratedOnAdd().IsRequired(false);
            });
        }
    }
}
