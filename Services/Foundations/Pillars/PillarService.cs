// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Models.Foundations.Pillars;
using RctDataFeed10.Api.Models.Foundations.Pillars.Exceptions;

namespace RctDataFeed10.Api.Services.Foundations.Pillars;

public partial class PillarService : IPillarService
{
    private readonly IStorageBroker storageBroker;
    private readonly IDateTimeBroker dateTimeBroker;
    private readonly ILoggingBroker loggingBroker;

    public PillarService(
        IStorageBroker storageBroker,
        IDateTimeBroker dateTimeBroker,
        ILoggingBroker loggingBroker)
    {
        this.storageBroker = storageBroker;
        this.dateTimeBroker = dateTimeBroker;
        this.loggingBroker = loggingBroker;
    }

    public ValueTask<Pillar> AddPillarAsync(Pillar pillar) =>
        TryCatch(async () =>
        {
            await ValidatePillarOnAddAsync(pillar);
            return await this.storageBroker.InsertPillarAsync(pillar);

        });

    public ValueTask<Pillar> RetrievePillarByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Pillar? maybePillar = await this.storageBroker
                .SelectPillarByIdAsync(id);

            if (maybePillar is null)
            {
                throw new NotFoundPillarException($"Pillar with id {id} not found.");
            }

            await ValidateStoragePillarAsync(maybePillar, id);

            return maybePillar;
        });

    public ValueTask<IQueryable<Pillar>> RetrieveAllPillarsAsync() =>
        TryCatch(async () => await this.storageBroker.SelectAllPillarsAsync());

    public ValueTask<Pillar> ModifyPillarAsync(Pillar pillar) =>
        TryCatch(async () =>
        {
            await ValidatePillarOnModifyAsync(pillar);

            Pillar? maybePillar =
                await this.storageBroker.SelectPillarByIdAsync(pillar.Id);

            if (maybePillar is null)
            {
                throw new NotFoundPillarException($"Pillar with id {pillar.Id} not found.");
            }

            await ValidateStoragePillarAsync(maybePillar, pillar.Id);
            await ValidateAgainstStoragePillarOnModifyAsync(inputPillar: pillar, storagePillar: maybePillar);

            return await this.storageBroker.UpdatePillarAsync(pillar);
        });

    public ValueTask<Pillar> RemovePillarByIdAsync(Guid id) =>
        TryCatch(async () =>
        {
            await ValidateIdAsync(id);

            Pillar? maybePillar = await this.storageBroker
                .SelectPillarByIdAsync(id);

            if (maybePillar is null)
            {
                throw new NotFoundPillarException($"Pillar with id {id} not found.");
            }

            await ValidateStoragePillarAsync(maybePillar, id);

            return await this.storageBroker
                .DeletePillarAsync(maybePillar);
        });
}

