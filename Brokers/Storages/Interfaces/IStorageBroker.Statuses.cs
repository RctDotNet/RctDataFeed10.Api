// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Statuses;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<Status> InsertStatusAsync(Status status);
    ValueTask<IQueryable<Status>> SelectAllStatusesAsync();
    ValueTask<Status?> SelectStatusByIdAsync(Guid id);
    ValueTask<Status> UpdateStatusAsync(Status status);
    ValueTask<Status> DeleteStatusAsync(Status status);
}
