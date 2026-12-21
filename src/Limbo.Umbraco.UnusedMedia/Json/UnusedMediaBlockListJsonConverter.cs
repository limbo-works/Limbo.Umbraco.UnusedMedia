using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Limbo.Umbraco.UnusedMedia.BlockList;
using Limbo.Umbraco.UnusedMedia.Models.BlockList;

namespace Limbo.Umbraco.UnusedMedia.Json;

/// <summary>
/// JSON converter for instances of <see cref="UnusedMediaBlockListModel"/>.
/// Supports both the legacy and modern block list formats.
/// </summary>
public class UnusedMediaBlockListJsonConverter : JsonConverter<UnusedMediaBlockListModel> {

    private readonly UnusedMediaBlockListParser _parser;
    private readonly UnusedMediaBlockListSerializer _serializer;

    #region Constructors

    /// <summary>
    /// Initializes a new instance using the default block list parser and serializer.
    /// </summary>
    public UnusedMediaBlockListJsonConverter() : this(new UnusedMediaBlockListParser(), new UnusedMediaBlockListSerializer()) { }

    /// <summary>
    /// Initializes a new instance using the specified parser and serializer.
    /// </summary>
    /// <param name="parser">The block list parser.</param>
    /// <param name="serializer">The block list serializer.</param>
    public UnusedMediaBlockListJsonConverter(UnusedMediaBlockListParser parser, UnusedMediaBlockListSerializer serializer) {
        _parser = parser;
        _serializer = serializer;
    }

    #endregion

    #region Member methods

    /// <inheritdoc />
    public override UnusedMediaBlockListModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {

        JsonObject json = JsonNode.Parse(ref reader) as JsonObject ?? throw new JsonException("Expected a JSON object representing a block list value.");

        return _parser.ParseBlockList(json);

    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, UnusedMediaBlockListModel value, JsonSerializerOptions options) {

        JsonObject json = _serializer.SerializeToJsonObject(value);

        json.WriteTo(writer, options);

    }

    #endregion

}