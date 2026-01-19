// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.ProductToExcludes;

namespace RctDataFeed10.Api.Services.Foundations.ProductToExcludes;

public partial class ProductToExcludeService : IProductToExcludeService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ProductToExcludeService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ProductToExclude> AddProductToExcludeAsync(ProductToExclude ProductToExclude) =>
        TryCatch(async () =>
        {
            await ValidateProductToExcludeOnAddAsync(ProductToExclude);
            return await this.storageBroker.InsertProductToExcludeAsync(ProductToExclude);

        });

    public ValueTask<ProductToExclude> RetrieveProductToExcludeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductToExclude maybeProductToExclude = await this.storageBroker
                .SelectProductToExcludeByIdAsync(id);

            await ValidateStorageProductToExcludeAsync(maybeProductToExclude, id);

            return maybeProductToExclude;
        });

    public ValueTask<IQueryable<ProductToExclude>> RetrieveAllProductToExcludesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllProductToExcludesAsync());

    public ValueTask<ProductToExclude> ModifyProductToExcludeAsync(ProductToExclude ProductToExclude) =>
                TryCatch(async () =>
                {
                    await ValidateProductToExcludeOnModifyAsync(ProductToExclude);

                    ProductToExclude maybeProductToExclude =
                        await this.storageBroker.SelectProductToExcludeByIdAsync(ProductToExclude.Id);

                    await ValidateStorageProductToExcludeAsync(maybeProductToExclude, ProductToExclude.Id);
                    await ValidateAgainstStorageProductToExcludeOnModifyAsync(inputProductToExclude: ProductToExclude, storageProductToExclude: maybeProductToExclude);

                    return await this.storageBroker.UpdateProductToExcludeAsync(ProductToExclude);
                });

    public ValueTask<ProductToExclude> RemoveProductToExcludeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductToExclude maybeProductToExclude = await this.storageBroker
                .SelectProductToExcludeByIdAsync(id);

            await ValidateStorageProductToExcludeAsync(maybeProductToExclude, id);

            return await this.storageBroker
                .DeleteProductToExcludeAsync(maybeProductToExclude);
        });
}

