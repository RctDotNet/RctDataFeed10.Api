// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductLines;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<ProductLine> ProductLines { get; set; }

    public async ValueTask<ProductLine> InsertProductLineAsync(ProductLine productLine) =>
        await InsertAsync(productLine);

    public async ValueTask<IQueryable<ProductLine>> SelectAllProductLinesAsync() =>
        await SelectAllAsync<ProductLine>();

    public async ValueTask<ProductLine?> SelectProductLineByIdAsync(Guid id) =>
        await SelectAsync<ProductLine>(id);

    public async ValueTask<ProductLine> UpdateProductLineAsync(ProductLine productLine) =>
        await UpdateAsync(productLine);

    public async ValueTask<ProductLine> DeleteProductLineAsync(ProductLine productLine) =>
        await DeleteAsync(productLine);
}
