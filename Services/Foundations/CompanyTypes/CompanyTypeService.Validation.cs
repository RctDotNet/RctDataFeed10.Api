// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.CompanyTypes;
using RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.CompanyTypes;

public partial class CompanyTypeService
{
    static async ValueTask ValidateCompanyTypeOnAddAsync(CompanyType companyType)
    {
        ValidateCompanyTypeIsNotNull(companyType);

        Validate(
        (Rule: await IsInvalidAsync(companyType.Id), Parameter: nameof(CompanyType.Id)),
    (Rule: await IsInvalidAsync(companyType.StudioId), Parameter: nameof(CompanyType.StudioId)),
    (Rule: await IsInvalidAsync(companyType.Description), Parameter: nameof(CompanyType.Description)),
    (Rule: await IsInvalidLengthAsync(companyType.StudioId, 50), Parameter: nameof(CompanyType.StudioId)),
    (Rule: await IsInvalidLengthAsync(companyType.Description, 50), Parameter: nameof(CompanyType.Description))
        );
    }

    static async ValueTask ValidateCompanyTypeOnModifyAsync(CompanyType companyType)
    {
        ValidateCompanyTypeIsNotNull(companyType);

        Validate(
        (Rule: await IsInvalidAsync(companyType.Id), Parameter: nameof(CompanyType.Id)),
    (Rule: await IsInvalidAsync(companyType.StudioId), Parameter: nameof(CompanyType.StudioId)),
    (Rule: await IsInvalidAsync(companyType.Description), Parameter: nameof(CompanyType.Description)),
    (Rule: await IsInvalidLengthAsync(companyType.StudioId, 50), Parameter: nameof(CompanyType.StudioId)),
    (Rule: await IsInvalidLengthAsync(companyType.Description, 50), Parameter: nameof(CompanyType.Description))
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
        Message = $"CompanyTypeName exceed max length of {maxLength} characters"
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

        Uri? uriResult;
        bool result = Uri.TryCreate(url, UriKind.Absolute, out uriResult) &&
                      (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);

        return new ValueTask<bool>(result);
    }

    private static async ValueTask ValidateIdAsync(Guid id) =>
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(CompanyType.Id)));

    private static void ValidateCompanyTypeIsNotNull(CompanyType companyType)
    {
        if (companyType is null)
        {
            throw new NullCompanyTypeException(message: "CompanyType is null");
        }
    }

    private static ValueTask ValidateStorageCompanyTypeAsync(CompanyType maybeCompanyType, Guid id)
    {
        if (maybeCompanyType is null)
        {
            throw new NotFoundCompanyTypeException(
                message: $"CompanyType not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageCompanyTypeOnModifyAsync(
        CompanyType inputCompanyType, CompanyType storageCompanyType)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputCompanyType.StudioId.ToString(),
                second: storageCompanyType.StudioId.ToString(),
                secondName: nameof(CompanyType.StudioId)),

            Parameter: nameof(CompanyType.StudioId)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidCompanyTypeException = new InvalidCompanyTypeException(
            message: "CompanyType is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidCompanyTypeException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidCompanyTypeException.ThrowIfContainsErrors();
    }
}

