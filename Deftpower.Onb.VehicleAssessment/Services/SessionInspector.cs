using Deftpower.Onb.VehicleAssessment.Models;

namespace Deftpower.Onb.VehicleAssessment.Services
{
    public class SessionInspector
    {
        public void Validate(ChargingSession? chargingSession)
        {
            if (chargingSession == null)
            {
                throw new ArgumentNullException(nameof(chargingSession), "Charging session cannot be null.");
            }

            if (string.IsNullOrEmpty(chargingSession?.SessionId))
            {
                throw new ArgumentNullException(nameof(chargingSession.SessionId), "Session ID cannot be null.");
            }

            Console.WriteLine($"Verifying charging session {chargingSession.SessionId} for validation.");

            ValidateUser(chargingSession.UserId);

            if (chargingSession.StartTime == default)
            {
                throw new ArgumentNullException(nameof(chargingSession.StartTime), "Start time cannot be null.");
            }
        }

        public void ValidateUpdate(ChargingSession? ongoingChargingSession, ChargingSession? chargingSession)
        {
            if (ongoingChargingSession?.UserId != chargingSession?.UserId)
            {
                throw new ArgumentException("Different user than first chargeSession update");
            }
        }

        public void ValidateUser(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new ArgumentNullException(nameof(userId), "User ID cannot be null.");
            }

            List<string> forbiddenUsers = ["user-2", "Q"];

            if (forbiddenUsers.Contains(userId))
            {
                throw new UnauthorizedAccessException($"User {userId} is not allowed to start a charging session.");
            }
        }
    }
}