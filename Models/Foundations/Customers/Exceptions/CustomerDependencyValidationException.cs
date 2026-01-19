// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Customers.Exceptions;

public class CustomerDependencyValidationException : Xeption
{
    public CustomerDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}