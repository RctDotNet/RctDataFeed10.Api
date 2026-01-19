// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes;

namespace RctDataFeed10.Api.Services.Foundations.ProductLinesToExcludes;

public partial class ProductLinesToExcludeService : IProductLinesToExcludeService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ProductLinesToExcludeService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ProductLinesToExclude> AddProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude) =>
        TryCatch(async () =>
        {
            await ValidateProductLinesToExcludeOnAddAsync(ProductLinesToExclude);
            return await this.storageBroker.InsertProductLinesToExcludeAsync(ProductLinesToExclude);

        });

    public ValueTask<ProductLinesToExclude> RetrieveProductLinesToExcludeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductLinesToExclude maybeProductLinesToExclude = await this.storageBroker
                .SelectProductLinesToExcludeByIdAsync(id);

            await ValidateStorageProductLinesToExcludeAsync(maybeProductLinesToExclude, id);

            return maybeProductLinesToExclude;
        });

    public ValueTask<IQueryable<ProductLinesToExclude>> RetrieveAllProductLinesToExcludesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllProductLinesToExcludesAsync());

    public ValueTask<ProductLinesToExclude> ModifyProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude) =>
                TryCatch(async () =>
                {
                    await ValidateProductLinesToExcludeOnModifyAsync(ProductLinesToExclude);

                    ProductLinesToExclude maybeProductLinesToExclude =
                        await this.storageBroker.SelectProductLinesToExcludeByIdAsync(ProductLinesToExclude.Id);

                    await ValidateStorageProductLinesToExcludeAsync(maybeProductLinesToExclude, ProductLinesToExclude.Id);
                    await ValidateAgainstStorageProductLinesToExcludeOnModifyAsync(inputProductLinesToExclude: ProductLinesToExclude, storageProductLinesToExclude: maybeProductLinesToExclude);

                    return await this.storageBroker.UpdateProductLinesToExcludeAsync(ProductLinesToExclude);
                });

    public ValueTask<ProductLinesToExclude> RemoveProductLinesToExcludeByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductLinesToExclude maybeProductLinesToExclude = await this.storageBroker
                .SelectProductLinesToExcludeByIdAsync(id);

            await ValidateStorageProductLinesToExcludeAsync(maybeProductLinesToExclude, id);

            return await this.storageBroker
                .DeleteProductLinesToExcludeAsync(maybeProductLinesToExclude);
        });
}

