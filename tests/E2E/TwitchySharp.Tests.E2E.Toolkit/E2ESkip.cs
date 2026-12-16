using System.Diagnostics.CodeAnalysis;
using System.Net;
using TwitchySharp.Api;
using TwitchySharp.Infrastructure.Functional;
using Xunit;

namespace TwitchySharp.Tests.E2E;

/// <summary>
/// The reason an E2E test cannot run to completion on a given account or channel state.
/// The category name is included in the xUnit skip message so a test run reports WHY a test was skipped.
/// </summary>
public enum E2EPrerequisite
{
    /// <summary>No identity in the configuration (user secrets / environment) lists the test.</summary>
    NeedsConfiguration,
    /// <summary>The broadcaster must be live (and sometimes have viewers).</summary>
    NeedsLiveBroadcaster,
    /// <summary>The client must be owned by an organization (e.g. Drops entitlements).</summary>
    NeedsOrgClient,
    /// <summary>The test extension must have a released version or be active on a live channel.</summary>
    NeedsReleasedExtension,
    /// <summary>A Guest Star session (and joined guest) must be available. Guest Star endpoints are in beta.</summary>
    NeedsGuestStarSession,
    /// <summary>The broadcaster needs existing data (an ad schedule, VODs, redemptions, followers, ...).</summary>
    NeedsAccountData,
    /// <summary>Twitch is known to reject the request independent of this library (tracked in issue #81).</summary>
    KnownTwitchIssue
}

public static class E2ESkip
{
    /// <summary>Formats a skip message as "[Category] detail".</summary>
    public static string FormatReason(E2EPrerequisite prerequisite, string detail)
        => $"[{prerequisite}] {detail}";

    /// <summary>
    /// Builds the skip message used when no configured identity of type <paramref name="identityType"/> lists the test.
    /// An <see cref="OrganizationConfiguration"/> is categorized as <see cref="E2EPrerequisite.NeedsOrgClient"/>.
    /// </summary>
    public static string MissingConfigurationReason(Type identityType, TestName testName)
        => FormatReason(
            identityType == typeof(OrganizationConfiguration) ? E2EPrerequisite.NeedsOrgClient : E2EPrerequisite.NeedsConfiguration,
            $"No {identityType.Name} found for endpoint {testName}. Add \"{testName}\" to the Tests list of a matching entry in the E2E configuration.");

    /// <summary>Returns true if the error is an unexpected HTTP status code error with one of the given status codes.</summary>
    public static bool IsStatus(Error? error, params HttpStatusCode[] statusCodes)
        => error is UnexpectedHttpStatusCodeError e && statusCodes.Contains(e.StatusCode);

    /// <summary>Skips the current test, reporting the prerequisite category and detail.</summary>
    [DoesNotReturn]
    public static void Skip(E2EPrerequisite prerequisite, string detail)
        => Assert.Skip(FormatReason(prerequisite, detail));

    /// <summary>Skips the current test when the condition is true, reporting the prerequisite category and detail.</summary>
    public static void When([DoesNotReturnIf(true)] bool condition, E2EPrerequisite prerequisite, string detail)
        => Assert.SkipWhen(condition, FormatReason(prerequisite, detail));

    /// <summary>Skips the current test when the error has one of the given HTTP status codes.</summary>
    public static void WhenStatus(Error? error, E2EPrerequisite prerequisite, string detail, params HttpStatusCode[] statusCodes)
        => When(IsStatus(error, statusCodes), prerequisite, detail);
}
