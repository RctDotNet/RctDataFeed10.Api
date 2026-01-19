// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<ProductLinesToExclude> ProductLinesToExcludes { get; set; }

    public async ValueTask<ProductLinesToExclude> InsertProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude) =>
        await InsertAsync(ProductLinesToExclude);

    public async ValueTask<IQueryable<ProductLinesToExclude>> SelectAllProductLinesToExcludesAsync() =>
        await SelectAllAsync<ProductLinesToExclude>();

    public async ValueTask<ProductLinesToExclude> SelectProductLinesToExcludeByIdAsync(Guid id) =>
        await SelectAsync<ProductLinesToExclude>(id);

    public async ValueTask<ProductLinesToExclude> UpdateProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude) =>
        await UpdateAsync(ProductLinesToExclude);

    public async ValueTask<ProductLinesToExclude> DeleteProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude) =>
        await DeleteAsync(ProductLinesToExclude);
}
