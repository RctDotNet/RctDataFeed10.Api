// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.CompanyCategories;
using RctDataFeed10.Api.Models.Foundations.CompanyCategories.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.CompanyCategories;

public partial class CompanyCategoryService
{
    static async ValueTask ValidateCompanyCategoryOnAddAsync(CompanyCategory companyCategory)
    {
        ValidateCompanyCategoryIsNotNull(companyCategory);

        Validate(
        (Rule: await IsInvalidAsync(companyCategory.Id), Parameter: nameof(CompanyCategory.Id)),
    (Rule: await IsInvalidAsync(companyCategory.StudioId), Parameter: nameof(CompanyCategory.StudioId)),
    (Rule: await IsInvalidAsync(companyCategory.Description), Parameter: nameof(CompanyCategory.Description)),
    (Rule: await IsInvalidLengthAsync(companyCategory.StudioId, 4), Parameter: nameof(CompanyCategory.StudioId)),
    (Rule: await IsInvalidLengthAsync(companyCategory.Description, 50), Parameter: nameof(CompanyCategory.Description))
        );
    }

    static async ValueTask ValidateCompanyCategoryOnModifyAsync(CompanyCategory companyCategory)
    {
        ValidateCompanyCategoryIsNotNull(companyCategory);

        Validate(
        (Rule: await IsInvalidAsync(companyCategory.Id), Parameter: nameof(CompanyCategory.Id)),
    (Rule: await IsInvalidAsync(companyCategory.StudioId), Parameter: nameof(CompanyCategory.StudioId)),
    (Rule: await IsInvalidAsync(companyCategory.Description), Parameter: nameof(CompanyCategory.Description)),
    (Rule: await IsInvalidLengthAsync(companyCategory.StudioId, 4), Parameter: nameof(CompanyCategory.StudioId)),
    (Rule: await IsInvalidLengthAsync(companyCategory.Description, 50), Parameter: nameof(CompanyCategory.Description))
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
        Message = $"CompanyCategoryName exceed max length of {maxLength} characters"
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
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(CompanyCategory.Id)));

    private static void ValidateCompanyCategoryIsNotNull(CompanyCategory companyCategory)
    {
        if (companyCategory is null)
        {
            throw new NullCompanyCategoryException(message: "CompanyCategory is null");
        }
    }

    private static ValueTask ValidateStorageCompanyCategoryAsync(CompanyCategory? maybeCompanyCategory, Guid id)
    {
        if (maybeCompanyCategory is null)
        {
            throw new NotFoundCompanyCategoryException(
                message: $"CompanyCategory not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageCompanyCategoryOnModifyAsync(
        CompanyCategory inputCompanyCategory, CompanyCategory storageCompanyCategory)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputCompanyCategory.StudioId.ToString(),
                second: storageCompanyCategory.StudioId.ToString(),
                secondName: nameof(CompanyCategory.StudioId)),

            Parameter: nameof(CompanyCategory.StudioId)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidCompanyCategoryException = new InvalidCompanyCategoryException(
            message: "CompanyCategory is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidCompanyCategoryException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidCompanyCategoryException.ThrowIfContainsErrors();
    }
}

