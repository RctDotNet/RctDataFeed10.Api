// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Customers;

namespace RctDataFeed10.Api.Brokers.Storages
{
    public partial class StorageBroker
    {
        private static void AddCustomersConfigurations(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customer");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).ValueGeneratedOnAdd();
                entity.Property(f => f.AccountNumber).HasMaxLength(8);
                entity.Property(f => f.BranchCode).HasMaxLength(3);
                entity.Property(f => f.RegisteredName).HasMaxLength(50);
                entity.Property(f => f.TradingAs).HasMaxLength(50);
                entity.Property(f => f.PriceLevel).HasMaxLength(1).IsRequired(false);
                entity.Property(f => f.CustomerCategoryId).ValueGeneratedOnAdd();
                entity.Property(f => f.CompanyTypeId).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.RegistrationNumber).HasMaxLength(20);
                entity.Property(f => f.VatNumber).HasMaxLength(20).IsRequired(false);
                entity.Property(f => f.TvLicenceNumber).HasMaxLength(20).IsRequired(false);
                entity.Property(f => f.PaymentTerms).ValueGeneratedOnAdd();
                entity.Property(f => f.AccountManagerId).ValueGeneratedOnAdd();
                entity.Property(f => f.CreditControllerId).ValueGeneratedOnAdd();
                entity.Property(f => f.StatusReason).HasMaxLength(256).IsRequired(false);
                entity.Property(f => f.IntelIPINumber).HasMaxLength(50).IsRequired(false);
                entity.Property(f => f.DateFirstInvoice).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.DateLastInvoice).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.DateLastPayment).ValueGeneratedOnAdd().IsRequired(false);
                entity.Property(f => f.TypeId).ValueGeneratedOnAdd();
                entity.Property(f => f.StatusId).ValueGeneratedOnAdd();
                entity.Property(f => f.Identifier).ValueGeneratedOnAdd();
                entity.Property(f => f.CreatedBy).ValueGeneratedOnAdd();
                entity.Property(f => f.ModifiedBy).ValueGeneratedOnAdd();
                entity.Property(f => f.DateCreated).ValueGeneratedOnAdd();
                entity.Property(f => f.DateModified).ValueGeneratedOnAdd();
            });
        }
    }
}
