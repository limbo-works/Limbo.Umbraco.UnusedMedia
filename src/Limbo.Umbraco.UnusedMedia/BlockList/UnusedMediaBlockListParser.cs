using System.Text.Json;
using System.Text.Json.Nodes;
using Limbo.Umbraco.UnusedMedia.Json;
using Limbo.Umbraco.UnusedMedia.Models.BlockList;

namespace Limbo.Umbraco.UnusedMedia.BlockList;

/// <summary>
/// Parser for the raw JSON value of a block list property.
/// Supports both the legacy UDI-based format used prior to Umbraco 14
/// and the modern key-based format introduced in Umbraco 14.
/// </summary>
public class UnusedMediaBlockListParser {

    /// <summary>
    /// Parses the specified block list <paramref name="json"/>.
    /// </summary>
    /// <param name="json">The raw JSON value of the block list property.</param>
    /// <returns>An instance of <see cref="UnusedMediaBlockListModel"/>.</returns>
    public virtual UnusedMediaBlockListModel ParseBlockList(JsonObject json) {

        JsonObject layoutJson = json["layout"] as JsonObject ?? throw new JsonParseException("Block list value doesn't have a 'layout' object.");

        UnusedMediaBlockListFormat format = DetectFormat(json);

        UnusedMediaBlockListLayout layout = ParseBlockListLayout(layoutJson);

        IReadOnlyList<UnusedMediaBlockListContentData> contentData = json.GetArrayItems("contentData", ParseBlockListContentData);
        IReadOnlyList<UnusedMediaBlockListContentData> settingsData = json.GetArrayItems("settingsData", ParseBlockListContentData);

        Dictionary<Guid, UnusedMediaBlockListContentData> contentDataLookup = [];
        foreach (UnusedMediaBlockListContentData content in contentData) contentDataLookup.TryAdd(content.Key, content);

        Dictionary<Guid, UnusedMediaBlockListContentData> settingsDataLookup = [];
        foreach (UnusedMediaBlockListContentData settings in settingsData) settingsDataLookup.TryAdd(settings.Key, settings);

        List<UnusedMediaBlockListItem> blocks = [];

        foreach (UnusedMediaBlockListLayoutItem item in layout.Items) {

            // Skip blocks referencing content that isn't present in the contentData array.
            if (!contentDataLookup.TryGetValue(item.ContentKey, out UnusedMediaBlockListContentData? content)) continue;

            UnusedMediaBlockListContentData? settings = null;
            if (item.SettingsKey is { } settingsKey) settingsDataLookup.TryGetValue(settingsKey, out settings);

            blocks.Add(new UnusedMediaBlockListItem(item, content, settings));

        }

        return new UnusedMediaBlockListModel(format, layout, contentData, settingsData, blocks, json);

    }

    /// <summary>
    /// Parses the <c>layout</c> object of a block list value.
    /// </summary>
    public virtual UnusedMediaBlockListLayout ParseBlockListLayout(JsonObject json) {
        IReadOnlyList<UnusedMediaBlockListLayoutItem> items = json.GetArrayItems("Umbraco.BlockList", ParseBlockListLayoutItem);
        return new UnusedMediaBlockListLayout(items, json);
    }

    /// <summary>
    /// Parses a single item of the <c>Umbraco.BlockList</c> layout array.
    /// </summary>
    public virtual UnusedMediaBlockListLayoutItem ParseBlockListLayoutItem(JsonObject json) {

        Guid contentKey = json.GetGuid("contentKey")
                          ?? GetUdiKey(json, "contentUdi")
                          ?? throw new JsonParseException("Block list layout item doesn't have a valid 'contentKey' or 'contentUdi'.");

        Guid? settingsKey = json.GetGuid("settingsKey") ?? GetUdiKey(json, "settingsUdi");

        return new UnusedMediaBlockListLayoutItem(contentKey, settingsKey);

    }

    /// <summary>
    /// Parses a single entry of the <c>contentData</c> or <c>settingsData</c> array.
    /// </summary>
    /// <param name="json">The JSON object representing the entry.</param>
    /// <returns>An instance of <see cref="UnusedMediaBlockListContentData"/>.</returns>
    public virtual UnusedMediaBlockListContentData ParseBlockListContentData(JsonObject json) {

        Guid contentTypeKey = json.GetRequiredGuid("contentTypeKey");

        List<UnusedMediaBlockListProperty> properties = [];

        if (IsModernContentData(json)) {

            Guid key = json.GetRequiredGuid("key");

            foreach (JsonNode? item in json.GetArray("values") ?? []) {

                if (item is not JsonObject value) continue;

                UnusedMediaBlockListProperty? property = ParseBlockListProperty(value);
                if (property is not null) properties.Add(property);

            }

            return new UnusedMediaBlockListContentData(contentTypeKey, key, properties);

        } else {

            Guid key = GetUdiKey(json, "udi") ?? throw new JsonParseException("Block list content data doesn't have a valid 'udi'.");

            foreach ((string alias, JsonNode? value) in json) {

                // Skip properties describing the block itself.
                if (alias is "contentTypeKey" or "udi") continue;

                properties.Add(new UnusedMediaBlockListProperty(alias, ParsePropertyValue(value)));

            }

            return new UnusedMediaBlockListContentData(contentTypeKey, key, properties);

        }

    }

