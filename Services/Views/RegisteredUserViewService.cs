// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Views;

namespace RctDataFeed10.Api.Services.Views;

public partial class RegisteredUserViewService : IRegisteredUserViewService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public RegisteredUserViewService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public async ValueTask<IQueryable<RegisteredUserView>> RetrieveAllRegisteredUsersViewAsync()
    {
        return await this.storageBroker.SelectAllRegisteredUsersViewAsync();
    }

    public async ValueTask<RegisteredUserView?> RetrieveRegisteredUserViewByAccountNumberAsync(string accountNumber)
    {
        return await this.storageBroker.SelectRegisteredUserViewByAccountNumberAsync(accountNumber);
    }
}

