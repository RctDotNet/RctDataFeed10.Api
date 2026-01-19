// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.WarpSubClasses;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<WarpSubClass> WarpSubClasses { get; set; }

    public async ValueTask<WarpSubClass> InsertWarpSubClassAsync(WarpSubClass warpSubClass) =>
        await InsertAsync(warpSubClass);

    public async ValueTask<IQueryable<WarpSubClass>> SelectAllWarpSubClassesAsync() =>
        await SelectAllAsync<WarpSubClass>();

    public async ValueTask<WarpSubClass?> SelectWarpSubClassByIdAsync(Guid id) =>
        await SelectAsync<WarpSubClass>(id);

    public async ValueTask<WarpSubClass> UpdateWarpSubClassAsync(WarpSubClass warpSubClass) =>
        await UpdateAsync(warpSubClass);

    public async ValueTask<WarpSubClass> DeleteWarpSubClassAsync(WarpSubClass warpSubClass) =>
        await DeleteAsync(warpSubClass);
}
