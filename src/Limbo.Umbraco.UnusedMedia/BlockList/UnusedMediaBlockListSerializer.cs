using System.Text.Json;
using System.Text.Json.Nodes;
using Limbo.Umbraco.UnusedMedia.Models.BlockList;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Limbo.Umbraco.UnusedMedia.BlockList;

/// <summary>
/// Class responsible for serializing block list models to JSON.
/// Supports both the legacy UDI-based format used prior to Umbraco 14
/// and the modern key-based format introduced in Umbraco 14.
/// </summary>
public class UnusedMediaBlockListSerializer {

    #region Public methods

    /// <summary>
    /// Serializes the specified block list <paramref name="model"/> to a JSON object.
    /// </summary>
    /// <param name="model">The block list model to serialize.</param>
    /// <param name="format">The target format, or <see langword="null"/> to use the format of the model.</param>
    /// <returns>An instance of <see cref="JsonObject"/> representing the block list.</returns>
    public virtual JsonObject SerializeToJsonObject(UnusedMediaBlockListModel model, UnusedMediaBlockListFormat? format = null) {

        UnusedMediaBlockListFormat targetFormat = ResolveFormat(model, format);

        JsonArray layout = [];
        JsonArray contentData = [];
        JsonArray settingsData = [];

        foreach (UnusedMediaBlockListLayoutItem item in model.Layout.Items) {
            layout.Add(SerializeLayoutItem(item, targetFormat));
        }

        foreach (UnusedMediaBlockListContentData content in model.ContentData) {
            contentData.Add(SerializeContentData(content, targetFormat));
        }

        foreach (UnusedMediaBlockListContentData settings in model.SettingsData) {
            settingsData.Add(SerializeContentData(settings, targetFormat));
        }

        JsonObject json = new() {
            ["layout"] = new JsonObject {
                ["Umbraco.BlockList"] = layout
            },
            ["contentData"] = contentData,
            ["settingsData"] = settingsData
        };

        if (targetFormat == UnusedMediaBlockListFormat.Modern) {
            json["expose"] = SerializeExpose(model);
        }

        return json;

    }

    /// <summary>
    /// Serializes the specified block list <paramref name="model"/> to a JSON string.
    /// </summary>
    /// <param name="model">The block list model to serialize.</param>
    /// <param name="format">The target format, or <see langword="null"/> to use the format of the model.</param>
    /// <param name="options">Optional JSON serializer options.</param>
    /// <returns>A JSON string representing the block list.</returns>
    public virtual string SerializeToJsonString(UnusedMediaBlockListModel model, UnusedMediaBlockListFormat? format = null, JsonSerializerOptions? options = null) {
        return SerializeToJsonObject(model, format).ToJsonString(options);
    }

    /// <summary>
    /// Serializes the specified block list <paramref name="model"/> to a Newtonsoft JSON object.
    /// </summary>
    /// <param name="model">The block list model to serialize.</param>
    /// <param name="format">The target format, or <see langword="null"/> to use the format of the model.</param>
    /// <returns>An instance of <see cref="JObject"/> representing the block list.</returns>
    public virtual JObject SerializeToJObject(UnusedMediaBlockListModel model, UnusedMediaBlockListFormat? format = null) {

        using StringReader reader = new(SerializeToJsonString(model, format));

        using JsonTextReader jsonReader = new(reader);
        jsonReader.DateParseHandling = DateParseHandling.None;

        return JObject.Load(jsonReader);

    }

    #endregion

    #region Protected methods

    /// <summary>
    /// Resolves the target format to use when serializing the specified block list <paramref name="model"/>.
    /// </summary>
    /// <param name="model">The block list model to serialize.</param>
    /// <param name="format">The requested format, or <see langword="null"/> to use the format of the model.</param>
    /// <returns>The resolved block list format.</returns>
    protected virtual UnusedMediaBlockListFormat ResolveFormat(UnusedMediaBlockListModel model, UnusedMediaBlockListFormat? format) {
        return (format ?? model.Format) == UnusedMediaBlockListFormat.Legacy
            ? UnusedMediaBlockListFormat.Legacy
            : UnusedMediaBlockListFormat.Modern;
    }

    /// <summary>
    /// Serializes the specified layout <paramref name="item"/> using the specified <paramref name="format"/>.
    /// </summary>
    /// <param name="item">The layout item to serialize.</param>
    /// <param name="format">The target block list format.</param>
    /// <returns>A JSON object representing the layout item.</returns>
    protected virtual JsonObject SerializeLayoutItem(UnusedMediaBlockListLayoutItem item, UnusedMediaBlockListFormat format) {

        if (format == UnusedMediaBlockListFormat.Legacy) {

            return new JsonObject {
                ["contentUdi"] = $"umb://element/{item.ContentKey:N}",
                ["settingsUdi"] = item.SettingsKey is { } settingsKey ? $"umb://element/{settingsKey:N}" : null
            };

        }

        return new JsonObject {
            ["contentUdi"] = null,
            ["settingsUdi"] = null,
            ["contentKey"] = item.ContentKey,
            ["settingsKey"] = item.SettingsKey
        };

    }

