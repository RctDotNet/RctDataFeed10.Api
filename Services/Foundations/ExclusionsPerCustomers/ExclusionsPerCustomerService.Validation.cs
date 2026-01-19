// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers;
using RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.ExclusionsPerCustomers;

public partial class ExclusionsPerCustomerService
{
    static async ValueTask ValidateExclusionsPerCustomerOnAddAsync(ExclusionsPerCustomer ExclusionsPerCustomer)
    {
        ValidateExclusionsPerCustomerIsNotNull(ExclusionsPerCustomer);

        Validate(
        (Rule: await IsInvalidAsync(ExclusionsPerCustomer.Id), Parameter: nameof(ExclusionsPerCustomer.Id)),
    (Rule: await IsInvalidAsync(ExclusionsPerCustomer.AccountNumber), Parameter: nameof(ExclusionsPerCustomer.AccountNumber)),
    (Rule: await IsInvalidAsync(ExclusionsPerCustomer.ProductLine), Parameter: nameof(ExclusionsPerCustomer.ProductLine)),
    (Rule: await IsInvalidLengthAsync(ExclusionsPerCustomer.AccountNumber, 8), Parameter: nameof(ExclusionsPerCustomer.AccountNumber)),
    (Rule: await IsInvalidLengthAsync(ExclusionsPerCustomer.ProductLine, 50), Parameter: nameof(ExclusionsPerCustomer.ProductLine))
        );
    }

    static async ValueTask ValidateExclusionsPerCustomerOnModifyAsync(ExclusionsPerCustomer ExclusionsPerCustomer)
    {
        ValidateExclusionsPerCustomerIsNotNull(ExclusionsPerCustomer);

        Validate(
        (Rule: await IsInvalidAsync(ExclusionsPerCustomer.Id), Parameter: nameof(ExclusionsPerCustomer.Id)),
    (Rule: await IsInvalidAsync(ExclusionsPerCustomer.AccountNumber), Parameter: nameof(ExclusionsPerCustomer.AccountNumber)),
    (Rule: await IsInvalidAsync(ExclusionsPerCustomer.ProductLine), Parameter: nameof(ExclusionsPerCustomer.ProductLine)),
    (Rule: await IsInvalidLengthAsync(ExclusionsPerCustomer.AccountNumber, 8), Parameter: nameof(ExclusionsPerCustomer.AccountNumber)),
    (Rule: await IsInvalidLengthAsync(ExclusionsPerCustomer.ProductLine, 50), Parameter: nameof(ExclusionsPerCustomer.ProductLine))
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
        Message = $"ExclusionsPerCustomerName exceed max length of {maxLength} characters"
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

        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uriResult))
        {
            return new ValueTask<bool>(false);
        }

        return new ValueTask<bool>(uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }

    private static async ValueTask ValidateIdAsync(int id) =>
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(ExclusionsPerCustomer.Id)));

    private static void ValidateExclusionsPerCustomerIsNotNull(ExclusionsPerCustomer ExclusionsPerCustomer)
    {
        if (ExclusionsPerCustomer is null)
        {
            throw new NullExclusionsPerCustomerException(message: "ExclusionsPerCustomer is null");
        }
    }

    private static ValueTask ValidateStorageExclusionsPerCustomerAsync(ExclusionsPerCustomer maybeExclusionsPerCustomer, int id)
    {
        if (maybeExclusionsPerCustomer is null)
        {
            throw new NotFoundExclusionsPerCustomerException(
                message: $"ExclusionsPerCustomer not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageExclusionsPerCustomerOnModifyAsync(
        ExclusionsPerCustomer inputExclusionsPerCustomer, ExclusionsPerCustomer storageExclusionsPerCustomer)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputExclusionsPerCustomer.AccountNumber.ToString(),
                second: storageExclusionsPerCustomer.AccountNumber.ToString(),
                secondName: nameof(ExclusionsPerCustomer.AccountNumber)),

            Parameter: nameof(ExclusionsPerCustomer.AccountNumber)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidExclusionsPerCustomerException = new InvalidExclusionsPerCustomerException(
            message: "ExclusionsPerCustomer is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidExclusionsPerCustomerException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidExclusionsPerCustomerException.ThrowIfContainsErrors();
    }
}

