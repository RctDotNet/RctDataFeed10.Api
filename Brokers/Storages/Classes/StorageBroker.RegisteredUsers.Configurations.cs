// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.RegisteredUsers;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddRegisteredUsersConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RegisteredUser>(entity =>
            {
                entity.ToTable("RegisteredUser");
                entity.HasKey(f => f.ID);
                entity.Property(f => f.ID).ValueGeneratedOnAdd();
                entity.Property(f => f.AccountNumber).HasMaxLength(8);
                entity.Property(f => f.Branch).HasMaxLength(3);
                entity.Property(f => f.Level).HasMaxLength(1);
                entity.Property(f => f.Contact).HasMaxLength(50);
                entity.Property(f => f.Email).HasMaxLength(50);
                entity.Property(f => f.Mobile).HasMaxLength(50);
                entity.Property(f => f.Status).HasMaxLength(50);
                entity.Property(f => f.CreatedBy).HasMaxLength(50).IsRequired(true);
                entity.Property(f => f.ModifiedBy).HasMaxLength(50).IsRequired(true);
                entity.Property(f => f.DateCreated).ValueGeneratedOnAdd().IsRequired(true);
                entity.Property(f => f.DateModified).ValueGeneratedOnAdd().IsRequired(true);
            });
        }
    }
}
