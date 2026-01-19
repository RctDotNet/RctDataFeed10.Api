// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductToExcludes;
using RctDataFeed10.Api.Models.Foundations.ProductToExcludes.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.ProductToExcludes;

public partial class ProductToExcludeService
{
    static async ValueTask ValidateProductToExcludeOnAddAsync(ProductToExclude ProductToExclude)
    {
        ValidateProductToExcludeIsNotNull(ProductToExclude);

        Validate(
        (Rule: await IsInvalidAsync(ProductToExclude.Id), Parameter: nameof(ProductToExclude.Id)),
    (Rule: await IsInvalidAsync(ProductToExclude.Code), Parameter: nameof(ProductToExclude.Code)),
    (Rule: await IsInvalidLengthAsync(ProductToExclude.Code, 64), Parameter: nameof(ProductToExclude.Code))
        );
    }

    static async ValueTask ValidateProductToExcludeOnModifyAsync(ProductToExclude ProductToExclude)
    {
        ValidateProductToExcludeIsNotNull(ProductToExclude);

        Validate(
        (Rule: await IsInvalidAsync(ProductToExclude.Id), Parameter: nameof(ProductToExclude.Id)),
    (Rule: await IsInvalidAsync(ProductToExclude.Code), Parameter: nameof(ProductToExclude.Code)),
    (Rule: await IsInvalidLengthAsync(ProductToExclude.Code, 64), Parameter: nameof(ProductToExclude.Code))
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
        Message = $"ProductToExcludeName exceed max length of {maxLength} characters"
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

    private static async ValueTask ValidateIdAsync(Guid id) =>
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(ProductToExclude.Id)));

    private static void ValidateProductToExcludeIsNotNull(ProductToExclude ProductToExclude)
    {
        if (ProductToExclude is null)
        {
            throw new NullProductToExcludeException(message: "ProductToExclude is null");
        }
    }

    private static ValueTask ValidateStorageProductToExcludeAsync(ProductToExclude maybeProductToExclude, Guid id)
    {
        if (maybeProductToExclude is null)
        {
            throw new NotFoundProductToExcludeException(
                message: $"ProductToExclude not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageProductToExcludeOnModifyAsync(
        ProductToExclude inputProductToExclude, ProductToExclude storageProductToExclude)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputProductToExclude.Code.ToString(),
                second: storageProductToExclude.Code.ToString(),
                secondName: nameof(ProductToExclude.Code)),

            Parameter: nameof(ProductToExclude.Code)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidProductToExcludeException = new InvalidProductToExcludeException(
            message: "ProductToExclude is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidProductToExcludeException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidProductToExcludeException.ThrowIfContainsErrors();
    }
}

