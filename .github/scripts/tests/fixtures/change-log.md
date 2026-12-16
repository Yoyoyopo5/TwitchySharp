# Documentation Changelog

Every change made to the Twitch developer documentation

Source: https://dev.twitch.tv/docs/change-log/

## 2026

### 2026-12-14 {#2026-12-14}

Broadcasters can now activate up to three [Component Extensions](https://dev.twitch.tv/docs/extensions.md#component-extension), up from two.

The `component` dictionary in [Get User Active Extensions](https://dev.twitch.tv/docs/api/reference/users.md#get-user-active-extensions) now always contains the keys 1, 2, and 3.

### 2026-12-11 {#2026-12-11}

Added the `is_free_trial` field so you can tell a free trial subscription from a paid one:

- [Get Broadcaster Subscriptions](https://dev.twitch.tv/docs/api/reference/subscriptions.md#get-broadcaster-subscriptions) and [Check User Subscription](https://dev.twitch.tv/docs/api/reference/subscriptions.md#check-user-subscription): **true** while the subscription is in a free trial.
- [Channel Subscribe](https://dev.twitch.tv/docs/eventsub/reference/channel.md#channel-subscribe) (channel.subscribe): **true** when the notification is for the start of a free trial.
- [Channel Subscription End](https://dev.twitch.tv/docs/eventsub/reference/channel.md#channel-subscription-end) (channel.subscription.end): **true** when the subscription that ended was a free trial the user never paid for.
- [Channel Chat Notification](https://dev.twitch.tv/docs/eventsub/reference/chat.md#channel-chat-notification) (channel.chat.notification): **true** in the `sub` and `resub` objects when the notice is for the start of a free trial.
- [IRC USERNOTICE](https://dev.twitch.tv/docs/chat/irc.md#usernotice-tags): the `msg-param-is-free-trial` tag is set to `true` on `sub` and `resub` notices for the start of a free trial.

### 2026-12-10 {#2026-12-10}

The following API endpoints are now available in open beta for managing a broadcaster's Custom Power-ups.
* [Create Custom Power-up](https://dev.twitch.tv/docs/api/reference/bits.md#create-custom-power-up)
* [Update Custom Power-up](https://dev.twitch.tv/docs/api/reference/bits.md#update-custom-power-up)
* [Delete Custom Power-up](https://dev.twitch.tv/docs/api/reference/bits.md#delete-custom-power-up)

`channel:manage:power_ups` has been added to the [Twitch API and EventSub scopes](https://dev.twitch.tv/docs/authentication/scopes.md#twitch-api-and-eventsub-scopes).

The [Get Custom Power-up](https://dev.twitch.tv/docs/api/reference/bits.md#get-custom-power-up) API endpoint has been updated to accept an app access token and the `channel:manage:power_ups` scope, and has a new optional `only_manageable_rewards` parameter to return only the Custom Power-ups your app can manage.

The [channel.custom_power_up_redemption.add](https://dev.twitch.tv/docs/eventsub/reference/channel.md#channel-custom-power-up-redemption-add) EventSub subscription type has been updated to accept the `channel:manage:power_ups` scope.

### 2026-11-25 {#2026-11-25}

Updated Twitch's [Game Engine Plugins](https://dev.twitch.tv/docs/game-engine-plugins.md) and their documentation. Updated plugins are available on the overview page.

Changes include:
- Updated Unity and Unreal plugins to support updated Twitch APIs and EventSub subscriptions
- Updated Unreal plugin to C++20 and Unreal Engine 5.8
- Various code-breaking SDK name changes
- Added new [Godot plugin](https://dev.twitch.tv/docs/game-engine-plugins/godot-reference.md)

For a more detailed changelog, see [Plugins Changelog](https://dev.twitch.tv/docs/game-engine-plugins/change-log.md).

## 2025

### 2025-12-19 {#2025-12-19}

* [Create Clip From VOD](https://dev.twitch.tv/docs/api/reference/clips.md#create-clip-from-vod) is now available in open beta.
* [Create Clip](https://dev.twitch.tv/docs/api/reference/clips.md#create-clip) has been updated to include the following improvements:
  * 2k video (if applicable)
  * Vertical video from dual format streams (if applicable)
  * An optional parameter for **title**
  * An optional parameter for **duration**
  * An updated edit URL with more features
