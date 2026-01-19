// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

public class FailedOperationCompanyTypeException : Xeption
{
    public FailedOperationCompanyTypeException(string message, Exception innerException)
        : base(message, innerException)
    { }
}