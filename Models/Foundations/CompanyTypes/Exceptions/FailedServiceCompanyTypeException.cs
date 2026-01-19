// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

public class FailedServiceCompanyTypeException : Xeption
{
    public FailedServiceCompanyTypeException(string message, Exception innerException)
        : base(message, innerException)
    { }
}