// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<ProductLinesToExclude> InsertProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude);
    ValueTask<IQueryable<ProductLinesToExclude>> SelectAllProductLinesToExcludesAsync();
    ValueTask<ProductLinesToExclude> SelectProductLinesToExcludeByIdAsync(Guid id);
    ValueTask<ProductLinesToExclude> UpdateProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude);
    ValueTask<ProductLinesToExclude> DeleteProductLinesToExcludeAsync(ProductLinesToExclude ProductLinesToExclude);
}
