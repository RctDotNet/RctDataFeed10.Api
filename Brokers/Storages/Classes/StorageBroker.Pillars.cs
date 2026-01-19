// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.EntityFrameworkCore;

using RctDataFeed10.Api.Models.Foundations.Pillars;

namespace RctDataFeed10.Api.Brokers.Storages;

public partial class StorageBroker
{
    public DbSet<Pillar> Pillars { get; set; }

    public async ValueTask<Pillar> InsertPillarAsync(Pillar pillar) =>
        await InsertAsync(pillar);

    public async ValueTask<IQueryable<Pillar>> SelectAllPillarsAsync() =>
        await SelectAllAsync<Pillar>();

    public async ValueTask<Pillar?> SelectPillarByIdAsync(Guid id) =>
        await SelectAsync<Pillar>(id);

    public async ValueTask<Pillar> UpdatePillarAsync(Pillar pillar) =>
        await UpdateAsync(pillar);

    public async ValueTask<Pillar> DeletePillarAsync(Pillar pillar) =>
        await DeleteAsync(pillar);
}
