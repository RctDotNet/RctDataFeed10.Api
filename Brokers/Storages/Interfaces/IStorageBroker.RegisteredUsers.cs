// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.RegisteredUsers;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<RegisteredUser> InsertRegisteredUserAsync(RegisteredUser registeredUser);
    ValueTask<IQueryable<RegisteredUser>> SelectAllRegisteredUsersAsync();
    ValueTask<RegisteredUser?> SelectRegisteredUserByIdAsync(Guid iD);
    ValueTask<RegisteredUser> UpdateRegisteredUserAsync(RegisteredUser registeredUser);
    ValueTask<RegisteredUser> DeleteRegisteredUserAsync(RegisteredUser registeredUser);
}
