// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Views;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<RegisteredUserView> RegisteredUserViews { get; set; }

    public async ValueTask<IQueryable<RegisteredUserView>> SelectAllRegisteredUsersViewAsync() =>
        await SelectAllAsync<RegisteredUserView>();

    public async ValueTask<RegisteredUserView?> SelectRegisteredUserViewByAccountNumberAsync(string accountNumber) =>
        await this.RegisteredUserViews
            .FirstOrDefaultAsync(registeredUserView =>
                registeredUserView.AccountNumber == accountNumber);
}

