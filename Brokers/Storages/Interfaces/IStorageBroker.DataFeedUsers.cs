// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.DataFeedUsers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<DataFeedUser> InsertDataFeedUserAsync(DataFeedUser DataFeedUser);
    ValueTask<IQueryable<DataFeedUser>> SelectAllDataFeedUsersAsync();
    ValueTask<DataFeedUser> SelectDataFeedUserByIdAsync(Guid id);
    ValueTask<DataFeedUser> UpdateDataFeedUserAsync(DataFeedUser DataFeedUser);
    ValueTask<DataFeedUser> DeleteDataFeedUserAsync(DataFeedUser DataFeedUser);
}
