// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.AspNetCore.Mvc;

using RctDataFeed10.Api.Models.Foundations.People;
using RctDataFeed10.Api.Models.Foundations.People.Exceptions;
using RctDataFeed10.Api.Services.Foundations.People;

using RESTFulSense.Controllers;

namespace RctDataFeed10.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class PeopleController : RESTFulController
{
    private readonly IPersonService PersonService;

    public PeopleController(IPersonService PersonService) =>
        this.PersonService = PersonService;

    [HttpPost]
    public async ValueTask<ActionResult<Person>> PostPersonAsync(Person person)
    {
        try
        {
            Person addedPerson =
                await this.PersonService.AddPersonAsync(person);

            return Created(addedPerson);
        }
        catch (PersonValidationException personValidationException)
        {
            return BadRequest(personValidationException.InnerException);
        }
        catch (PersonDependencyValidationException personDependencyValidationException)
            when (personDependencyValidationException.InnerException is AlreadyExistsPersonException)
        {
            return Conflict(personDependencyValidationException.InnerException);
        }
        catch (PersonDependencyValidationException personDependencyValidationException)
        {
            return BadRequest(personDependencyValidationException.InnerException);
        }
        catch (PersonDependencyException personValidationException)
        {
            return InternalServerError(personValidationException);
        }
        catch (PersonServiceException personServiceException)
        {
            return InternalServerError(personServiceException);
        }
    }


    [HttpGet]
    public async ValueTask<ActionResult<IQueryable<Person>>> GetAllPeople()
    {
        try
        {
            IQueryable<Person> retrievedPeople =
                await this.PersonService.RetrieveAllPeopleAsync();

            return Ok(retrievedPeople);
        }
        catch (PersonDependencyException PersonDependencyException)
        {
            return InternalServerError(PersonDependencyException);
        }
        catch (PersonServiceException PersonServiceException)
        {
            return InternalServerError(PersonServiceException);
        }
    }

    [HttpGet("{id}")]
    public async ValueTask<ActionResult<Person>> GetPersonByIdAsync(Guid id)
    {
        try
        {
            Person Person = await this.PersonService.RetrievePersonByIdAsync(id);

            return Ok(Person);
        }
        catch (PersonValidationException PersonValidationException)
            when (PersonValidationException.InnerException is NotFoundPersonException)
        {
            return NotFound(PersonValidationException.InnerException);
        }
        catch (PersonValidationException PersonValidationException)
        {
            return BadRequest(PersonValidationException.InnerException);
        }
        catch (PersonDependencyException PersonDependencyException)
        {
            return InternalServerError(PersonDependencyException);
        }
        catch (PersonServiceException PersonServiceException)
        {
            return InternalServerError(PersonServiceException);
        }
    }

    [HttpPut]
    public async ValueTask<ActionResult<Person>> PutPersonAsync(Person person)
    {
        try
        {
            Person modifiedPerson =
                await this.PersonService.ModifyPersonAsync(person);

            return Ok(modifiedPerson);
        }
        catch (PersonValidationException PersonValidationException)
            when (PersonValidationException.InnerException is NotFoundPersonException)
        {
            return NotFound(PersonValidationException.InnerException);
        }
        catch (PersonValidationException PersonValidationException)
        {
            return BadRequest(PersonValidationException.InnerException);
        }
        catch (PersonDependencyValidationException PersonDependencyValidationException)
           when (PersonDependencyValidationException.InnerException is AlreadyExistsPersonException)
        {
            return Conflict(PersonDependencyValidationException.InnerException);
        }
        catch (PersonDependencyException PersonDependencyException)
        {
            return InternalServerError(PersonDependencyException);
        }
        catch (PersonServiceException PersonServiceException)
        {
            return InternalServerError(PersonServiceException);
        }
    }

    [HttpDelete("{id}")]
    public async ValueTask<ActionResult<Person>> DeletePersonByIdAsync(Guid id)
    {
        try
        {
            Person deletedPerson =
                await this.PersonService.RemovePersonByIdAsync(id);

            return Ok(deletedPerson);
        }
        catch (PersonValidationException PersonValidationException)
            when (PersonValidationException.InnerException is NotFoundPersonException)
        {
            return NotFound(PersonValidationException.InnerException);
        }
        catch (PersonValidationException PersonValidationException)
        {
            return BadRequest(PersonValidationException.InnerException);
        }
        catch (PersonDependencyValidationException PersonDependencyValidationException)
            when (PersonDependencyValidationException.InnerException is LockedPersonException)
        {
            return Locked(PersonDependencyValidationException.InnerException);
        }
        catch (PersonDependencyValidationException PersonDependencyValidationException)
        {
            return BadRequest(PersonDependencyValidationException);
        }
        catch (PersonDependencyException PersonDependencyException)
        {
            return InternalServerError(PersonDependencyException);
        }
        catch (PersonServiceException PersonServiceException)
        {
            return InternalServerError(PersonServiceException);
        }
    }
}
