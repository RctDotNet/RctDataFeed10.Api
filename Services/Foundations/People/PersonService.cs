// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.People;
using RctDataFeed10.Api.Models.Foundations.People.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.People;

public partial class PersonService : IPersonService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public PersonService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Person> AddPersonAsync(Person person) =>
        TryCatch(async () =>
        {
            await ValidatePersonOnAddAsync(person);
            return await this.storageBroker.InsertPersonAsync(person);

        });

    public ValueTask<Person> RetrievePersonByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Person? maybePerson = await this.storageBroker
                .SelectPersonByIdAsync(id);

            if (maybePerson is null)
            {
                throw new NotFoundPersonException($"Person with id {id} not found.");
            }

            await ValidateStoragePersonAsync(maybePerson, id);

            return maybePerson;
        });

    public ValueTask<IQueryable<Person>> RetrieveAllPeopleAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllPeopleAsync());

    public ValueTask<Person> ModifyPersonAsync(Person person) =>
        TryCatch(async () =>
        {
            await ValidatePersonOnModifyAsync(person);

            Person? maybePerson =
                await this.storageBroker.SelectPersonByIdAsync(person.Id);

            if (maybePerson is null)
            {
                throw new NotFoundPersonException($"Person with id {person.Id} not found.");
            }

            await ValidateStoragePersonAsync(maybePerson, person.Id);
            await ValidateAgainstStoragePersonOnModifyAsync(inputPerson: person, storagePerson: maybePerson);

            return await this.storageBroker.UpdatePersonAsync(person);
        });

    public ValueTask<Person> RemovePersonByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Person? maybePerson = await this.storageBroker
                .SelectPersonByIdAsync(id);

            if (maybePerson is null)
            {
                throw new NotFoundPersonException($"Person with id {id} not found.");
            }

            await ValidateStoragePersonAsync(maybePerson, id);

            return await this.storageBroker
                .DeletePersonAsync(maybePerson);
        });
}

