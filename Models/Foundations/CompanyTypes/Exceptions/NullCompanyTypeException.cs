// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

public class NullCompanyTypeException : Xeption
{
    public NullCompanyTypeException(string message)
        : base(message)
    { }
}