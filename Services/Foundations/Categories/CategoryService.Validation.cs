// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Categories;
using RctDataFeed10.Api.Models.Foundations.Categories.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.Categories;

public partial class CategoryService
{
    static async ValueTask ValidateCategoryOnAddAsync(Category category)
    {
        ValidateCategoryIsNotNull(category);

        Validate(
        (Rule: await IsInvalidAsync(category.Id), Parameter: nameof(Category.Id)),
        (Rule: await IsInvalidLengthAsync(category.StudioId, 4), Parameter: nameof(Category.StudioId)),
        (Rule: await IsInvalidLengthAsync(category.Description, 50), Parameter: nameof(Category.Description))
        );
    }

    static async ValueTask ValidateCategoryOnModifyAsync(Category category)
    {
        ValidateCategoryIsNotNull(category);

        Validate(
        (Rule: await IsInvalidAsync(category.Id), Parameter: nameof(Category.Id)),
    (Rule: await IsInvalidLengthAsync(category.StudioId, 4), Parameter: nameof(Category.StudioId)),
    (Rule: await IsInvalidLengthAsync(category.Description, 50), Parameter: nameof(Category.Description))
        );
    }

    private static ValueTask<dynamic> IsInvalidAsync(Guid id) => new(new
    {
        Condition = id == Guid.Empty,
        Message = "Guid is invalid"
    });

    private static ValueTask<dynamic?> IsInvalidAsync(int id) => new(new
    {
        Condition = id == 0,
        Message = "Integer is invalid"
    });

    private static ValueTask<dynamic?> IsInvalidAsync(decimal value) => new(new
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

    private static ValueTask<dynamic?> IsInvalidAsync(DateTimeOffset date) => new(new
    {
        Condition = date == default,
        Message = "Date is invalid"
    });

    private static ValueTask<dynamic?> IsInvalidAsync(DateOnly date) => new(new
    {
        Condition = date == default,
        Message = "Date Only is invalid"
    });

    private static async ValueTask<dynamic> IsInvalidLengthAsync(string text, int maxLength) => new
    {
        Condition = await IsExceedingLengthAsync(text, maxLength),
        Message = $"CategoryName exceed max length of {maxLength} characters"
    };

    private static ValueTask<bool> IsExceedingLengthAsync(string text, int maxLength) =>
        new ValueTask<bool>((text ?? string.Empty).Length > maxLength);

    private static async ValueTask<dynamic?> IsInvalidUrlAsync(string url) => new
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
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(Category.Id)));

    private static void ValidateCategoryIsNotNull(Category category)
    {
        if (category is null)
        {
            throw new NullCategoryException(message: "Category is null");
        }
    }

    private static ValueTask ValidateStorageCategoryAsync(Category maybeCategory, Guid id)
    {
        if (maybeCategory is null)
        {
            throw new NotFoundCategoryException(
                message: $"Category not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageCategoryOnModifyAsync(
        Category inputCategory, Category storageCategory)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputCategory.StudioId.ToString(),
                second: storageCategory.StudioId.ToString(),
                secondName: nameof(Category.StudioId)),

            Parameter: nameof(Category.StudioId)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidCategoryException = new InvalidCategoryException(
            message: "Category is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidCategoryException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidCategoryException.ThrowIfContainsErrors();
    }
}

