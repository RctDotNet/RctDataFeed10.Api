// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.DataFeedUsers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<DataFeedUser> DataFeedUsers { get; set; }

    public async ValueTask<DataFeedUser> InsertDataFeedUserAsync(DataFeedUser DataFeedUser) =>
        await InsertAsync(DataFeedUser);

    public async ValueTask<IQueryable<DataFeedUser>> SelectAllDataFeedUsersAsync() =>
        await SelectAllAsync<DataFeedUser>();

    public async ValueTask<DataFeedUser> SelectDataFeedUserByIdAsync(Guid id) =>
        await SelectAsync<DataFeedUser>(id);

    public async ValueTask<DataFeedUser> UpdateDataFeedUserAsync(DataFeedUser DataFeedUser) =>
        await UpdateAsync(DataFeedUser);

    public async ValueTask<DataFeedUser> DeleteDataFeedUserAsync(DataFeedUser DataFeedUser) =>
        await DeleteAsync(DataFeedUser);
}
