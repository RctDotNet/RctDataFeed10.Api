// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.WarpSubClasses;
using RctDataFeed10.Api.Models.Foundations.WarpSubClasses.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.WarpSubClasses;

public partial class WarpSubClassService
{
    static async ValueTask ValidateWarpSubClassOnAddAsync(WarpSubClass warpSubClass)
    {
        ValidateWarpSubClassIsNotNull(warpSubClass);

        Validate(
        (Rule: await IsInvalidAsync(warpSubClass.Id), Parameter: nameof(WarpSubClass.Id)),
    (Rule: await IsInvalidAsync(warpSubClass.SubClassId), Parameter: nameof(WarpSubClass.SubClassId)),
    (Rule: await IsInvalidAsync(warpSubClass.SubClass), Parameter: nameof(WarpSubClass.SubClass)),
    (Rule: await IsInvalidAsync(warpSubClass.SubCategory), Parameter: nameof(WarpSubClass.SubCategory)),
    (Rule: await IsInvalidAsync(warpSubClass.Category), Parameter: nameof(WarpSubClass.Category)),
    (Rule: await IsInvalidLengthAsync(warpSubClass.SubClassId, 50), Parameter: nameof(WarpSubClass.SubClassId)),
    (Rule: await IsInvalidLengthAsync(warpSubClass.SubClass, 100), Parameter: nameof(WarpSubClass.SubClass)),
    (Rule: await IsInvalidLengthAsync(warpSubClass.SubCategory, 50), Parameter: nameof(WarpSubClass.SubCategory)),
    (Rule: await IsInvalidLengthAsync(warpSubClass.Category, 50), Parameter: nameof(WarpSubClass.Category))
        );
    }

    static async ValueTask ValidateWarpSubClassOnModifyAsync(WarpSubClass warpSubClass)
    {
        ValidateWarpSubClassIsNotNull(warpSubClass);

        Validate(
        (Rule: await IsInvalidAsync(warpSubClass.Id), Parameter: nameof(WarpSubClass.Id)),
    (Rule: await IsInvalidAsync(warpSubClass.SubClassId), Parameter: nameof(WarpSubClass.SubClassId)),
    (Rule: await IsInvalidAsync(warpSubClass.SubClass), Parameter: nameof(WarpSubClass.SubClass)),
    (Rule: await IsInvalidAsync(warpSubClass.SubCategory), Parameter: nameof(WarpSubClass.SubCategory)),
    (Rule: await IsInvalidAsync(warpSubClass.Category), Parameter: nameof(WarpSubClass.Category)),
    (Rule: await IsInvalidLengthAsync(warpSubClass.SubClassId, 50), Parameter: nameof(WarpSubClass.SubClassId)),
    (Rule: await IsInvalidLengthAsync(warpSubClass.SubClass, 100), Parameter: nameof(WarpSubClass.SubClass)),
    (Rule: await IsInvalidLengthAsync(warpSubClass.SubCategory, 50), Parameter: nameof(WarpSubClass.SubCategory)),
    (Rule: await IsInvalidLengthAsync(warpSubClass.Category, 50), Parameter: nameof(WarpSubClass.Category))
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
        Message = $"WarpSubClassName exceed max length of {maxLength} characters"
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
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(WarpSubClass.Id)));

    private static void ValidateWarpSubClassIsNotNull(WarpSubClass warpSubClass)
    {
        if (warpSubClass is null)
        {
            throw new NullWarpSubClassException(message: "WarpSubClass is null");
        }
    }

    private static ValueTask ValidateStorageWarpSubClassAsync(WarpSubClass maybeWarpSubClass, Guid id)
    {
        if (maybeWarpSubClass is null)
        {
            throw new NotFoundWarpSubClassException(
                message: $"WarpSubClass not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageWarpSubClassOnModifyAsync(
        WarpSubClass inputWarpSubClass, WarpSubClass storageWarpSubClass)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputWarpSubClass.SubClassId.ToString(),
                second: storageWarpSubClass.SubClassId.ToString(),
                secondName: nameof(WarpSubClass.SubClassId)),

            Parameter: nameof(WarpSubClass.SubClassId)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidWarpSubClassException = new InvalidWarpSubClassException(
            message: "WarpSubClass is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidWarpSubClassException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidWarpSubClassException.ThrowIfContainsErrors();
    }
}

