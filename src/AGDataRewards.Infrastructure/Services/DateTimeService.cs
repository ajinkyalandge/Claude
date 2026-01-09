using AGDataRewards.Application.Common.Interfaces;

namespace AGDataRewards.Infrastructure.Services;

public class DateTimeService : IDateTimeService
{
    public DateTime UtcNow => DateTime.UtcNow;
}
