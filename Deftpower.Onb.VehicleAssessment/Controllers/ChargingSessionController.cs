using Deftpower.Onb.VehicleAssessment.Models;
using Deftpower.Onb.VehicleAssessment.Repositories;
using Deftpower.Onb.VehicleAssessment.Services;
using Microsoft.AspNetCore.Mvc;

namespace Deftpower.Onb.VehicleAssessment.Controllers
{
    [ApiController]
    [Route("api/sessions")]
    public class ChargingSessionController : ControllerBase
    {
        private readonly IChargingSessionRepository _chargingSessionRepository;

        public ChargingSessionController(IChargingSessionRepository chargingSessionRepository)
        {
            _chargingSessionRepository = chargingSessionRepository;
        }

        [HttpPut]
        public IActionResult CreateOrUpdateSession(ChargingSession chargingSession)
        {
            try
            {
                var sessionInspector = new SessionInspector();
                sessionInspector.Validate(chargingSession);

                var ongoingChargingSession = _chargingSessionRepository
                    .GetChargingSession(chargingSession.ChargePointId, chargingSession.SessionId);

                if (ongoingChargingSession == null)
                {
                    _chargingSessionRepository.AddChargingSession(chargingSession);
                    return Created();
                }

                sessionInspector.ValidateUpdate(ongoingChargingSession, chargingSession);

                var sessionUpdator = new SessionUpdater();
                ongoingChargingSession = sessionUpdator.Update(ongoingChargingSession, chargingSession);

                _chargingSessionRepository.UpdateChargingSession(ongoingChargingSession);

                return StatusCode(204);
            }
            catch (ArgumentNullException nex)
            {
                return BadRequest(nex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch
            {
                return BadRequest();
            }
        }

        [Route("/api/users/{userId}/sessions")]
        [HttpGet]
        public ActionResult GetSessionsByUser(string userId)
        {
            try
            {
                var sessionInspector = new SessionInspector();
                sessionInspector.ValidateUser(userId);

                return Ok(_chargingSessionRepository.GetChargingSessionsByUserId(userId));
            }
            catch
            {
                return BadRequest();
            }
        }
    }
}