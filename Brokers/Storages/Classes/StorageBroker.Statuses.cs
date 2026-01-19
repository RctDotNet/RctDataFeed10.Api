// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Statuses;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<Status> Statuses { get; set; }

    public async ValueTask<Status> InsertStatusAsync(Status status) =>
        await InsertAsync(status);

    public async ValueTask<IQueryable<Status>> SelectAllStatusesAsync() =>
        await SelectAllAsync<Status>();

    public async ValueTask<Status?> SelectStatusByIdAsync(Guid id) =>
        await SelectAsync<Status>(id);

    public async ValueTask<Status> UpdateStatusAsync(Status status) =>
        await UpdateAsync(status);

    public async ValueTask<Status> DeleteStatusAsync(Status status) =>
        await DeleteAsync(status);
}
