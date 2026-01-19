// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.SubCategories.Exceptions;

public class FailedServiceSubCategoryException : Xeption
{
    public FailedServiceSubCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}