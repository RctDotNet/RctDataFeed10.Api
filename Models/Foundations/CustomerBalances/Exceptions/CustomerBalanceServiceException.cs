// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

public class CustomerBalanceServiceException : Xeption
{
    public CustomerBalanceServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}