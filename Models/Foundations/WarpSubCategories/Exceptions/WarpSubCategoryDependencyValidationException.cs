// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;

public class WarpSubCategoryDependencyValidationException : Xeption
{
    public WarpSubCategoryDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}