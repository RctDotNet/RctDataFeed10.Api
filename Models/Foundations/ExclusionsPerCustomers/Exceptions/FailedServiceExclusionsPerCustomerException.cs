// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class FailedServiceExclusionsPerCustomerException : Xeption
{
    public FailedServiceExclusionsPerCustomerException(string message, Exception innerException)
        : base(message, innerException)
    { }
}