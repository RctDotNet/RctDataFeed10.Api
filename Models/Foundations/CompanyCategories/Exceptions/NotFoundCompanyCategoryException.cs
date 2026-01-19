// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyCategories.Exceptions;

public class NotFoundCompanyCategoryException : Xeption
{
    public NotFoundCompanyCategoryException(string message)
        : base(message)
    { }
}