// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Customers.Exceptions;

public class NotFoundCustomerException : Xeption
{
    public NotFoundCustomerException(string message)
        : base(message) { }
}