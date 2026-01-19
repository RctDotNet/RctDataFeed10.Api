// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

public class InvalidCustomerBalanceException : Xeption
{
    public InvalidCustomerBalanceException(string message)
        : base(message)
    { }
}