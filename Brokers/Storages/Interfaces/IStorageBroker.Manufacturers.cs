// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Manufacturers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<Manufacturer> InsertManufacturerAsync(Manufacturer manufacturer);
    ValueTask<IQueryable<Manufacturer>> SelectAllManufacturersAsync();
    ValueTask<Manufacturer?> SelectManufacturerByIdAsync(Guid id);
    ValueTask<Manufacturer> UpdateManufacturerAsync(Manufacturer manufacturer);
    ValueTask<Manufacturer> DeleteManufacturerAsync(Manufacturer manufacturer);
}
