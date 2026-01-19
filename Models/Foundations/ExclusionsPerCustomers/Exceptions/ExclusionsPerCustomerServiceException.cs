// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class ExclusionsPerCustomerServiceException : Xeption
{
    public ExclusionsPerCustomerServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}