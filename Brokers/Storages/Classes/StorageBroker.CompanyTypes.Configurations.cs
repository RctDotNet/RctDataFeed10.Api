// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.CompanyTypes;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddCompanyTypesConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CompanyType>(entity =>
            {
                entity.ToTable("LUCompanyType");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.StudioId).HasMaxLength(50);
                entity.Property(f => f.Description).HasMaxLength(50);
            });
        }
    }
}
