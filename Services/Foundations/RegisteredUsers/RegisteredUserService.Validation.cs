// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.RegisteredUsers;
using RctDataFeed10.Api.Models.Foundations.RegisteredUsers.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.RegisteredUsers;

public partial class RegisteredUserService
{
    static async ValueTask ValidateRegisteredUserOnAddAsync(RegisteredUser registeredUser)
    {
        ValidateRegisteredUserIsNotNull(registeredUser);

        Validate(
        (Rule: await IsInvalidAsync(registeredUser.ID), Parameter: nameof(RegisteredUser.ID)),
    (Rule: await IsInvalidAsync(registeredUser.AccountNumber), Parameter: nameof(RegisteredUser.AccountNumber)),
    (Rule: await IsInvalidAsync(registeredUser.Branch), Parameter: nameof(RegisteredUser.Branch)),
    (Rule: await IsInvalidAsync(registeredUser.Level), Parameter: nameof(RegisteredUser.Level)),
    (Rule: await IsInvalidAsync(registeredUser.Contact), Parameter: nameof(RegisteredUser.Contact)),
    (Rule: await IsInvalidAsync(registeredUser.Email), Parameter: nameof(RegisteredUser.Email)),
    (Rule: await IsInvalidAsync(registeredUser.Mobile), Parameter: nameof(RegisteredUser.Mobile)),
    (Rule: await IsInvalidAsync(registeredUser.Status), Parameter: nameof(RegisteredUser.Status)),
    (Rule: await IsInvalidLengthAsync(registeredUser.AccountNumber, 8), Parameter: nameof(RegisteredUser.AccountNumber)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Branch, 3), Parameter: nameof(RegisteredUser.Branch)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Level, 1), Parameter: nameof(RegisteredUser.Level)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Contact, 50), Parameter: nameof(RegisteredUser.Contact)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Email, 50), Parameter: nameof(RegisteredUser.Email)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Mobile, 50), Parameter: nameof(RegisteredUser.Mobile)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Status, 50), Parameter: nameof(RegisteredUser.Status)),
    (Rule: await IsInvalidLengthAsync(registeredUser.CreatedBy, 50), Parameter: nameof(RegisteredUser.CreatedBy)),
    (Rule: await IsInvalidLengthAsync(registeredUser.ModifiedBy, 50), Parameter: nameof(RegisteredUser.ModifiedBy))
        );
    }

    static async ValueTask ValidateRegisteredUserOnModifyAsync(RegisteredUser registeredUser)
    {
        ValidateRegisteredUserIsNotNull(registeredUser);

        Validate(
        (Rule: await IsInvalidAsync(registeredUser.ID), Parameter: nameof(RegisteredUser.ID)),
    (Rule: await IsInvalidAsync(registeredUser.AccountNumber), Parameter: nameof(RegisteredUser.AccountNumber)),
    (Rule: await IsInvalidAsync(registeredUser.Branch), Parameter: nameof(RegisteredUser.Branch)),
    (Rule: await IsInvalidAsync(registeredUser.Level), Parameter: nameof(RegisteredUser.Level)),
    (Rule: await IsInvalidAsync(registeredUser.Contact), Parameter: nameof(RegisteredUser.Contact)),
    (Rule: await IsInvalidAsync(registeredUser.Email), Parameter: nameof(RegisteredUser.Email)),
    (Rule: await IsInvalidAsync(registeredUser.Mobile), Parameter: nameof(RegisteredUser.Mobile)),
    (Rule: await IsInvalidAsync(registeredUser.Status), Parameter: nameof(RegisteredUser.Status)),
    (Rule: await IsInvalidLengthAsync(registeredUser.AccountNumber, 8), Parameter: nameof(RegisteredUser.AccountNumber)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Branch, 3), Parameter: nameof(RegisteredUser.Branch)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Level, 1), Parameter: nameof(RegisteredUser.Level)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Contact, 50), Parameter: nameof(RegisteredUser.Contact)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Email, 50), Parameter: nameof(RegisteredUser.Email)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Mobile, 50), Parameter: nameof(RegisteredUser.Mobile)),
    (Rule: await IsInvalidLengthAsync(registeredUser.Status, 50), Parameter: nameof(RegisteredUser.Status)),
    (Rule: await IsInvalidLengthAsync(registeredUser.CreatedBy, 50), Parameter: nameof(RegisteredUser.CreatedBy)),
    (Rule: await IsInvalidLengthAsync(registeredUser.ModifiedBy, 50), Parameter: nameof(RegisteredUser.ModifiedBy))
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
       new ValueTask<dynamic>(new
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
        Message = $"RegisteredUserName exceed max length of {maxLength} characters"
    };

    private static ValueTask<bool> IsExceedingLengthAsync(string text, int maxLength) =>
        new ValueTask<bool>((text ?? string.Empty).Length > maxLength);

    private static async ValueTask<dynamic> IsInvalidUrlAsync(string url) => new
    {
        Condition = await IsValidUrlAsync(url) is false,
        Message = "Url is invalid"
    };

    private static ValueTask<dynamic> IsNotSameAsync(
        string first,
        string second,
        string secondName) => new ValueTask<dynamic>(new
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

    private static async ValueTask ValidateIDAsync(Guid iD) =>
        Validate((Rule: await IsInvalidAsync(iD), Parameter: nameof(RegisteredUser.ID)));

    private static void ValidateRegisteredUserIsNotNull(RegisteredUser registeredUser)
    {
        if (registeredUser is null)
        {
            throw new NullRegisteredUserException(message: "RegisteredUser is null");
        }
    }

    private static ValueTask ValidateStorageRegisteredUserAsync(RegisteredUser maybeRegisteredUser, Guid iD)
    {
        if (maybeRegisteredUser is null)
        {
            throw new NotFoundRegisteredUserException(
                message: $"RegisteredUser not found with ID: {iD}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageRegisteredUserOnModifyAsync(
        RegisteredUser inputRegisteredUser, RegisteredUser storageRegisteredUser)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputRegisteredUser.CreatedBy.ToString(),
                second: storageRegisteredUser.CreatedBy.ToString(),
                secondName: nameof(RegisteredUser.CreatedBy)),

            Parameter: nameof(RegisteredUser.CreatedBy)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidRegisteredUserException = new InvalidRegisteredUserException(
            message: "RegisteredUser is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidRegisteredUserException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidRegisteredUserException.ThrowIfContainsErrors();
    }
}

