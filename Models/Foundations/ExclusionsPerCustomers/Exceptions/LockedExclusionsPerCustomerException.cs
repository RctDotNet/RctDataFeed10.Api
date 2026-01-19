// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class LockedExclusionsPerCustomerException : Xeption
{
    public LockedExclusionsPerCustomerException(string message, Exception innerException)
        : base(message, innerException)
    { }
}