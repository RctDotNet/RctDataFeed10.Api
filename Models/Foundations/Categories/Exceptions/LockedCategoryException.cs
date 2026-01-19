// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.Categories.Exceptions;

public class LockedCategoryException : Xeption
{
    public LockedCategoryException(string message, Exception innerException)
        : base(message, innerException)
    { }
}