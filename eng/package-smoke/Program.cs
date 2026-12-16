// Compile-and-load smoke test for the packed TwitchySharp.* packages. It only has to
// compile against each package's public API and have every assembly load at run time.
using System.Reflection;

(string PackageId, Type Anchor)[] anchors =
[
    ("TwitchySharp.Core", typeof(TwitchySharp.Infrastructure.Functional.Error)),
    ("TwitchySharp.Api", typeof(TwitchySharp.Api.TwitchClient)),
    ("TwitchySharp.Api.Authentication", typeof(TwitchySharp.Api.Authentication.AppAccessTokenResolution)),
    ("TwitchySharp.Api.Helix", typeof(TwitchySharp.Api.Helix.Ads.GetAdScheduleRequest)),
    ("TwitchySharp.EventSub", typeof(TwitchySharp.EventSub.EventSubTransport)),
    ("TwitchySharp.EventSub.Webhooks", typeof(TwitchySharp.EventSub.Webhooks.Crypto.VerifyWebhookHashExtensions)),
    ("TwitchySharp.EventSub.Webhooks.AspNetCore", typeof(TwitchySharp.EventSub.Webhooks.AspNetCore.TwitchWebhooksRouteExtensions)),
    ("TwitchySharp.EventSub.Websocket", typeof(TwitchySharp.EventSub.Websocket.Clients.EventSubWebsocketClient)),
];

var failed = false;
foreach (var (packageId, anchor) in anchors)
{
    var assembly = anchor.Assembly;
    var name = assembly.GetName().Name;
    var exported = assembly.GetExportedTypes().Length;
    var ok = name == packageId && exported > 0;
    failed |= !ok;
    Console.WriteLine($"{(ok ? "OK  " : "FAIL")} {packageId}: {anchor.FullName} ({exported} public types, {assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion})");
}

// A small amount of real behaviour from the dependency-free core package.
var error = new TwitchySharp.Infrastructure.Functional.Error();
Console.WriteLine($"Error type: {error.GetType().Name}");

return failed ? 1 : 0;
