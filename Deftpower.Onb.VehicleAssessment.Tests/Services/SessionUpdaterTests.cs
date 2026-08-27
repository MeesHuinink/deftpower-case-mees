using Deftpower.Onb.VehicleAssessment.Models;
using Deftpower.Onb.VehicleAssessment.Services;

namespace Deftpower.Onb.VehicleAssessment.Tests.Services;

public class SessionUpdaterTests
{
    private readonly SessionUpdater _sessionUpdater = new();

    public static TheoryData<DateTime, DateTime, DateTime> StartTimeCases => new()
    {
        { new DateTime(2026, 8, 27), new DateTime(2026, 8, 27), new DateTime(2026, 8, 27) },
        { new DateTime(2026, 8, 27), new DateTime(2026, 8, 28), new DateTime(2026, 8, 27) },
        { new DateTime(2026, 8, 28), new DateTime(2026, 8, 27), new DateTime(2026, 8, 27) },
    };

    [Theory]
    [MemberData(nameof(StartTimeCases))]
    public void Update_DifferentStartTimes_SetLowestTime(DateTime ongoingStartTime, DateTime startTime, DateTime expected)
    {
        var ongoingChargingSession = Session(startTime: ongoingStartTime);
        var chargingSession = Session(startTime: startTime);

        var result = _sessionUpdater.Update(ongoingChargingSession, chargingSession);

        Assert.Equal(expected, result.StartTime);
    }

    public static TheoryData<DateTime?, DateTime?, DateTime?> EndTimeCases => new()
    {
        { null, null, null },
        { new DateTime(2026, 8, 27), null, new DateTime(2026, 8, 27) },
        { null, new DateTime(2026, 8, 27), new DateTime(2026, 8, 27) },
        { new DateTime(2026, 8, 27), new DateTime(2026, 8, 28), new DateTime(2026, 8, 28) },
        { new DateTime(2026, 8, 28), new DateTime(2026, 8, 27), new DateTime(2026, 8, 28) },
        { new DateTime(2026, 8, 28), new DateTime(2026, 8, 28), new DateTime(2026, 8, 28) },
    };

    [Theory]
    [MemberData(nameof(EndTimeCases))]
    public void Update_DifferentEndTimes_SetHighestTime(DateTime? ongoingEndTime, DateTime? endTime, DateTime? expected)
    {
        var ongoingChargingSession = Session(endTime: ongoingEndTime);
        var chargingSession = Session(endTime: endTime);

        var result = _sessionUpdater.Update(ongoingChargingSession, chargingSession);

        Assert.Equal(expected, result.EndTime);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, 1, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 2, 2)]
    [InlineData(2, 1, 2)]
    public void Update_DifferentEnergyKwh_SetHighestValue(double ongoingEnergyKwh, double energyKwh, double expected)
    {
        var ongoingChargingSession = Session(energyKwh: ongoingEnergyKwh);
        var chargingSession = Session(energyKwh: energyKwh);

        var result = _sessionUpdater.Update(ongoingChargingSession, chargingSession);

        Assert.Equal(expected, result.EnergyKwh);
    }

    private static ChargingSession Session(DateTime? startTime = null, DateTime? endTime = null, double energyKwh = default) => new()
    {
        SessionId = "session-1",
        UserId = "user-1",
        ChargePointId = "cpo-1",
        StartTime = startTime ?? DateTime.Now,
        EndTime = endTime,
        EnergyKwh = energyKwh
    };
}
