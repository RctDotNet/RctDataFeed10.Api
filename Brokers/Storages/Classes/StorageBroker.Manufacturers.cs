// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Manufacturers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<Manufacturer> Manufacturers { get; set; }

    public async ValueTask<Manufacturer> InsertManufacturerAsync(Manufacturer manufacturer) =>
        await InsertAsync(manufacturer);

    public async ValueTask<IQueryable<Manufacturer>> SelectAllManufacturersAsync() =>
        await SelectAllAsync<Manufacturer>();

    public async ValueTask<Manufacturer?> SelectManufacturerByIdAsync(Guid id)
    {
        return await SelectAsync<Manufacturer>(id);
    }

    public async ValueTask<Manufacturer> UpdateManufacturerAsync(Manufacturer manufacturer) =>
        await UpdateAsync(manufacturer);

    public async ValueTask<Manufacturer> DeleteManufacturerAsync(Manufacturer manufacturer) =>
        await DeleteAsync(manufacturer);
}
