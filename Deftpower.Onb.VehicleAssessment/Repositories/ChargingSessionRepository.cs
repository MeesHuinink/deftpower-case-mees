using Deftpower.Onb.VehicleAssessment.Models;

namespace Deftpower.Onb.VehicleAssessment.Repositories;

public class ChargingSessionRepository : IChargingSessionRepository
{
    public List<ChargingSession> ChargingSessions;

    public ChargingSessionRepository()
    {
        ChargingSessions = new();
    }

    public ChargingSession AddChargingSession(ChargingSession chargingSession)
    {
        ChargingSessions.Add(chargingSession);
        return chargingSession;
    }

    public ChargingSession UpdateChargingSession(ChargingSession chargingSession)
    {
        var existing = GetChargingSession(chargingSession.ChargePointId, chargingSession.SessionId);

        if (existing == null)
        {
            throw new ArgumentException();
        }

        existing.StartTime = chargingSession.StartTime;
        existing.EndTime = chargingSession.EndTime;
        existing.EnergyKwh = chargingSession.EnergyKwh;

        return existing;
    }

    public ChargingSession? GetChargingSession(string chargingPoint, string sessionId)
    {
        return ChargingSessions
            .SingleOrDefault(s =>
                s.ChargePointId == chargingPoint &&
                s.SessionId == sessionId);
    }

    public IEnumerable<ChargingSession> GetChargingSessionsByUserId(string userId)
    {
        return ChargingSessions
            .Where(s =>
                s.UserId == userId)
            .OrderByDescending(x => x.StartTime);
    }
}
