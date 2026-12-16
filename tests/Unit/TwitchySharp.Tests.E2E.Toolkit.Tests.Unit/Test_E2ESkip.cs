using System.Net;
using TwitchySharp.Api;
using TwitchySharp.Infrastructure.Functional;

namespace TwitchySharp.Tests.E2E;

public class Test_E2ESkip
{
    [Theory]
    [InlineData(E2EPrerequisite.NeedsLiveBroadcaster, "The broadcaster is not live.", "[NeedsLiveBroadcaster] The broadcaster is not live.")]
    [InlineData(E2EPrerequisite.NeedsOrgClient, "Org only.", "[NeedsOrgClient] Org only.")]
    [InlineData(E2EPrerequisite.NeedsGuestStarSession, "", "[NeedsGuestStarSession] ")]
    public void FormatReason_IncludesCategoryAndDetail(E2EPrerequisite prerequisite, string detail, string expected)
        => Assert.Equal(expected, E2ESkip.FormatReason(prerequisite, detail));

    [Fact]
    public void IsStatus_MatchingStatusCode_ReturnsTrue()
        => Assert.True(E2ESkip.IsStatus(new UnexpectedHttpStatusCodeError(HttpStatusCode.NotFound, ""), HttpStatusCode.Forbidden, HttpStatusCode.NotFound));

    [Fact]
    public void IsStatus_OtherStatusCode_ReturnsFalse()
        => Assert.False(E2ESkip.IsStatus(new UnexpectedHttpStatusCodeError(HttpStatusCode.BadRequest, ""), HttpStatusCode.NotFound));

    [Fact]
    public void IsStatus_NullError_ReturnsFalse()
        => Assert.False(E2ESkip.IsStatus(null, HttpStatusCode.NotFound));

    [Fact]
    public void IsStatus_NonStatusError_ReturnsFalse()
        => Assert.False(E2ESkip.IsStatus(new Error(), HttpStatusCode.NotFound));

    [Fact]
    public void MissingConfigurationReason_OrganizationConfiguration_IsNeedsOrgClient()
    {
        string reason = E2ESkip.MissingConfigurationReason(typeof(OrganizationConfiguration), new TestName("drops-entitlements"));
        Assert.StartsWith("[NeedsOrgClient] ", reason);
        Assert.Contains("OrganizationConfiguration", reason);
        Assert.Contains("drops-entitlements", reason);
    }

    [Fact]
    public void MissingConfigurationReason_UserConfiguration_IsNeedsConfiguration()
        => Assert.StartsWith("[NeedsConfiguration] ", E2ESkip.MissingConfigurationReason(typeof(UserConfiguration), new TestName("x")));

    [Fact]
    public void When_ConditionFalse_DoesNotSkip()
        => E2ESkip.When(false, E2EPrerequisite.NeedsAccountData, "unused");

    [Fact]
    public void WhenStatus_NullError_DoesNotSkip()
        => E2ESkip.WhenStatus(null, E2EPrerequisite.KnownTwitchIssue, "403", HttpStatusCode.Forbidden);
}
