// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.People;

namespace RctDataFeed10.Api.Services.Foundations.People;

public partial interface IPersonService
{
    ValueTask<Person> AddPersonAsync(Person person);
    ValueTask<Person> RetrievePersonByIdAsync(Guid id);
    ValueTask<IQueryable<Person>> RetrieveAllPeopleAsync();
    ValueTask<Person> ModifyPersonAsync(Person person);
    ValueTask<Person> RemovePersonByIdAsync(Guid id);
}
