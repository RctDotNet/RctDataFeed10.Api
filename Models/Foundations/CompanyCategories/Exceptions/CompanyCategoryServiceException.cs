// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyCategories.Exceptions;

public class CompanyCategoryServiceException : Xeption
{
    public CompanyCategoryServiceException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}