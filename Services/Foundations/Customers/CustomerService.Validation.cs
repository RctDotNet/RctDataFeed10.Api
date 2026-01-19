// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Customers;
using RctDataFeed10.Api.Models.Foundations.Customers.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.Customers;

public partial class CustomerService
{
    static async ValueTask ValidateCustomerOnAddAsync(Customer customer)
    {
        ValidateCustomerIsNotNull(customer);

        Validate(
        (Rule: await IsInvalidAsync(customer.Id), Parameter: nameof(Customer.Id)),
    (Rule: await IsInvalidAsync(customer.AccountNumber), Parameter: nameof(Customer.AccountNumber)),
    (Rule: await IsInvalidAsync(customer.BranchCode), Parameter: nameof(Customer.BranchCode)),
    (Rule: await IsInvalidAsync(customer.RegisteredName), Parameter: nameof(Customer.RegisteredName)),
    (Rule: await IsInvalidAsync(customer.TradingAs), Parameter: nameof(Customer.TradingAs)),
    (Rule: await IsInvalidAsync(customer.CustomerCategoryId), Parameter: nameof(Customer.CustomerCategoryId)),
    (Rule: await IsInvalidAsync(customer.RegistrationNumber), Parameter: nameof(Customer.RegistrationNumber)),
    (Rule: await IsInvalidAsync(customer.PaymentTerms), Parameter: nameof(Customer.PaymentTerms)),
    (Rule: await IsInvalidAsync(customer.AccountManagerId), Parameter: nameof(Customer.AccountManagerId)),
    (Rule: await IsInvalidAsync(customer.CreditControllerId), Parameter: nameof(Customer.CreditControllerId)),
    (Rule: await IsInvalidAsync(customer.CGILimit), Parameter: nameof(Customer.CGILimit)),
    (Rule: await IsInvalidAsync(customer.MustekLimit), Parameter: nameof(Customer.MustekLimit)),
    (Rule: await IsInvalidAsync(customer.TypeId), Parameter: nameof(Customer.TypeId)),
    (Rule: await IsInvalidAsync(customer.StatusId), Parameter: nameof(Customer.StatusId)),
    (Rule: await IsInvalidAsync(customer.Identifier), Parameter: nameof(Customer.Identifier)),
    (Rule: await IsInvalidAsync(customer.CreatedBy), Parameter: nameof(Customer.CreatedBy)),
    (Rule: await IsInvalidAsync(customer.ModifiedBy), Parameter: nameof(Customer.ModifiedBy)),
    (Rule: await IsInvalidAsync(customer.DateCreated), Parameter: nameof(Customer.DateCreated)),
    (Rule: await IsInvalidAsync(customer.DateModified), Parameter: nameof(Customer.DateModified)),
    (Rule: await IsInvalidLengthAsync(customer.AccountNumber, 8), Parameter: nameof(Customer.AccountNumber)),
    (Rule: await IsInvalidLengthAsync(customer.BranchCode, 3), Parameter: nameof(Customer.BranchCode)),
    (Rule: await IsInvalidLengthAsync(customer.RegisteredName, 50), Parameter: nameof(Customer.RegisteredName)),
    (Rule: await IsInvalidLengthAsync(customer.TradingAs, 50), Parameter: nameof(Customer.TradingAs)),
    (Rule: await IsInvalidLengthAsync(customer.PriceLevel, 1), Parameter: nameof(Customer.PriceLevel)),
    (Rule: await IsInvalidLengthAsync(customer.RegistrationNumber, 20), Parameter: nameof(Customer.RegistrationNumber)),
    (Rule: await IsInvalidLengthAsync(customer.VatNumber, 20), Parameter: nameof(Customer.VatNumber)),
    (Rule: await IsInvalidLengthAsync(customer.TvLicenceNumber, 20), Parameter: nameof(Customer.TvLicenceNumber)),
    (Rule: await IsInvalidLengthAsync(customer.StatusReason, 256), Parameter: nameof(Customer.StatusReason)),
    (Rule: await IsInvalidLengthAsync(customer.IntelIPINumber, 50), Parameter: nameof(Customer.IntelIPINumber))
        );
    }

