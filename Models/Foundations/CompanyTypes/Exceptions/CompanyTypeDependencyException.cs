// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyTypes.Exceptions;

public class CompanyTypeDependencyException : Xeption
{
    public CompanyTypeDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}