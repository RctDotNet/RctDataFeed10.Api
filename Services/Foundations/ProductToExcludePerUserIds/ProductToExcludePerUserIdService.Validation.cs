// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds;
using RctDataFeed10.Api.Models.Foundations.ProductToExcludePerUserIds.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.ProductToExcludePerUserIds;

public partial class ProductToExcludePerUserIdService
{
    static async ValueTask ValidateProductToExcludePerUserIdOnAddAsync(ProductToExcludePerUserId ProductToExcludePerUserId)
    {
        ValidateProductToExcludePerUserIdIsNotNull(ProductToExcludePerUserId);

        Validate(
        (Rule: await IsInvalidAsync(ProductToExcludePerUserId.Id), Parameter: nameof(ProductToExcludePerUserId.Id)),
    (Rule: await IsInvalidAsync(ProductToExcludePerUserId.UserId), Parameter: nameof(ProductToExcludePerUserId.UserId)),
    (Rule: await IsInvalidAsync(ProductToExcludePerUserId.Code), Parameter: nameof(ProductToExcludePerUserId.Code)),
    (Rule: await IsInvalidLengthAsync(ProductToExcludePerUserId.Code, 64), Parameter: nameof(ProductToExcludePerUserId.Code))
        );
    }

    static async ValueTask ValidateProductToExcludePerUserIdOnModifyAsync(ProductToExcludePerUserId ProductToExcludePerUserId)
    {
        ValidateProductToExcludePerUserIdIsNotNull(ProductToExcludePerUserId);

        Validate(
        (Rule: await IsInvalidAsync(ProductToExcludePerUserId.Id), Parameter: nameof(ProductToExcludePerUserId.Id)),
    (Rule: await IsInvalidAsync(ProductToExcludePerUserId.UserId), Parameter: nameof(ProductToExcludePerUserId.UserId)),
    (Rule: await IsInvalidAsync(ProductToExcludePerUserId.Code), Parameter: nameof(ProductToExcludePerUserId.Code)),
    (Rule: await IsInvalidLengthAsync(ProductToExcludePerUserId.Code, 64), Parameter: nameof(ProductToExcludePerUserId.Code))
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
        Message = $"ProductToExcludePerUserIdName exceed max length of {maxLength} characters"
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

        return new ValueTask<bool>(uriResult?.Scheme == Uri.UriSchemeHttp || uriResult?.Scheme == Uri.UriSchemeHttps);
    }

    private static async ValueTask ValidateIdAsync(Guid id) =>
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(ProductToExcludePerUserId.Id)));

    private static void ValidateProductToExcludePerUserIdIsNotNull(ProductToExcludePerUserId ProductToExcludePerUserId)
    {
        if (ProductToExcludePerUserId is null)
        {
            throw new NullProductToExcludePerUserIdException(message: "ProductToExcludePerUserId is null");
        }
    }

    private static ValueTask ValidateStorageProductToExcludePerUserIdAsync(ProductToExcludePerUserId maybeProductToExcludePerUserId, Guid id)
    {
        if (maybeProductToExcludePerUserId is null)
        {
            throw new NotFoundProductToExcludePerUserIdException(
                message: $"ProductToExcludePerUserId not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageProductToExcludePerUserIdOnModifyAsync(
        ProductToExcludePerUserId inputProductToExcludePerUserId, ProductToExcludePerUserId storageProductToExcludePerUserId)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputProductToExcludePerUserId.Code.ToString(),
                second: storageProductToExcludePerUserId.Code.ToString(),
                secondName: nameof(ProductToExcludePerUserId.Code)),

            Parameter: nameof(ProductToExcludePerUserId.Code)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidProductToExcludePerUserIdException = new InvalidProductToExcludePerUserIdException(
            message: "ProductToExcludePerUserId is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidProductToExcludePerUserIdException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidProductToExcludePerUserIdException.ThrowIfContainsErrors();
    }
}

