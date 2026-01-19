// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductToExcludes;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<ProductToExclude> ProductToExcludes { get; set; }

    public async ValueTask<ProductToExclude> InsertProductToExcludeAsync(ProductToExclude ProductToExclude) =>
        await InsertAsync(ProductToExclude);

    public async ValueTask<IQueryable<ProductToExclude>> SelectAllProductToExcludesAsync() =>
        await SelectAllAsync<ProductToExclude>();

    public async ValueTask<ProductToExclude> SelectProductToExcludeByIdAsync(Guid id) =>
        await SelectAsync<ProductToExclude>(id);

    public async ValueTask<ProductToExclude> UpdateProductToExcludeAsync(ProductToExclude ProductToExclude) =>
        await UpdateAsync(ProductToExclude);

    public async ValueTask<ProductToExclude> DeleteProductToExcludeAsync(ProductToExclude ProductToExclude) =>
        await DeleteAsync(ProductToExclude);
}
