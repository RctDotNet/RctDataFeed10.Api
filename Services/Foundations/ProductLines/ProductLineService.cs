// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.ProductLines;
using RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.ProductLines;

public partial class ProductLineService : IProductLineService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public ProductLineService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<ProductLine> AddProductLineAsync(ProductLine productLine) =>
        TryCatch(async () =>
        {
            await ValidateProductLineOnAddAsync(productLine);
            return await this.storageBroker.InsertProductLineAsync(productLine);

        });

    public ValueTask<ProductLine> RetrieveProductLineByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductLine? maybeProductLine = await this.storageBroker
                .SelectProductLineByIdAsync(id);

            if (maybeProductLine is null)
            {
                throw new NotFoundProductLineException($"ProductLine with id {id} not found.");
            }

            await ValidateStorageProductLineAsync(maybeProductLine, id);

            return maybeProductLine;
        });

    public ValueTask<IQueryable<ProductLine>> RetrieveAllProductLinesAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllProductLinesAsync());

    public ValueTask<ProductLine> ModifyProductLineAsync(ProductLine productLine) =>
        TryCatch(async () =>
        {
            await ValidateProductLineOnModifyAsync(productLine);

            ProductLine? maybeProductLine =
                await this.storageBroker.SelectProductLineByIdAsync(productLine.Id);

            if (maybeProductLine is null)
            {
                throw new NotFoundProductLineException($"ProductLine with id {productLine.Id} not found.");
            }

            await ValidateStorageProductLineAsync(maybeProductLine, productLine.Id);
            await ValidateAgainstStorageProductLineOnModifyAsync(inputProductLine: productLine, storageProductLine: maybeProductLine);

            return await this.storageBroker.UpdateProductLineAsync(productLine);
        });

    public ValueTask<ProductLine> RemoveProductLineByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            ProductLine? maybeProductLine = await this.storageBroker
                .SelectProductLineByIdAsync(id);

            if (maybeProductLine is null)
            {
                throw new NotFoundProductLineException($"ProductLine with id {id} not found.");
            }

            await ValidateStorageProductLineAsync(maybeProductLine, id);

            return await this.storageBroker
                .DeleteProductLineAsync(maybeProductLine);
        });
}

