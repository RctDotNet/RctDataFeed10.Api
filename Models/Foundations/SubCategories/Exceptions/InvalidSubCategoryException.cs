// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.SubCategories.Exceptions;

public class InvalidSubCategoryException : Xeption
{
    public InvalidSubCategoryException(string message)
        : base(message)
    { }
}