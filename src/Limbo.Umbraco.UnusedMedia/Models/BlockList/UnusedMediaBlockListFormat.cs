namespace Limbo.Umbraco.UnusedMedia.Models.BlockList;

/// <summary>
/// Specifies the JSON format used by a block list value.
/// </summary>
public enum UnusedMediaBlockListFormat {

    /// <summary>
    /// The format could not be determined, typically because the block list is empty.
    /// </summary>
    Unknown,

    /// <summary>
    /// The UDI-based format used prior to Umbraco 14.
    /// </summary>
    Legacy,

    /// <summary>
    /// The key-based format introduced in Umbraco 14.
    /// </summary>
    Modern,

    /// <summary>
    /// The block list contains entries using both the legacy and modern formats.
    /// </summary>
    Mixed

}