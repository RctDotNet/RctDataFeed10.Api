// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using System.Collections;

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

public class AlreadyExistsCompanyTypeException : Xeption
{
    public AlreadyExistsCompanyTypeException(string message, Exception innerException, IDictionary data)
        : base(message, innerException, data)
    { }
}