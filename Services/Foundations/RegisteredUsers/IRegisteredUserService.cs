// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.RegisteredUsers;

namespace RctDataFeed10.Api.Services.Foundations.RegisteredUsers;

public partial interface IRegisteredUserService
{
    ValueTask<RegisteredUser> AddRegisteredUserAsync(RegisteredUser registeredUser);
    ValueTask<RegisteredUser> RetrieveRegisteredUserByIdAsync(Guid iD);
    ValueTask<IQueryable<RegisteredUser>> RetrieveAllRegisteredUsersAsync();
    ValueTask<RegisteredUser> ModifyRegisteredUserAsync(RegisteredUser registeredUser);
    ValueTask<RegisteredUser> RemoveRegisteredUserByIdAsync(Guid iD);
}
