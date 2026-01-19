// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Categories.Exceptions;

public class InvalidCategoryException : Xeption
{
    public InvalidCategoryException(string message)
        : base(message)
    { }
}