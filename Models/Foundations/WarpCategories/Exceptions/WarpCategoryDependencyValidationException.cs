// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;

public class WarpCategoryDependencyValidationException : Xeption
{
    public WarpCategoryDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}