// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Categories.Exceptions;

public class CategoryDependencyValidationException : Xeption
{
    public CategoryDependencyValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}