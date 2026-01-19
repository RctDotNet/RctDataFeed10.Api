// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Models.Foundations.Pillars;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial interface IStorageBroker
{
    ValueTask<Pillar> InsertPillarAsync(Pillar pillar);
    ValueTask<IQueryable<Pillar>> SelectAllPillarsAsync();
    ValueTask<Pillar?> SelectPillarByIdAsync(Guid id);
    ValueTask<Pillar> UpdatePillarAsync(Pillar pillar);
    ValueTask<Pillar> DeletePillarAsync(Pillar pillar);
}
