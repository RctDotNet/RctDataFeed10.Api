// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.WarpSubCategories.Exceptions;

public class WarpSubCategoryValidationException : Xeption
{
    public WarpSubCategoryValidationException(string message, Xeption innerException)
        : base(message, innerException)
    { }
}