// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

public class FailedOperationCustomerBalanceException : Xeption
{
    public FailedOperationCustomerBalanceException(string message, Exception innerException)
        : base(message, innerException)
    { }
}