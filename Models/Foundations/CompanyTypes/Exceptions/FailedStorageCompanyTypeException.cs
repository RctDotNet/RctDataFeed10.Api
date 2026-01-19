// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

public class FailedStorageCompanyTypeException : Xeption
{
    public FailedStorageCompanyTypeException(string message, Exception innerException)
        : base(message, innerException)
    { }
}