// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyCategories.Exceptions;

public class InvalidCompanyCategoryException : Xeption
{
    public InvalidCompanyCategoryException(string message)
        : base(message)
    { }
}