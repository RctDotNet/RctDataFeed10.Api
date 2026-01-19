// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class ExclusionsPerCustomerDependencyException : Xeption
{
    public ExclusionsPerCustomerDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}