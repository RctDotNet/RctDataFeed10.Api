// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

namespace RctDataFeed10.Api.Brokers.DateTimes;

public class DateTimeBroker : IDateTimeBroker
{
    public ValueTask<DateTimeOffset> GetCurrentDateTimeOffsetAsync() =>
        new ValueTask<DateTimeOffset>(DateTimeOffset.UtcNow);

    public ValueTask<DateOnly> GetCurrentDateOnlyAsync() =>
        new ValueTask<DateOnly>(DateOnly.FromDateTime(DateTime.UtcNow));

    public ValueTask<DateTime> GetCurrentDateTimeAsync() =>
        new ValueTask<DateTime>(DateTime.UtcNow);
}
