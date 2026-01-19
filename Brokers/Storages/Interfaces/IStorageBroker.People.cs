// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.People;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<Person> InsertPersonAsync(Person person);
    ValueTask<IQueryable<Person>> SelectAllPeopleAsync();
    ValueTask<Person?> SelectPersonByIdAsync(Guid id);
    ValueTask<Person> UpdatePersonAsync(Person person);
    ValueTask<Person> DeletePersonAsync(Person person);
}
