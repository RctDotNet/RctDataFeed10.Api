// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Pillars;

namespace RctDataFeed10.Api.Services.Foundations.Pillars;

public partial interface IPillarService
{
    ValueTask<Pillar> AddPillarAsync(Pillar pillar);
    ValueTask<Pillar> RetrievePillarByIdAsync(Guid id);
    ValueTask<IQueryable<Pillar>> RetrieveAllPillarsAsync();
    ValueTask<Pillar> ModifyPillarAsync(Pillar pillar);
    ValueTask<Pillar> RemovePillarByIdAsync(Guid id);
}
