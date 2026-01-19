// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.DataFeedUsers;

namespace RctDataFeed10.Api.Services.Foundations.DataFeedUsers;

public partial interface IDataFeedUserService
{
    ValueTask<DataFeedUser> AddDataFeedUserAsync(DataFeedUser DataFeedUser);
    ValueTask<DataFeedUser> RetrieveDataFeedUserByIdAsync(Guid id);
    ValueTask<IQueryable<DataFeedUser>> RetrieveAllDataFeedUsersAsync();
    ValueTask<DataFeedUser> ModifyDataFeedUserAsync(DataFeedUser DataFeedUser);
    ValueTask<DataFeedUser> RemoveDataFeedUserByIdAsync(Guid id);
}
