using Deftpower.Onb.VehicleAssessment.Models;
using Deftpower.Onb.VehicleAssessment.Services;

namespace Deftpower.Onb.VehicleAssessment.Tests.Services;

public class SessionInspectorTests
{
    private readonly SessionInspector _sessionInspector = new();

    [Fact]
    public void Validate_SessionIsNull_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _sessionInspector.Validate(null));
    }

    [Fact]
    public void Validate_SessionIdIsNull_ThrowsArgumentNullException()
    {
        var session = Session(sessionId: null!);

        Assert.Throws<ArgumentNullException>(() => _sessionInspector.Validate(session));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_UserIdIsNullOrWhiteSpace_ThrowsArgumentNullException(string userId)
    {
        var session = Session(userId: userId);

        Assert.Throws<ArgumentNullException>(() => _sessionInspector.Validate(session));
    }

    [Fact]
    public void Validate_UserIdIsForbiddenUser_ThrowsUnauthorizedAccessException()
    {
        var session = Session(userId: "user-2");

        Assert.Throws<UnauthorizedAccessException>(() => _sessionInspector.Validate(session));
    }

    [Fact]
    public void Validate_StartTimeIsDefault_ThrowsArgumentNullException()
    {
        var session = Session(startTime: new DateTime());

        Assert.Throws<ArgumentNullException>(() => _sessionInspector.Validate(session));
    }

    [Fact]
    public void ValidateUpdate_SameUser_NoException()
    {
        _sessionInspector.ValidateUpdate(Session(), Session());
    }

    [Fact]
    public void ValidateUpdate_DifferentUser_ThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _sessionInspector.ValidateUpdate(Session(userId: "user-1"), Session(userId: "user-2")));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ValidateUser_UserIdIsNullOrWhiteSpace_ThrowsArgumentNullException(string userId)
    {
        Assert.Throws<ArgumentNullException>(() => _sessionInspector.ValidateUser(userId));
    }

    [Fact]
    public void ValidateUser_UserIdIsForbiddenUser_ThrowsUnauthorizedAccessException()
    {
        Assert.Throws<UnauthorizedAccessException>(() => _sessionInspector.ValidateUser("user-2"));
    }

    private static ChargingSession Session(
        string sessionId = "session-1",
        string userId = "user-1",
        string ChargePointId = "cpo-1",
        DateTime? startTime = null,
        DateTime? endTime = null,
        double energyKwh = default) => new()
    {
        SessionId = sessionId,
        UserId = userId,
        ChargePointId = ChargePointId,
        StartTime = startTime ?? DateTime.Now,
        EndTime = endTime,
        EnergyKwh = energyKwh
    };
}
