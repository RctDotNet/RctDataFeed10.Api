// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.People;
using RctDataFeed10.Api.Models.Foundations.People.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.People;

public partial class PersonService
{
    static async ValueTask ValidatePersonOnAddAsync(Person person)
    {
        ValidatePersonIsNotNull(person);

        Validate(
        (Rule: await IsInvalidAsync(person.Id), Parameter: nameof(Person.Id)),
        (Rule: await IsInvalidAsync(person.Branch), Parameter: nameof(Person.Branch)),
        (Rule: await IsInvalidAsync(person.UserName), Parameter: nameof(Person.UserName)),
        (Rule: await IsInvalidAsync(person.EmployeeId), Parameter: nameof(Person.EmployeeId)),
        (Rule: await IsInvalidAsync(person.Email), Parameter: nameof(Person.Email)),
        (Rule: await IsInvalidAsync(person.FirstName), Parameter: nameof(Person.FirstName)),
        (Rule: await IsInvalidAsync(person.LastName), Parameter: nameof(Person.LastName)),
        (Rule: await IsInvalidAsync(person.Identifier), Parameter: nameof(Person.Identifier)),
        (Rule: await IsInvalidAsync(person.DateCreated), Parameter: nameof(Person.DateCreated)),
        (Rule: await IsInvalidAsync(person.DateModified), Parameter: nameof(Person.DateModified)),
        (Rule: await IsInvalidLengthAsync(person.Branch, 3), Parameter: nameof(Person.Branch)),
        (Rule: await IsInvalidLengthAsync(person.UserName, 50), Parameter: nameof(Person.UserName)),
        (Rule: await IsInvalidLengthAsync(person.EmployeeId, 50), Parameter: nameof(Person.EmployeeId)),
        (Rule: await IsInvalidLengthAsync(person.EmployeeNumber ?? string.Empty, 50), Parameter: nameof(Person.EmployeeNumber)),
        (Rule: await IsInvalidLengthAsync(person.Email, 128), Parameter: nameof(Person.Email)),
        (Rule: await IsInvalidLengthAsync(person.FirstName, 50), Parameter: nameof(Person.FirstName)),
        (Rule: await IsInvalidLengthAsync(person.MiddleName ?? string.Empty, 50), Parameter: nameof(Person.MiddleName)),
        (Rule: await IsInvalidLengthAsync(person.LastName, 50), Parameter: nameof(Person.LastName)),
        (Rule: await IsInvalidLengthAsync(person.Title ?? string.Empty, 50), Parameter: nameof(Person.Title)),
        (Rule: await IsInvalidLengthAsync(person.Salutation ?? string.Empty, 50), Parameter: nameof(Person.Salutation)),
        (Rule: await IsInvalidLengthAsync(person.Password ?? string.Empty, 500), Parameter: nameof(Person.Password))
        );
    }

    static async ValueTask ValidatePersonOnModifyAsync(Person person)
    {
        ValidatePersonIsNotNull(person);

        Validate(
        (Rule: await IsInvalidAsync(person.Id), Parameter: nameof(Person.Id)),
        (Rule: await IsInvalidAsync(person.Branch), Parameter: nameof(Person.Branch)),
        (Rule: await IsInvalidAsync(person.UserName), Parameter: nameof(Person.UserName)),
        (Rule: await IsInvalidAsync(person.EmployeeId), Parameter: nameof(Person.EmployeeId)),
        (Rule: await IsInvalidAsync(person.Email), Parameter: nameof(Person.Email)),
        (Rule: await IsInvalidAsync(person.FirstName), Parameter: nameof(Person.FirstName)),
        (Rule: await IsInvalidAsync(person.LastName), Parameter: nameof(Person.LastName)),
        (Rule: await IsInvalidAsync(person.Identifier), Parameter: nameof(Person.Identifier)),
        (Rule: await IsInvalidAsync(person.DateCreated), Parameter: nameof(Person.DateCreated)),
        (Rule: await IsInvalidAsync(person.DateModified), Parameter: nameof(Person.DateModified)),
        (Rule: await IsInvalidLengthAsync(person.Branch, 3), Parameter: nameof(Person.Branch)),
        (Rule: await IsInvalidLengthAsync(person.UserName, 50), Parameter: nameof(Person.UserName)),
        (Rule: await IsInvalidLengthAsync(person.EmployeeId, 50), Parameter: nameof(Person.EmployeeId)),
        (Rule: await IsInvalidLengthAsync(person.EmployeeNumber ?? string.Empty, 50), Parameter: nameof(Person.EmployeeNumber)),
        (Rule: await IsInvalidLengthAsync(person.Email, 128), Parameter: nameof(Person.Email)),
        (Rule: await IsInvalidLengthAsync(person.FirstName, 50), Parameter: nameof(Person.FirstName)),
        (Rule: await IsInvalidLengthAsync(person.MiddleName ?? string.Empty, 50), Parameter: nameof(Person.MiddleName)),
        (Rule: await IsInvalidLengthAsync(person.LastName, 50), Parameter: nameof(Person.LastName)),
        (Rule: await IsInvalidLengthAsync(person.Title ?? string.Empty, 50), Parameter: nameof(Person.Title)),
        (Rule: await IsInvalidLengthAsync(person.Salutation ?? string.Empty, 50), Parameter: nameof(Person.Salutation)),
        (Rule: await IsInvalidLengthAsync(person.Password ?? string.Empty, 500), Parameter: nameof(Person.Password))
        );
    }

