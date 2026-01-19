// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

public class NullCustomerBalanceException : Xeption
{
    public NullCustomerBalanceException(string message)
        : base(message)
    { }
}