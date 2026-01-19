// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds;

namespace RctDataFeed10.Api.Services.Foundations.ProductToExcludePerUserIds;

public partial interface IProductToExcludePerUserIdService
{
    ValueTask<ProductToExcludePerUserId> AddProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId);
    ValueTask<ProductToExcludePerUserId> RetrieveProductToExcludePerUserIdByIdAsync(Guid id);
    ValueTask<IQueryable<ProductToExcludePerUserId>> RetrieveAllProductToExcludePerUserIdsAsync();
    ValueTask<ProductToExcludePerUserId> ModifyProductToExcludePerUserIdAsync(ProductToExcludePerUserId ProductToExcludePerUserId);
    ValueTask<ProductToExcludePerUserId> RemoveProductToExcludePerUserIdByIdAsync(Guid id);
}
