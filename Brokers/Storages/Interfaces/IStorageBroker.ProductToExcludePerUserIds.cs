// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<ProductToExcludePerUserId> InsertProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId);
    ValueTask<IQueryable<ProductToExcludePerUserId>> SelectAllProductToExcludePerUserIdsAsync();
    ValueTask<ProductToExcludePerUserId> SelectProductToExcludePerUserIdByIdAsync(Guid id);
    ValueTask<ProductToExcludePerUserId> UpdateProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId);
    ValueTask<ProductToExcludePerUserId> DeleteProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId);
}
