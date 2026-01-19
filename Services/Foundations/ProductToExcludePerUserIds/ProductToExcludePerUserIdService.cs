// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds;

namespace RctDataFeed10.Api.Services.Foundations.ProductToExcludePerUserIds;

public partial class ProductToExcludePerUserIdService : IProductToExcludePerUserIdService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ProductToExcludePerUserIdService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ProductToExcludePerUserId> AddProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId) =>
        TryCatch(async () =>
        {
            await ValidateProductToExcludePerUserIdOnAddAsync(ProductToExcludePerUserId);
            return await this.storageBroker.InsertProductToExcludePerUserIdAsync(ProductToExcludePerUserId);

        });

    public ValueTask<ProductToExcludePerUserId> RetrieveProductToExcludePerUserIdByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductToExcludePerUserId maybeProductToExcludePerUserId = await this.storageBroker
                .SelectProductToExcludePerUserIdByIdAsync(id);

            await ValidateStorageProductToExcludePerUserIdAsync(maybeProductToExcludePerUserId, id);

            return maybeProductToExcludePerUserId;
        });

    public ValueTask<IQueryable<ProductToExcludePerUserId>> RetrieveAllProductToExcludePerUserIdsAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllProductToExcludePerUserIdsAsync());

    public ValueTask<ProductToExcludePerUserId> ModifyProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId) =>
                TryCatch(async () =>
                {
                    await ValidateProductToExcludePerUserIdOnModifyAsync(ProductToExcludePerUserId);

                    ProductToExcludePerUserId maybeProductToExcludePerUserId =
                        await this.storageBroker.SelectProductToExcludePerUserIdByIdAsync(ProductToExcludePerUserId.Id);

                    await ValidateStorageProductToExcludePerUserIdAsync(maybeProductToExcludePerUserId, ProductToExcludePerUserId.Id);
                    await ValidateAgainstStorageProductToExcludePerUserIdOnModifyAsync(inputProductToExcludePerUserId: ProductToExcludePerUserId, storageProductToExcludePerUserId: maybeProductToExcludePerUserId);

                    return await this.storageBroker.UpdateProductToExcludePerUserIdAsync(ProductToExcludePerUserId);
                });

    public ValueTask<ProductToExcludePerUserId> RemoveProductToExcludePerUserIdByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductToExcludePerUserId maybeProductToExcludePerUserId = await this.storageBroker
                .SelectProductToExcludePerUserIdByIdAsync(id);

            await ValidateStorageProductToExcludePerUserIdAsync(maybeProductToExcludePerUserId, id);

            return await this.storageBroker
                .DeleteProductToExcludePerUserIdAsync(maybeProductToExcludePerUserId);
        });
}

