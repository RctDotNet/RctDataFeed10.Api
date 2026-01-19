// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Customers.Exceptions;

public class InvalidCustomerException : Xeption
{
    public InvalidCustomerException(string message)
        : base(message)
    { }
}