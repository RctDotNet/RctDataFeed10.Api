// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CustomerBalances.Exceptions;

public class AlreadyExistsCustomerBalanceException : Xeption
{
    public AlreadyExistsCustomerBalanceException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}