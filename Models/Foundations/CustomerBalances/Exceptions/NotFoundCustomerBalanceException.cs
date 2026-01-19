// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

public class NotFoundCustomerBalanceException : Xeption
{
    public NotFoundCustomerBalanceException(string message)
        : base(message) { }
}