    /// <summary>
    /// Parses a single entry of the <c>values</c> array of a block list content or settings entry.
    /// </summary>
    /// <param name="json">The JSON object representing the property value.</param>
    /// <returns>An instance of <see cref="UnusedMediaBlockListProperty"/> if successful; otherwise, <see langword="null"/>.</returns>
    public virtual UnusedMediaBlockListProperty? ParseBlockListProperty(JsonObject json) {

        string? alias = json.GetString("alias");
        if (string.IsNullOrWhiteSpace(alias)) return null;

        string? editorAlias = json.GetString("editorAlias");
        string? culture = json.GetString("culture");
        string? segment = json.GetString("segment");

        object? value = ParsePropertyValue(json["value"]);

        return new UnusedMediaBlockListProperty(editorAlias, culture, segment, alias, value);

    }

    /// <summary>
    /// Parses the specified property <paramref name="value"/>, including nested block lists
    /// represented either as JSON objects or JSON encoded strings.
    /// </summary>
    /// <param name="value">The raw JSON value of the property.</param>
    /// <returns>The parsed block list model, or the original property value.</returns>
    protected virtual object? ParsePropertyValue(JsonNode? value) {

        // The modern format represents nested block lists as JSON objects.
        if (value is JsonObject obj && IsBlockList(obj)) return ParseBlockList(obj);

        // The legacy format represents nested block lists as JSON encoded strings.
        if (value is JsonValue jsonValue && jsonValue.TryGetValue(out string? str) && !string.IsNullOrWhiteSpace(str) && str.TrimStart().StartsWith('{')) {

            JsonNode? parsed;

            try {
                parsed = JsonNode.Parse(str);
            } catch (JsonException) {
                return value;
            }

            if (parsed is JsonObject nested && IsBlockList(nested)) return ParseBlockList(nested);

        }

        return value;

    }

    /// <summary>
    /// Gets whether the specified JSON object represents a block list value.
    /// </summary>
    /// <param name="json">The JSON object to examine.</param>
    /// <returns><see langword="true"/> if the object represents a block list; otherwise, <see langword="false"/>.</returns>
    protected virtual bool IsBlockList(JsonObject json) {
        return json["layout"] is JsonObject layout && layout["Umbraco.BlockList"] is JsonArray;
    }

    /// <summary>
    /// Gets whether the specified content data entry uses the modern block list format.
    /// </summary>
    /// <param name="json">The JSON object representing the content data entry.</param>
    /// <returns><see langword="true"/> if the entry uses the modern format; otherwise, <see langword="false"/>.</returns>
    protected virtual bool IsModernContentData(JsonObject json) {
        return json.GetGuid("key") is not null && json["values"] is JsonArray;
    }

    /// <summary>
    /// Gets the GUID key from the UDI stored in the specified property.
    /// </summary>
    /// <param name="json">The JSON object containing the UDI.</param>
    /// <param name="alias">The name of the property containing the UDI.</param>
    /// <returns>The GUID key, or <see langword="null"/> if the property doesn't contain a valid element UDI.</returns>
    protected virtual Guid? GetUdiKey(JsonObject json, string alias) {

        const string prefix = "umb://element/";

        string? udi = json.GetString(alias);

        if (string.IsNullOrWhiteSpace(udi)) return null;
        if (!udi.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return null;

        return Guid.TryParse(udi.AsSpan(prefix.Length), out Guid key) ? key : null;

    }

    /// <summary>
    /// Detects the JSON format used by the specified block list value.
    /// </summary>
    /// <param name="json">The raw JSON value of the block list property.</param>
    /// <returns>The detected block list format.</returns>
    public virtual UnusedMediaBlockListFormat DetectFormat(JsonObject json) {

        bool legacy = false;
        bool modern = false;

        if (json["layout"] is JsonObject layout && layout["Umbraco.BlockList"] is JsonArray items) {

            foreach (JsonNode? item in items) {

                if (item is not JsonObject obj) continue;

                if (obj.GetGuid("contentKey") is not null) {
                    modern = true;
                } else if (GetUdiKey(obj, "contentUdi") is not null) {
                    legacy = true;
                }

            }

        }

        foreach (string alias in new[] { "contentData", "settingsData" }) {

            if (json[alias] is not JsonArray entries) continue;

            foreach (JsonNode? entry in entries) {

                if (entry is not JsonObject obj) continue;

                if (IsModernContentData(obj)) {
                    modern = true;
                } else if (GetUdiKey(obj, "udi") is not null) {
                    legacy = true;
                }

            }

        }

        return (legacy, modern) switch {
            (true, true) => UnusedMediaBlockListFormat.Mixed,
            (true, false) => UnusedMediaBlockListFormat.Legacy,
            (false, true) => UnusedMediaBlockListFormat.Modern,
            _ => UnusedMediaBlockListFormat.Unknown
        };

    }

}