    /// <summary>
    /// Serializes the specified content or settings entry using the specified <paramref name="format"/>.
    /// </summary>
    /// <param name="content">The content or settings entry to serialize.</param>
    /// <param name="format">The target block list format.</param>
    /// <returns>A JSON object representing the content or settings entry.</returns>
    protected virtual JsonObject SerializeContentData(UnusedMediaBlockListContentData content, UnusedMediaBlockListFormat format) {

        JsonObject json = new() {
            ["contentTypeKey"] = content.ContentTypeKey
        };

        if (format == UnusedMediaBlockListFormat.Legacy) {

            json["udi"] = $"umb://element/{content.Key:N}";

            foreach (UnusedMediaBlockListProperty property in content.Properties) {

                if (property.Culture is not null || property.Segment is not null) {
                    throw new InvalidOperationException($"Property '{property.Alias}' has a culture or segment variant that cannot be represented in the legacy block list format.");
                }

                if (json.ContainsKey(property.Alias)) {
                    throw new InvalidOperationException($"Property '{property.Alias}' cannot be represented uniquely in the legacy block list format.");
                }

                json[property.Alias] = SerializePropertyValue(property.Value, format);

            }

        } else {

            json["key"] = content.Key;

            JsonArray values = [];

            foreach (UnusedMediaBlockListProperty property in content.Properties) {
                values.Add(SerializeProperty(property, format));
            }

            json["values"] = values;

        }

        return json;

    }

    /// <summary>
    /// Serializes the specified <paramref name="property"/> as an entry of the modern block list values array.
    /// </summary>
    /// <param name="property">The property to serialize.</param>
    /// <param name="format">The target block list format.</param>
    /// <returns>A JSON object representing the property.</returns>
    protected virtual JsonObject SerializeProperty(UnusedMediaBlockListProperty property, UnusedMediaBlockListFormat format) {

        return new JsonObject {
            ["editorAlias"] = property.EditorAlias,
            ["culture"] = property.Culture,
            ["segment"] = property.Segment,
            ["alias"] = property.Alias,
            ["value"] = SerializePropertyValue(property.Value, format)
        };

    }

    /// <summary>
    /// Serializes the specified property <paramref name="value"/> using the specified <paramref name="format"/>.
    /// </summary>
    /// <param name="value">The property value to serialize.</param>
    /// <param name="format">The target block list format.</param>
    /// <returns>A JSON node representing the property value, or <see langword="null"/> if the value is <see langword="null"/>.</returns>
    protected virtual JsonNode? SerializePropertyValue(object? value, UnusedMediaBlockListFormat format) {

        return value switch {

            // Nested block lists are represented as JSON encoded strings in the legacy format.
            UnusedMediaBlockListModel nested when format == UnusedMediaBlockListFormat.Legacy => JsonValue.Create(SerializeToJsonString(nested, format)),

            // Nested block lists are represented as JSON objects in the modern format.
            UnusedMediaBlockListModel nested => SerializeToJsonObject(nested, format),

            // Clone existing JSON nodes as a node cannot have multiple parents.
            JsonNode node => node.DeepClone(),

            // Support values originating from System.Text.Json.
            JsonElement element => JsonNode.Parse(element.GetRawText()),

            // Support values originating from Newtonsoft.Json.
            JToken token => JsonNode.Parse(token.ToString(Formatting.None)),

            null => null,

            // Serialize any other CLR value using System.Text.Json.
            _ => JsonSerializer.SerializeToNode(value)

        };

    }

    /// <summary>
    /// Serializes the exposure information of the specified block list <paramref name="model"/>.
    /// </summary>
    /// <param name="model">The block list model to serialize.</param>
    /// <returns>A JSON array representing the exposure information.</returns>
    protected virtual JsonArray SerializeExpose(UnusedMediaBlockListModel model) {

        if (model.JsonObject["expose"] is JsonArray expose) return (JsonArray) expose.DeepClone();

        JsonArray array = [];

        foreach (UnusedMediaBlockListContentData content in model.ContentData) {

            array.Add(new JsonObject {
                ["contentKey"] = content.Key,
                ["culture"] = null,
                ["segment"] = null
            });

        }

        return array;

    }

    #endregion

}