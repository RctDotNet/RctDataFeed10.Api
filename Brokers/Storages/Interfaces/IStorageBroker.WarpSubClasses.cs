// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.WarpSubClasses;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<WarpSubClass> InsertWarpSubClassAsync(WarpSubClass warpSubClass);
    ValueTask<IQueryable<WarpSubClass>> SelectAllWarpSubClassesAsync();
    ValueTask<WarpSubClass?> SelectWarpSubClassByIdAsync(Guid id);
    ValueTask<WarpSubClass> UpdateWarpSubClassAsync(WarpSubClass warpSubClass);
    ValueTask<WarpSubClass> DeleteWarpSubClassAsync(WarpSubClass warpSubClass);
}
