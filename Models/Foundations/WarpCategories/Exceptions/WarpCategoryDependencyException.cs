// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpCategories.Exceptions;

public class WarpCategoryDependencyException : Xeption
{
    public WarpCategoryDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}