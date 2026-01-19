// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Views;

namespace RctDataFeed10.Api.Services.Views;

public partial interface IRegisteredUserViewService
{
    ValueTask<IQueryable<RegisteredUserView>> RetrieveAllRegisteredUsersViewAsync();
    ValueTask<RegisteredUserView?> RetrieveRegisteredUserViewByAccountNumberAsync(string accountNumber);
}
