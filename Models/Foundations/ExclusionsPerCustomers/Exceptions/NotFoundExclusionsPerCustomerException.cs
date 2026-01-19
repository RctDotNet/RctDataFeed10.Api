// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.ExclusionsPerCustomers.Exceptions;

public class NotFoundExclusionsPerCustomerException : Xeption
{
    public NotFoundExclusionsPerCustomerException(string message)
        : base(message)
    { }
}