// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductToExcludes;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<ProductToExclude> InsertProductToExcludeAsync(ProductToExclude ProductToExclude);
    ValueTask<IQueryable<ProductToExclude>> SelectAllProductToExcludesAsync();
    ValueTask<ProductToExclude> SelectProductToExcludeByIdAsync(Guid id);
    ValueTask<ProductToExclude> UpdateProductToExcludeAsync(ProductToExclude ProductToExclude);
    ValueTask<ProductToExclude> DeleteProductToExcludeAsync(ProductToExclude ProductToExclude);
}
