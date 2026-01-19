// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<ProductToExcludePerUserId> ProductToExcludePerUserIds { get; set; }

    public async ValueTask<ProductToExcludePerUserId> InsertProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId) =>
        await InsertAsync(ProductToExcludePerUserId);

    public async ValueTask<IQueryable<ProductToExcludePerUserId>> SelectAllProductToExcludePerUserIdsAsync() =>
        await SelectAllAsync<ProductToExcludePerUserId>();

    public async ValueTask<ProductToExcludePerUserId> SelectProductToExcludePerUserIdByIdAsync(Guid id) =>
        await SelectAsync<ProductToExcludePerUserId>(id);

    public async ValueTask<ProductToExcludePerUserId> UpdateProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId) =>
        await UpdateAsync(ProductToExcludePerUserId);

    public async ValueTask<ProductToExcludePerUserId> DeleteProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId) =>
        await DeleteAsync(ProductToExcludePerUserId);
}
