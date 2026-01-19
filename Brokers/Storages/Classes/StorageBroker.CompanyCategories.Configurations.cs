// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.CompanyCategories;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddCompanyCategoriesConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CompanyCategory>(entity =>
            {
                entity.ToTable("LUCompanyCategory");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.StudioId).HasMaxLength(4);
                entity.Property(f => f.Description).HasMaxLength(50);
            });
        }
    }
}
