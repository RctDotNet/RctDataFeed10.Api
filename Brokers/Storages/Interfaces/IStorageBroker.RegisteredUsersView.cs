// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Views;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<IQueryable<RegisteredUserView>> SelectAllRegisteredUsersViewAsync();
    ValueTask<RegisteredUserView?> SelectRegisteredUserViewByAccountNumberAsync(string accountNumber);
}
