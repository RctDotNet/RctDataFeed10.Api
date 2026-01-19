// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes;
using RctDataFeed10.Api.Models.Foundations.ProductLinesToExcludes.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.ProductLinesToExcludes;

public partial class ProductLinesToExcludeService
{
    static async ValueTask ValidateProductLinesToExcludeOnAddAsync(ProductLinesToExclude ProductLinesToExclude)
    {
        ValidateProductLinesToExcludeIsNotNull(ProductLinesToExclude);

        Validate(
        (Rule: await IsInvalidAsync(ProductLinesToExclude.Id), Parameter: nameof(ProductLinesToExclude.Id)),
    (Rule: await IsInvalidAsync(ProductLinesToExclude.Description), Parameter: nameof(ProductLinesToExclude.Description)),
    (Rule: await IsInvalidLengthAsync(ProductLinesToExclude.Description, 50), Parameter: nameof(ProductLinesToExclude.Description))
        );
    }

    static async ValueTask ValidateProductLinesToExcludeOnModifyAsync(ProductLinesToExclude ProductLinesToExclude)
    {
        ValidateProductLinesToExcludeIsNotNull(ProductLinesToExclude);

        Validate(
        (Rule: await IsInvalidAsync(ProductLinesToExclude.Id), Parameter: nameof(ProductLinesToExclude.Id)),
    (Rule: await IsInvalidAsync(ProductLinesToExclude.Description), Parameter: nameof(ProductLinesToExclude.Description)),
    (Rule: await IsInvalidLengthAsync(ProductLinesToExclude.Description, 50), Parameter: nameof(ProductLinesToExclude.Description))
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
        Message = $"ProductLinesToExcludeName exceed max length of {maxLength} characters"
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
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(ProductLinesToExclude.Id)));

    private static void ValidateProductLinesToExcludeIsNotNull(ProductLinesToExclude ProductLinesToExclude)
    {
        if (ProductLinesToExclude is null)
        {
            throw new NullProductLinesToExcludeException(message: "ProductLinesToExclude is null");
        }
    }

    private static ValueTask ValidateStorageProductLinesToExcludeAsync(ProductLinesToExclude maybeProductLinesToExclude, Guid id)
    {
        if (maybeProductLinesToExclude is null)
        {
            throw new NotFoundProductLinesToExcludeException(
                message: $"ProductLinesToExclude not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageProductLinesToExcludeOnModifyAsync(
        ProductLinesToExclude inputProductLinesToExclude, ProductLinesToExclude storageProductLinesToExclude)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputProductLinesToExclude.Description.ToString(),
                second: storageProductLinesToExclude.Description.ToString(),
                secondName: nameof(ProductLinesToExclude.Description)),

            Parameter: nameof(ProductLinesToExclude.Description)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidProductLinesToExcludeException = new InvalidProductLinesToExcludeException(
            message: "ProductLinesToExclude is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidProductLinesToExcludeException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidProductLinesToExcludeException.ThrowIfContainsErrors();
    }
}