    private static ValueTask<dynamic> IsInvalidAsync(Guid id) => new(new
    {
        Condition = id == Guid.Empty,
        Message = "Guid is invalid"
    });

    private static ValueTask<dynamic> IsInvalidAsync(int id) => new(new
    {
        Condition = id == 0,
        Message = "Integer is invalid"
    });

    private static ValueTask<dynamic> IsInvalidAsync(decimal value) => new(new
    {
        Condition = !decimal.TryParse(value.ToString(), out _),
        Message = "Decimal value is invalid"
    });

    private static ValueTask<dynamic> IsInvalidAsync(string name) =>
       new(new
       {
           Condition = String.IsNullOrWhiteSpace(name),
           Message = "Text is required"
       });

    private static ValueTask<dynamic> IsInvalidAsync(DateTimeOffset date) => new(new
    {
        Condition = date == default,
        Message = "Date is invalid"
    });

    private static ValueTask<dynamic> IsInvalidAsync(DateOnly date) => new(new
    {
        Condition = date == default,
        Message = "Date Only is invalid"
    });

    private static async ValueTask<dynamic> IsInvalidLengthAsync(string text, int maxLength) => new
    {
        Condition = await IsExceedingLengthAsync(text, maxLength),
        Message = $"Person Name exceed max length of {maxLength} characters"
    };

    private static ValueTask<bool> IsExceedingLengthAsync(string text, int maxLength) =>
        new((text ?? string.Empty).Length > maxLength);

    private static async ValueTask<dynamic> IsInvalidUrlAsync(string url) => new
    {
        Condition = await IsValidUrlAsync(url) is false,
        Message = "Url is invalid"
    };

    private static ValueTask<dynamic> IsNotSameAsync(
        string first,
        string second,
        string secondName) => new(new
        {
            Condition = first != second,
            Message = $"Text is not the same as {secondName}"
        });

    public static ValueTask<bool> IsValidUrlAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return new ValueTask<bool>(false);
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult))
        {
            return new ValueTask<bool>(false);
        }

        return new ValueTask<bool>(uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }

    private static async ValueTask ValidateIdAsync(Guid id) =>
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(Person.Id)));

    private static void ValidatePersonIsNotNull(Person person)
    {
        if (person is null)
        {
            throw new NullPersonException(message: "Person is null");
        }
    }

    private static ValueTask ValidateStoragePersonAsync(Person maybePerson, Guid id)
    {
        if (maybePerson is null)
        {
            throw new NotFoundPersonException(
                message: $"Person not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStoragePersonOnModifyAsync(
        Person inputPerson, Person storagePerson)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputPerson.CreatedBy?.ToString() ?? string.Empty,
                second: storagePerson.CreatedBy?.ToString() ?? string.Empty,
                secondName: nameof(Person.CreatedBy)),

            Parameter: nameof(Person.CreatedBy)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidPersonException = new InvalidPersonException(
            message: "Person is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidPersonException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidPersonException.ThrowIfContainsErrors();
    }
}

