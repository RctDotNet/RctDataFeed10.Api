// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Manufacturers;

namespace RctDataFeed10.Api.Services.Foundations.Manufacturers;

public partial interface IManufacturerService
{
    ValueTask<Manufacturer> AddManufacturerAsync(Manufacturer manufacturer);
    ValueTask<Manufacturer> RetrieveManufacturerByIdAsync(Guid id);
    ValueTask<IQueryable<Manufacturer>> RetrieveAllManufacturersAsync();
    ValueTask<Manufacturer> ModifyManufacturerAsync(Manufacturer manufacturer);
    ValueTask<Manufacturer> RemoveManufacturerByIdAsync(Guid id);
}
