// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyCategories.Exceptions;

public class CompanyCategoryDependencyValidationException : Xeption
{
    public CompanyCategoryDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}