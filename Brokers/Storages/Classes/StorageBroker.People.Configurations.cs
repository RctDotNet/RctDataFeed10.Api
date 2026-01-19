// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.People;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddPeopleConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>(entity =>
            {
                entity.ToTable("Person");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.Branch).HasMaxLength(3);
                entity.Property(f => f.UserName).HasMaxLength(50);
                entity.Property(f => f.EmployeeId).HasMaxLength(50);
                entity.Property(f => f.EmployeeNumber).HasMaxLength(50).IsRequired(false);
                entity.Property(f => f.Email).HasMaxLength(128);
                entity.Property(f => f.FirstName).HasMaxLength(50);
                entity.Property(f => f.MiddleName).HasMaxLength(50).IsRequired(false);
                entity.Property(f => f.LastName).HasMaxLength(50);
                entity.Property(f => f.Title).HasMaxLength(50).IsRequired(false);
                entity.Property(f => f.DateOfBirth).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.DateStarted).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.DateEnded).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.Salutation).HasMaxLength(50).IsRequired(false);
                entity.Property(f => f.DepartmentId).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.JobTitleId).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.TypeId).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.StatusId).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.Identifier).ValueGeneratedOnAdd();
                entity.Property(f => f.CreatedBy).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.ModifiedBy).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.DateCreated).ValueGeneratedOnAdd();
                entity.Property(f => f.DateModified).ValueGeneratedOnAdd();
                entity.Property(f => f.Password).HasMaxLength(500).IsRequired(false);
            });
        }
    }
}
