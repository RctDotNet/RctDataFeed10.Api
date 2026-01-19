// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------


namespace RctDataFeed10.Api.Services.Processing;

public interface ICreateWorksheetService
{
    MemoryStream Create<T>(IEnumerable<T> view);
    Task<MemoryStream> Create(string viewName);
}