namespace Webhook.Enhanced.Destinations.Fluxer;

/// <summary>
/// Fluxer mention type.
/// </summary>
public enum FluxerMentionType
{
    /// <summary>
    /// No mentions.
    /// </summary>
    None,

    /// <summary>
    /// Allow @everyone mentions.
    /// </summary>
    Everyone,

    /// <summary>
    /// Allow @here mentions.
    /// </summary>
    Here
}
