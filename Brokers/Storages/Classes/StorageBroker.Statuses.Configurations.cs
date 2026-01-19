// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Statuses;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddStatusesConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Status>(entity =>
            {
                entity.ToTable("LUStatus");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.StudioId).HasMaxLength(50);
                entity.Property(f => f.Description).HasMaxLength(50);
                entity.Property(f => f.CategoryId).HasMaxLength(50);
                entity.Property(f => f.Category).HasMaxLength(50).IsRequired(false);
            });
        }
    }
}
