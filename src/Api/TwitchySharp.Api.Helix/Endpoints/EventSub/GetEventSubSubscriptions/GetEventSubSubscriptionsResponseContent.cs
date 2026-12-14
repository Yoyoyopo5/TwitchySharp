namespace TwitchySharp.Api.Helix.EventSub;
/// <summary>
/// Contains a list of existing EventSub subscriptions.
/// </summary>
public record GetEventSubSubscriptionsResponseContent
    : IPageableResponse
{
    /// <summary>
    /// The list of subscriptions ordered by creation time (ascending).
    /// </summary>
    public required EventSubSubscription[] Data { get; init; }
    /// <summary>
    /// The total number of subscriptions that you've created.
    /// </summary>
    /// <remarks>
    /// If you use a user access token, the count includes only the user's WebSocket subscriptions.
    /// </remarks>
    public required int Total { get; init; }
    /// <summary>
    /// The sum of all of your subscription costs.
    /// </summary>
    public required int TotalCost { get; init; }
    /// <summary>
    /// The maximum total cost that you're allowed to incur for all subscriptions that you create.
    /// </summary>
    /// <remarks>
    /// If you use a user access token, this is the WebSocket limit of 10.
    /// </remarks>
    public required int MaxTotalCost { get; init; }
    /// <summary>
    /// Used to get the next page of subscriptions. 
    /// The <see cref="Pagination.Cursor"/> is <see langword="null"/> if there are no more pages to get.
    /// </summary>
    /// <remarks>
    /// The number of subscriptions returned per page is undertermined.
    /// </remarks>
    public required Pagination Pagination { get; init; }
}
