// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.SubCategories;
using RctDataFeed10.Api.Models.Foundations.SubCategories.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.SubCategories;

public partial class SubCategoryService
{
    static async ValueTask ValidateSubCategoryOnAddAsync(SubCategory subCategory)
    {
        ValidateSubCategoryIsNotNull(subCategory);

        Validate(
        (Rule: await IsInvalidAsync(subCategory.Id), Parameter: nameof(SubCategory.Id)),
    (Rule: await IsInvalidAsync(subCategory.StudioId), Parameter: nameof(SubCategory.StudioId)),
    (Rule: await IsInvalidAsync(subCategory.ClassId), Parameter: nameof(SubCategory.ClassId)),
    (Rule: await IsInvalidAsync(subCategory.Code), Parameter: nameof(SubCategory.Code)),
    (Rule: await IsInvalidAsync(subCategory.Description), Parameter: nameof(SubCategory.Description)),
    (Rule: await IsInvalidLengthAsync(subCategory.StudioId, 4), Parameter: nameof(SubCategory.StudioId)),
    (Rule: await IsInvalidLengthAsync(subCategory.ClassId, 4), Parameter: nameof(SubCategory.ClassId)),
    (Rule: await IsInvalidLengthAsync(subCategory.Code, 50), Parameter: nameof(SubCategory.Code)),
    (Rule: await IsInvalidLengthAsync(subCategory.Description, 50), Parameter: nameof(SubCategory.Description))
        );
    }

    static async ValueTask ValidateSubCategoryOnModifyAsync(SubCategory subCategory)
    {
        ValidateSubCategoryIsNotNull(subCategory);

        Validate(
        (Rule: await IsInvalidAsync(subCategory.Id), Parameter: nameof(SubCategory.Id)),
    (Rule: await IsInvalidAsync(subCategory.StudioId), Parameter: nameof(SubCategory.StudioId)),
    (Rule: await IsInvalidAsync(subCategory.ClassId), Parameter: nameof(SubCategory.ClassId)),
    (Rule: await IsInvalidAsync(subCategory.Code), Parameter: nameof(SubCategory.Code)),
    (Rule: await IsInvalidAsync(subCategory.Description), Parameter: nameof(SubCategory.Description)),
    (Rule: await IsInvalidLengthAsync(subCategory.StudioId, 4), Parameter: nameof(SubCategory.StudioId)),
    (Rule: await IsInvalidLengthAsync(subCategory.ClassId, 4), Parameter: nameof(SubCategory.ClassId)),
    (Rule: await IsInvalidLengthAsync(subCategory.Code, 50), Parameter: nameof(SubCategory.Code)),
    (Rule: await IsInvalidLengthAsync(subCategory.Description, 50), Parameter: nameof(SubCategory.Description))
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
        Message = $"SubCategoryName exceed max length of {maxLength} characters"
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
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(SubCategory.Id)));

    private static void ValidateSubCategoryIsNotNull(SubCategory subCategory)
    {
        if (subCategory is null)
        {
            throw new NullSubCategoryException(message: "SubCategory is null");
        }
    }

    private static ValueTask ValidateStorageSubCategoryAsync(SubCategory maybeSubCategory, Guid id)
    {
        if (maybeSubCategory is null)
        {
            throw new NotFoundSubCategoryException(
                message: $"SubCategory not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageSubCategoryOnModifyAsync(
        SubCategory inputSubCategory, SubCategory storageSubCategory)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputSubCategory.StudioId.ToString(),
                second: storageSubCategory.StudioId.ToString(),
                secondName: nameof(SubCategory.StudioId)),

            Parameter: nameof(SubCategory.StudioId)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidSubCategoryException = new InvalidSubCategoryException(
            message: "SubCategory is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidSubCategoryException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidSubCategoryException.ThrowIfContainsErrors();
    }
}

