// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

public class InvalidCompanyTypeException : Xeption
{
    public InvalidCompanyTypeException(string message)
        : base(message)
    { }
}