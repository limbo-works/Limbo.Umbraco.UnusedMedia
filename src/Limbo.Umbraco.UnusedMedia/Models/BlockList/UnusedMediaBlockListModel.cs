using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Limbo.Umbraco.UnusedMedia.Json;

namespace Limbo.Umbraco.UnusedMedia.Models.BlockList;

[JsonConverter(typeof(UnusedMediaBlockListJsonConverter))]
public class UnusedMediaBlockListModel : UnusedMediaJsonObjectBase {

    /// <summary>
    /// Gets the JSON format used by the block list value.
    /// </summary>
    [JsonIgnore]
    public UnusedMediaBlockListFormat Format { get; }

    [JsonPropertyName("layout")]
    public UnusedMediaBlockListLayout Layout { get; }

    [JsonPropertyName("contentData")]
    public IReadOnlyList<UnusedMediaBlockListContentData> ContentData { get; }

    [JsonPropertyName("settingsData")]
    public IReadOnlyList<UnusedMediaBlockListContentData> SettingsData { get; }

    [JsonIgnore]
    public List<UnusedMediaBlockListItem> Blocks { get; }

    public UnusedMediaBlockListModel(UnusedMediaBlockListFormat format, UnusedMediaBlockListLayout layout, IReadOnlyList<UnusedMediaBlockListContentData> contentData, IReadOnlyList<UnusedMediaBlockListContentData> settingsData, List<UnusedMediaBlockListItem> blocks, JsonObject json) : base(json) {
        Format = format;
        Layout = layout;
        ContentData = contentData;
        SettingsData = settingsData;
        Blocks = blocks;
    }

}