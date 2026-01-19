// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class ExclusionsPerCustomerValidationException : Xeption
{
    public ExclusionsPerCustomerValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}