// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductLines;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddProductLinesConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductLine>(entity =>
            {
                entity.ToTable("LUProductLine");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.Description).HasMaxLength(50);
                entity.Property(f => f.PillarId).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.PersonId).ValueGeneratedOnAdd().IsRequired(false);
            });
        }
    }
}
