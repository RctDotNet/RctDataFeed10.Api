// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.People;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<Person> People { get; set; }

    public async ValueTask<Person> InsertPersonAsync(Person person) =>
        await InsertAsync(person);

    public async ValueTask<IQueryable<Person>> SelectAllPeopleAsync() =>
        await SelectAllAsync<Person>();

    public async ValueTask<Person?> SelectPersonByIdAsync(Guid id)
    {
        return await SelectAsync<Person>(id);
    }

    public async ValueTask<Person> UpdatePersonAsync(Person person) =>
        await UpdateAsync(person);

    public async ValueTask<Person> DeletePersonAsync(Person person) =>
        await DeleteAsync(person);
}
