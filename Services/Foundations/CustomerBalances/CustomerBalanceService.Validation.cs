// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.CustomerBalances;
using RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.CustomerBalances;

public partial class CustomerBalanceService
{
    static async ValueTask ValidateCustomerBalanceOnAddAsync(CustomerBalance customerBalance)
    {
        ValidateCustomerBalanceIsNotNull(customerBalance);

        Validate(
        (Rule: await IsInvalidAsync(customerBalance.Id), Parameter: nameof(CustomerBalance.Id)),
        (Rule: await IsInvalidAsync(customerBalance.AccountNumber), Parameter: nameof(CustomerBalance.AccountNumber)),
        (Rule: await IsInvalidAsync(customerBalance.ReportDate), Parameter: nameof(CustomerBalance.ReportDate)),
        (Rule: await IsInvalidAsync(customerBalance.VirtualBalance), Parameter: nameof(CustomerBalance.VirtualBalance)),
        (Rule: await IsInvalidAsync(customerBalance.TrueBalance), Parameter: nameof(CustomerBalance.TrueBalance)),
        (Rule: await IsInvalidAsync(customerBalance.Current), Parameter: nameof(CustomerBalance.Current)),
        (Rule: await IsInvalidAsync(customerBalance.Days030), Parameter: nameof(CustomerBalance.Days030)),
        (Rule: await IsInvalidAsync(customerBalance.Days060), Parameter: nameof(CustomerBalance.Days060)),
        (Rule: await IsInvalidAsync(customerBalance.Days090), Parameter: nameof(CustomerBalance.Days090)),
        (Rule: await IsInvalidAsync(customerBalance.Days090Plus), Parameter: nameof(CustomerBalance.Days090Plus)),
        (Rule: await IsInvalidAsync(customerBalance.OverPay), Parameter: nameof(CustomerBalance.OverPay)),
        (Rule: await IsInvalidAsync(customerBalance.TotalDue), Parameter: nameof(CustomerBalance.TotalDue)),
        (Rule: await IsInvalidLengthAsync(customerBalance.AccountNumber, 8), Parameter: nameof(CustomerBalance.AccountNumber))
        );
    }

    static async ValueTask ValidateCustomerBalanceOnModifyAsync(CustomerBalance customerBalance)
    {
        ValidateCustomerBalanceIsNotNull(customerBalance);

        Validate(
        (Rule: await IsInvalidAsync(customerBalance.Id), Parameter: nameof(CustomerBalance.Id)),
    (Rule: await IsInvalidAsync(customerBalance.AccountNumber), Parameter: nameof(CustomerBalance.AccountNumber)),
    (Rule: await IsInvalidAsync(customerBalance.ReportDate), Parameter: nameof(CustomerBalance.ReportDate)),
    (Rule: await IsInvalidAsync(customerBalance.VirtualBalance), Parameter: nameof(CustomerBalance.VirtualBalance)),
    (Rule: await IsInvalidAsync(customerBalance.TrueBalance), Parameter: nameof(CustomerBalance.TrueBalance)),
    (Rule: await IsInvalidAsync(customerBalance.Current), Parameter: nameof(CustomerBalance.Current)),
    (Rule: await IsInvalidAsync(customerBalance.Days030), Parameter: nameof(CustomerBalance.Days030)),
    (Rule: await IsInvalidAsync(customerBalance.Days060), Parameter: nameof(CustomerBalance.Days060)),
    (Rule: await IsInvalidAsync(customerBalance.Days090), Parameter: nameof(CustomerBalance.Days090)),
    (Rule: await IsInvalidAsync(customerBalance.Days090Plus), Parameter: nameof(CustomerBalance.Days090Plus)),
    (Rule: await IsInvalidAsync(customerBalance.OverPay), Parameter: nameof(CustomerBalance.OverPay)),
    (Rule: await IsInvalidAsync(customerBalance.TotalDue), Parameter: nameof(CustomerBalance.TotalDue)),
    (Rule: await IsInvalidLengthAsync(customerBalance.AccountNumber, 8), Parameter: nameof(CustomerBalance.AccountNumber))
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
        Message = $"CustomerBalance Name exceed max length of {maxLength} characters"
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
        else
        {
            return new ValueTask<bool>(uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }

    private static async ValueTask ValidateIdAsync(Guid id) =>
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(CustomerBalance.Id)));

    private static void ValidateCustomerBalanceIsNotNull(CustomerBalance customerBalance)
    {
        if (customerBalance is null)
        {
            throw new NullCustomerBalanceException(message: "Customer Balance is null");
        }
    }

    private static ValueTask ValidateStorageCustomerBalanceAsync(CustomerBalance maybeCustomerBalance, Guid id)
    {
        if (maybeCustomerBalance is null)
        {
            throw new NotFoundCustomerBalanceException(
                message: $"Customer Balance not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageCustomerBalanceOnModifyAsync(
        CustomerBalance inputCustomerBalance, CustomerBalance storageCustomerBalance)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputCustomerBalance.AccountNumber.ToString(),
                second: storageCustomerBalance.AccountNumber.ToString(),
                secondName: nameof(CustomerBalance.AccountNumber)),

            Parameter: nameof(CustomerBalance.AccountNumber)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidCompanyBalanceException = new InvalidCustomerBalanceException(
            message: "Company Balance is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidCompanyBalanceException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidCompanyBalanceException.ThrowIfContainsErrors();
    }
}

