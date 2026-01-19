// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.WarpSubClasses;

namespace RctDataFeed10.Api.Services.Foundations.WarpSubClasses;

public partial interface IWarpSubClassService
{
    ValueTask<WarpSubClass> AddWarpSubClassAsync(WarpSubClass warpSubClass);
    ValueTask<WarpSubClass> RetrieveWarpSubClassByIdAsync(Guid id);
    ValueTask<IQueryable<WarpSubClass>> RetrieveAllWarpSubClassesAsync();
    ValueTask<WarpSubClass> ModifyWarpSubClassAsync(WarpSubClass warpSubClass);
    ValueTask<WarpSubClass> RemoveWarpSubClassByIdAsync(Guid id);
}
