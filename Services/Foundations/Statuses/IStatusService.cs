// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Statuses;

namespace RctDataFeed10.Api.Services.Foundations.Statuses;

public partial interface IStatusService
{
    ValueTask<Status> AddStatusAsync(Status status);
    ValueTask<Status> RetrieveStatusByIdAsync(Guid id);
    ValueTask<IQueryable<Status>> RetrieveAllStatusesAsync();
    ValueTask<Status> ModifyStatusAsync(Status status);
    ValueTask<Status> RemoveStatusByIdAsync(Guid id);
}
