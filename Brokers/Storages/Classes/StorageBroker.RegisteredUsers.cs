// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.RegisteredUsers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<RegisteredUser> RegisteredUsers { get; set; }

    public async ValueTask<RegisteredUser> InsertRegisteredUserAsync(RegisteredUser registeredUser) =>
        await InsertAsync(registeredUser);

    public async ValueTask<IQueryable<RegisteredUser>> SelectAllRegisteredUsersAsync() =>
        await SelectAllAsync<RegisteredUser>();

    public async ValueTask<RegisteredUser?> SelectRegisteredUserByIdAsync(Guid iD) =>
        await SelectAsync<RegisteredUser>(iD);

    public async ValueTask<RegisteredUser> UpdateRegisteredUserAsync(RegisteredUser registeredUser) =>
        await UpdateAsync(registeredUser);

    public async ValueTask<RegisteredUser> DeleteRegisteredUserAsync(RegisteredUser registeredUser) =>
        await DeleteAsync(registeredUser);
}
