using Deftpower.Onb.VehicleAssessment.Models;

namespace Deftpower.Onb.VehicleAssessment.Repositories;

public interface IChargingSessionRepository
{
    ChargingSession AddChargingSession(ChargingSession chargingSession);
    ChargingSession? GetChargingSession(string chargingPoint, string sessionId);
    IEnumerable<ChargingSession> GetChargingSessionsByUserId(string userId);
    ChargingSession UpdateChargingSession(ChargingSession chargingSession);
}
