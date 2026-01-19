// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Customers.Exceptions;

public class FailedServiceCustomerException : Xeption
{
    public FailedServiceCustomerException(string message, Exception innerException)
        : base(message, innerException)
    { }
}