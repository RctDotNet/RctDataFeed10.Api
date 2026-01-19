// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Pillars;
using RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.Pillars;

public partial class PillarService
{
    static async ValueTask ValidatePillarOnAddAsync(Pillar pillar)
    {
        ValidatePillarIsNotNull(pillar);

        Validate(
        (Rule: await IsInvalidAsync(pillar.Id), Parameter: nameof(Pillar.Id)),
    (Rule: await IsInvalidAsync(pillar.Description), Parameter: nameof(Pillar.Description)),
    (Rule: await IsInvalidLengthAsync(pillar.Description, 50), Parameter: nameof(Pillar.Description))
        );
    }

    static async ValueTask ValidatePillarOnModifyAsync(Pillar pillar)
    {
        ValidatePillarIsNotNull(pillar);

        Validate(
        (Rule: await IsInvalidAsync(pillar.Id), Parameter: nameof(Pillar.Id)),
    (Rule: await IsInvalidAsync(pillar.Description), Parameter: nameof(Pillar.Description)),
    (Rule: await IsInvalidLengthAsync(pillar.Description, 50), Parameter: nameof(Pillar.Description))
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
        Message = $"PillarName exceed max length of {maxLength} characters"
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
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(Pillar.Id)));

    private static void ValidatePillarIsNotNull(Pillar pillar)
    {
        if (pillar is null)
        {
            throw new NullPillarException(message: "Pillar is null");
        }
    }

    private static ValueTask ValidateStoragePillarAsync(Pillar maybePillar, Guid id)
    {
        if (maybePillar is null)
        {
            throw new NotFoundPillarException(
                message: $"Pillar not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStoragePillarOnModifyAsync(
        Pillar inputPillar, Pillar storagePillar)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputPillar.Description.ToString(),
                second: storagePillar.Description.ToString(),
                secondName: nameof(Pillar.Description)),

            Parameter: nameof(Pillar.Description)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidPillarException = new InvalidPillarException(
            message: "Pillar is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidPillarException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidPillarException.ThrowIfContainsErrors();
    }
}

