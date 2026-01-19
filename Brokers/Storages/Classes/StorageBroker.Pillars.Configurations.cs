// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Pillars;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddPillarsConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pillar>(entity =>
            {
                entity.ToTable("LUPillar");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.Description).HasMaxLength(50);
            });
        }
    }
}
