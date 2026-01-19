// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyCategories.Exceptions;

public class FailedOperationCompanyCategoryException : Xeption
{
    public FailedOperationCompanyCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}