    static async ValueTask ValidateCustomerOnModifyAsync(Customer customer)
    {
        ValidateCustomerIsNotNull(customer);

        Validate(
        (Rule: await IsInvalidAsync(customer.Id), Parameter: nameof(Customer.Id)),
    (Rule: await IsInvalidAsync(customer.AccountNumber), Parameter: nameof(Customer.AccountNumber)),
    (Rule: await IsInvalidAsync(customer.BranchCode), Parameter: nameof(Customer.BranchCode)),
    (Rule: await IsInvalidAsync(customer.RegisteredName), Parameter: nameof(Customer.RegisteredName)),
    (Rule: await IsInvalidAsync(customer.TradingAs), Parameter: nameof(Customer.TradingAs)),
    (Rule: await IsInvalidAsync(customer.CustomerCategoryId), Parameter: nameof(Customer.CustomerCategoryId)),
    (Rule: await IsInvalidAsync(customer.RegistrationNumber), Parameter: nameof(Customer.RegistrationNumber)),
    (Rule: await IsInvalidAsync(customer.PaymentTerms), Parameter: nameof(Customer.PaymentTerms)),
    (Rule: await IsInvalidAsync(customer.AccountManagerId), Parameter: nameof(Customer.AccountManagerId)),
    (Rule: await IsInvalidAsync(customer.CreditControllerId), Parameter: nameof(Customer.CreditControllerId)),
    (Rule: await IsInvalidAsync(customer.CGILimit), Parameter: nameof(Customer.CGILimit)),
    (Rule: await IsInvalidAsync(customer.MustekLimit), Parameter: nameof(Customer.MustekLimit)),
    (Rule: await IsInvalidAsync(customer.TypeId), Parameter: nameof(Customer.TypeId)),
    (Rule: await IsInvalidAsync(customer.StatusId), Parameter: nameof(Customer.StatusId)),
    (Rule: await IsInvalidAsync(customer.Identifier), Parameter: nameof(Customer.Identifier)),
    (Rule: await IsInvalidAsync(customer.CreatedBy), Parameter: nameof(Customer.CreatedBy)),
    (Rule: await IsInvalidAsync(customer.ModifiedBy), Parameter: nameof(Customer.ModifiedBy)),
    (Rule: await IsInvalidAsync(customer.DateCreated), Parameter: nameof(Customer.DateCreated)),
    (Rule: await IsInvalidAsync(customer.DateModified), Parameter: nameof(Customer.DateModified)),
    (Rule: await IsInvalidLengthAsync(customer.AccountNumber, 8), Parameter: nameof(Customer.AccountNumber)),
    (Rule: await IsInvalidLengthAsync(customer.BranchCode, 3), Parameter: nameof(Customer.BranchCode)),
    (Rule: await IsInvalidLengthAsync(customer.RegisteredName, 50), Parameter: nameof(Customer.RegisteredName)),
    (Rule: await IsInvalidLengthAsync(customer.TradingAs, 50), Parameter: nameof(Customer.TradingAs)),
    (Rule: await IsInvalidLengthAsync(customer.PriceLevel, 1), Parameter: nameof(Customer.PriceLevel)),
    (Rule: await IsInvalidLengthAsync(customer.RegistrationNumber, 20), Parameter: nameof(Customer.RegistrationNumber)),
    (Rule: await IsInvalidLengthAsync(customer.VatNumber, 20), Parameter: nameof(Customer.VatNumber)),
    (Rule: await IsInvalidLengthAsync(customer.TvLicenceNumber, 20), Parameter: nameof(Customer.TvLicenceNumber)),
    (Rule: await IsInvalidLengthAsync(customer.StatusReason, 256), Parameter: nameof(Customer.StatusReason)),
    (Rule: await IsInvalidLengthAsync(customer.IntelIPINumber, 50), Parameter: nameof(Customer.IntelIPINumber))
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
        Message = $"CustomerName exceed max length of {maxLength} characters"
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
                      (uriResult.Scheme == Uri.UriSchemeHttp ||
                      uriResult.Scheme == Uri.UriSchemeHttps);

        return new ValueTask<bool>(result);
    }

    private static async ValueTask ValidateIdAsync(Guid id) =>
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(Customer.Id)));

    private static void ValidateCustomerIsNotNull(Customer customer)
    {
        if (customer is null)
        {
            throw new NullCustomerException(message: "Customer is null");
        }
    }

    private static ValueTask ValidateStorageCustomerAsync(Customer maybeCustomer, Guid id)
    {
        if (maybeCustomer is null)
        {
            throw new NotFoundCustomerException(
                message: $"Customer not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageCustomerOnModifyAsync(
        Customer inputCustomer, Customer storageCustomer)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputCustomer.CreatedBy.ToString(),
                second: storageCustomer.CreatedBy.ToString(),
                secondName: nameof(Customer.CreatedBy)),

            Parameter: nameof(Customer.CreatedBy)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidCustomerException = new InvalidCustomerException(
            message: "Customer is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidCustomerException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidCustomerException.ThrowIfContainsErrors();
    }
}

