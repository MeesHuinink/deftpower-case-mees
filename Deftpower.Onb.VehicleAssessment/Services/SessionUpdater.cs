using Deftpower.Onb.VehicleAssessment.Models;

namespace Deftpower.Onb.VehicleAssessment.Services;

public class SessionUpdater
{
    public ChargingSession Update(ChargingSession ongoingChargingSession, ChargingSession chargingSession)
    {
        ongoingChargingSession.StartTime = ongoingChargingSession.StartTime < chargingSession.StartTime
            ? ongoingChargingSession.StartTime
            : chargingSession.StartTime;

        ongoingChargingSession.EnergyKwh = ongoingChargingSession.EnergyKwh < chargingSession.EnergyKwh
            ? chargingSession.EnergyKwh
            : ongoingChargingSession.EnergyKwh;

        ongoingChargingSession.EndTime = ongoingChargingSession.EndTime < chargingSession.EndTime
            ? chargingSession.EndTime ?? ongoingChargingSession.EndTime
            : ongoingChargingSession.EndTime ?? chargingSession.EndTime;

        return ongoingChargingSession;
    }
}
