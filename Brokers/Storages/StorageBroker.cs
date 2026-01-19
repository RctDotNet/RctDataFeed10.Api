// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using EFxceptions;

using Microsoft.EntityFrameworkCore;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker : EFxceptionsContext, IStorageBroker
{
    private readonly IConfiguration configuration;

    public StorageBroker(IConfiguration configuration)
    {
        this.configuration = configuration ??
            throw new ArgumentNullException(nameof(configuration));
    }

    private async ValueTask<T> InsertAsync<T>(T @object) where T : class
    {
        ArgumentNullException.ThrowIfNull(@object);

        this.Entry(@object).State = EntityState.Added;
        await this.SaveChangesAsync();

        return @object;
    }

    private ValueTask<IQueryable<T>> SelectAllAsync<T>() where T : class
    {
        IQueryable<T> query = Set<T>();
        return new ValueTask<IQueryable<T>>(query);
    }

    private async ValueTask<T?> SelectAsync<T>(params object[] objectIds) where T : class
    {
        ArgumentNullException.ThrowIfNull(objectIds);
        return await FindAsync<T>(objectIds);
    }

    private async ValueTask<T> UpdateAsync<T>(T @object) where T : class
    {
        ArgumentNullException.ThrowIfNull(@object);

        this.Entry(@object).State = EntityState.Modified;
        await this.SaveChangesAsync();

        return @object;
    }

    private async ValueTask<T> DeleteAsync<T>(T @object) where T : class
    {
        ArgumentNullException.ThrowIfNull(@object);

        this.Entry(@object).State = EntityState.Deleted;
        await this.SaveChangesAsync();

        return @object;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        AddCustomersConfigurations(modelBuilder);
        AddCustomerBalancesConfigurations(modelBuilder);
        AddCategoriesConfigurations(modelBuilder);
        AddCompanyCategoriesConfigurations(modelBuilder);
        AddCompanyTypesConfigurations(modelBuilder);
        AddManufacturersConfigurations(modelBuilder);
        AddPeopleConfigurations(modelBuilder);
        AddPillarsConfigurations(modelBuilder);
        AddProductLinesConfigurations(modelBuilder);
        AddStatusesConfigurations(modelBuilder);
        AddSubCategoriesConfigurations(modelBuilder);
        AddWarpCategoriesConfigurations(modelBuilder);
        AddWarpSubCategoriesConfigurations(modelBuilder);
        AddWarpSubClassesConfigurations(modelBuilder);
        AddExclusionsPerCustomerConfigurations(modelBuilder);
        AddProductLinesToExcludeConfigurations(modelBuilder);
        AddDataFeedUserConfigurations(modelBuilder);
        AddProductToExcludeConfigurations(modelBuilder);
        AddProductToExcludePerUserIdConfigurations(modelBuilder);
        AddRegisteredUsersConfigurations(modelBuilder);
        AddRegisteredUsersViewConfigurations(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        ArgumentNullException.ThrowIfNull(optionsBuilder);

        string? connectionString = this.configuration.GetConnectionString(name: "DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        //optionsBuilder.UseSqlServer(connectionString);

        optionsBuilder.UseSqlServer(connectionString, options =>
        {
            // Disable batching to avoid OUTPUT clauses that conflict with triggers
            options.MaxBatchSize(1);
        });
    }

    //public override void Dispose()
    //{
    //    base.Dispose();
    //}
}
