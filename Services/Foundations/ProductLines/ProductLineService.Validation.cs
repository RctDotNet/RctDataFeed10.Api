// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductLines;
using RctDataFeed10.Api.Models.Foundations.ProductLines.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.ProductLines;

public partial class ProductLineService
{
    static async ValueTask ValidateProductLineOnAddAsync(ProductLine productLine)
    {
        ValidateProductLineIsNotNull(productLine);

        Validate(
        (Rule: await IsInvalidAsync(productLine.Id), Parameter: nameof(ProductLine.Id)),
    (Rule: await IsInvalidAsync(productLine.StudioId), Parameter: nameof(ProductLine.StudioId)),
    (Rule: await IsInvalidAsync(productLine.Description), Parameter: nameof(ProductLine.Description)),
    (Rule: await IsInvalidLengthAsync(productLine.Description, 50), Parameter: nameof(ProductLine.Description))
        );
    }

    static async ValueTask ValidateProductLineOnModifyAsync(ProductLine productLine)
    {
        ValidateProductLineIsNotNull(productLine);

        Validate(
        (Rule: await IsInvalidAsync(productLine.Id), Parameter: nameof(ProductLine.Id)),
    (Rule: await IsInvalidAsync(productLine.StudioId), Parameter: nameof(ProductLine.StudioId)),
    (Rule: await IsInvalidAsync(productLine.Description), Parameter: nameof(ProductLine.Description)),
    (Rule: await IsInvalidLengthAsync(productLine.Description, 50), Parameter: nameof(ProductLine.Description))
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
        Message = $"ProductLineName exceed max length of {maxLength} characters"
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

    private static async ValueTask ValidateIdAsync(Guid id) =>
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(ProductLine.Id)));

    private static void ValidateProductLineIsNotNull(ProductLine productLine)
    {
        if (productLine is null)
        {
            throw new NullProductLineException(message: "ProductLine is null");
        }
    }

    private static ValueTask ValidateStorageProductLineAsync(ProductLine maybeProductLine, Guid id)
    {
        if (maybeProductLine is null)
        {
            throw new NotFoundProductLineException(
                message: $"ProductLine not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageProductLineOnModifyAsync(
        ProductLine inputProductLine, ProductLine storageProductLine)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputProductLine.Description.ToString(),
                second: storageProductLine.Description.ToString(),
                secondName: nameof(ProductLine.Description)),

            Parameter: nameof(ProductLine.Description)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidProductLineException = new InvalidProductLineException(
            message: "ProductLine is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidProductLineException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidProductLineException.ThrowIfContainsErrors();
    }
}

