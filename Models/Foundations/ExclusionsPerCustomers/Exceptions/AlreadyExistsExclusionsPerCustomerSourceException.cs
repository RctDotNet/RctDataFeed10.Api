// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class AlreadyExistsExclusionsPerCustomerException : Xeption
{
    public AlreadyExistsExclusionsPerCustomerException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}