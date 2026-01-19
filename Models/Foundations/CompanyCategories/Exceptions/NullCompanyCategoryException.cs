// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Xeptions;

namespace RctDataFeed10.Api.Models.Foundations.CompanyCategories.Exceptions;

public class NullCompanyCategoryException : Xeption
{
    public NullCompanyCategoryException(string message)
        : base(message)
    { }
}