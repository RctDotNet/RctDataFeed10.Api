// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Categories.Exceptions;

public class CategoryDependencyException : Xeption
{
    public CategoryDependencyException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}