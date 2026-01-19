// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.Manufacturers;
using RctDataFeed10.Api.Models.Foundations.Manufacturers.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.Manufacturers;

public partial class ManufacturerService : IManufacturerService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ManufacturerService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Manufacturer> AddManufacturerAsync(Manufacturer manufacturer) =>
        TryCatch(async () =>
        {
            await ValidateManufacturerOnAddAsync(manufacturer);
            return await this.storageBroker.InsertManufacturerAsync(manufacturer);

        });

    public ValueTask<Manufacturer> RetrieveManufacturerByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Manufacturer? maybeManufacturer = await this.storageBroker
                .SelectManufacturerByIdAsync(id);

            if (maybeManufacturer is null)
            {
                throw new NotFoundManufacturerException($"Manufacturer with id {id} not found.");
            }

            await ValidateStorageManufacturerAsync(maybeManufacturer, id);

            return maybeManufacturer;
        });

    public ValueTask<IQueryable<Manufacturer>> RetrieveAllManufacturersAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllManufacturersAsync());

    public ValueTask<Manufacturer> ModifyManufacturerAsync(Manufacturer manufacturer) =>
        TryCatch(async () =>
        {
            await ValidateManufacturerOnModifyAsync(manufacturer);

            Manufacturer? maybeManufacturer =
                await this.storageBroker.SelectManufacturerByIdAsync(manufacturer.Id);

            if (maybeManufacturer is null)
            {
                throw new NotFoundManufacturerException($"Manufacturer with id {manufacturer.Id} not found.");
            }

            await ValidateStorageManufacturerAsync(maybeManufacturer, manufacturer.Id);
            await ValidateAgainstStorageManufacturerOnModifyAsync(inputManufacturer: manufacturer, storageManufacturer: maybeManufacturer);

            return await this.storageBroker.UpdateManufacturerAsync(manufacturer);
        });

    public ValueTask<Manufacturer> RemoveManufacturerByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Manufacturer? maybeManufacturer = await this.storageBroker
                .SelectManufacturerByIdAsync(id);

            if (maybeManufacturer is null)
            {
                throw new NotFoundManufacturerException($"Manufacturer with id {id} not found.");
            }

            await ValidateStorageManufacturerAsync(maybeManufacturer, id);

            return await this.storageBroker
                .DeleteManufacturerAsync(maybeManufacturer);
        });
}

