// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class InvalidExclusionsPerCustomerException : Xeption
{
    public InvalidExclusionsPerCustomerException(string message)
        : base(message)
    { }
}