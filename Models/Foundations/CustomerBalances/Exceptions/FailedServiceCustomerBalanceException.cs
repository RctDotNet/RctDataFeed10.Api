// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

public class FailedServiceCustomerBalanceException : Xeption
{
    public FailedServiceCustomerBalanceException(string message, Exception innerException)
        : base(message, innerException)
    { }
}