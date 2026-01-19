// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.WarpSubCategories;
using RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.WarpSubCategories;

public partial class WarpSubCategoryService
{
    static async ValueTask ValidateWarpSubCategoryOnAddAsync(WarpSubCategory warpSubCategory)
    {
        ValidateWarpSubCategoryIsNotNull(warpSubCategory);

        Validate(
        (Rule: await IsInvalidAsync(warpSubCategory.Id), Parameter: nameof(WarpSubCategory.Id)),
    (Rule: await IsInvalidAsync(warpSubCategory.WarpCategoryId), Parameter: nameof(WarpSubCategory.WarpCategoryId)),
    (Rule: await IsInvalidAsync(warpSubCategory.Description), Parameter: nameof(WarpSubCategory.Description)),
    (Rule: await IsInvalidLengthAsync(warpSubCategory.Description, 50), Parameter: nameof(WarpSubCategory.Description))
        );
    }

    static async ValueTask ValidateWarpSubCategoryOnModifyAsync(WarpSubCategory warpSubCategory)
    {
        ValidateWarpSubCategoryIsNotNull(warpSubCategory);

        Validate(
        (Rule: await IsInvalidAsync(warpSubCategory.Id), Parameter: nameof(WarpSubCategory.Id)),
    (Rule: await IsInvalidAsync(warpSubCategory.WarpCategoryId), Parameter: nameof(WarpSubCategory.WarpCategoryId)),
    (Rule: await IsInvalidAsync(warpSubCategory.Description), Parameter: nameof(WarpSubCategory.Description)),
    (Rule: await IsInvalidLengthAsync(warpSubCategory.Description, 50), Parameter: nameof(WarpSubCategory.Description))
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
        Message = $"WarpSubCategoryName exceed max length of {maxLength} characters"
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
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(WarpSubCategory.Id)));

    private static void ValidateWarpSubCategoryIsNotNull(WarpSubCategory warpSubCategory)
    {
        if (warpSubCategory is null)
        {
            throw new NullWarpSubCategoryException(message: "WarpSubCategory is null");
        }
    }

    private static ValueTask ValidateStorageWarpSubCategoryAsync(WarpSubCategory maybeWarpSubCategory, Guid id)
    {
        if (maybeWarpSubCategory is null)
        {
            throw new NotFoundWarpSubCategoryException(
                message: $"WarpSubCategory not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageWarpSubCategoryOnModifyAsync(
        WarpSubCategory inputWarpSubCategory, WarpSubCategory storageWarpSubCategory)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputWarpSubCategory.Description.ToString(),
                second: storageWarpSubCategory.Description.ToString(),
                secondName: nameof(WarpSubCategory.Description)),

            Parameter: nameof(WarpSubCategory.Description)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidWarpSubCategoryException = new InvalidWarpSubCategoryException(
            message: "WarpSubCategory is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidWarpSubCategoryException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidWarpSubCategoryException.ThrowIfContainsErrors();
    }
}

