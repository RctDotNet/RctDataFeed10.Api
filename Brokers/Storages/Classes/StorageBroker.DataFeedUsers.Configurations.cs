// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.DataFeedUsers;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddDataFeedUserConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DataFeedUser>(entity =>
            {
                entity.ToTable("RctDataFeedUser");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.Displayname).HasMaxLength(128);
                entity.Property(f => f.Email).HasMaxLength(128);
                entity.Property(f => f.UserId).ValueGeneratedOnAdd();
                entity.Property(f => f.Role).HasMaxLength(50);
                entity.Property(f => f.PasswordHash).IsRequired();
            });
        }
    }
}
