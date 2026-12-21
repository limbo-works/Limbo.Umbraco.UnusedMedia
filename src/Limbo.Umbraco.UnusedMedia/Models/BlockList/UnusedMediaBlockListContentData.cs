using System.Diagnostics.CodeAnalysis;

namespace Limbo.Umbraco.UnusedMedia.Models.BlockList;

/// <summary>
/// Class representing a single entry of the <c>contentData</c> or <c>settingsData</c> array of a block list value.
/// </summary>
public class UnusedMediaBlockListContentData {

    /// <summary>
    /// Gets the key of the element type of this entry.
    /// </summary>
    public Guid ContentTypeKey { get; }

    /// <summary>
    /// Gets or sets the key of this entry.
    /// </summary>
    public Guid Key { get; set; }

    /// <summary>
    /// Gets the property values of this entry, including any culture or segment variants.
    /// </summary>
    public IReadOnlyList<UnusedMediaBlockListProperty> Properties { get; }

    #region Constructors

    /// <summary>
    /// Initializes a new instance with the specified content type key, key and properties.
    /// </summary>
    /// <param name="contentTypeKey">The key of the element type.</param>
    /// <param name="key">The key of the entry.</param>
    /// <param name="properties">The property values of the entry.</param>
    public UnusedMediaBlockListContentData(Guid contentTypeKey, Guid key, IReadOnlyList<UnusedMediaBlockListProperty> properties) {
        ContentTypeKey = contentTypeKey;
        Key = key;
        Properties = properties;
    }

    #endregion

    #region Member methods

    /// <summary>
    /// Returns the property with the specified alias, culture and segment.
    /// </summary>
    /// <param name="propertyAlias">The alias of the property.</param>
    /// <param name="culture">The culture of the property value.</param>
    /// <param name="segment">The segment of the property value.</param>
    /// <returns>An instance of <see cref="UnusedMediaBlockListProperty"/> if found; otherwise, <see langword="null"/>.</returns>
    public UnusedMediaBlockListProperty? GetProperty(string propertyAlias, string? culture = null, string? segment = null) {
        return Properties.FirstOrDefault(x => x.Alias == propertyAlias && x.Culture == culture && x.Segment == segment);
    }

    /// <summary>
    /// Returns all property values with the specified alias, regardless of their culture or segment.
    /// </summary>
    /// <param name="propertyAlias">The alias of the property.</param>
    /// <returns>A collection of matching property values.</returns>
    public IEnumerable<UnusedMediaBlockListProperty> GetProperties(string propertyAlias) {
        return Properties.Where(x => x.Alias == propertyAlias);
    }

    /// <summary>
    /// Attempts to get the property with the specified alias, culture and segment.
    /// </summary>
    /// <param name="propertyAlias">The alias of the property.</param>
    /// <param name="result">When this method returns, holds the matching property if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="culture">The culture of the property value.</param>
    /// <param name="segment">The segment of the property value.</param>
    /// <returns><see langword="true"/> if successful; otherwise, <see langword="false"/>.</returns>
    public bool TryGetProperty(string propertyAlias, [NotNullWhen(true)] out UnusedMediaBlockListProperty? result, string? culture = null, string? segment = null) {
        result = GetProperty(propertyAlias, culture, segment);
        return result is not null;
    }

    /// <summary>
    /// Returns the property editor alias of the specified property.
    /// </summary>
    /// <param name="propertyAlias">The alias of the property.</param>
    /// <param name="culture">The culture of the property value.</param>
    /// <param name="segment">The segment of the property value.</param>
    /// <returns>The property editor alias if successful; otherwise, <see langword="null"/>.</returns>
    public string? GetEditorAlias(string propertyAlias, string? culture = null, string? segment = null) {
        return GetProperty(propertyAlias, culture, segment)?.EditorAlias;
    }

    /// <summary>
    /// Returns the value of the specified property as a boolean.
    /// </summary>
    /// <param name="propertyAlias">The alias of the property.</param>
    /// <param name="culture">The culture of the property value.</param>
    /// <param name="segment">The segment of the property value.</param>
    /// <returns>The boolean value if successful; otherwise, <see langword="false"/>.</returns>
    public bool GetBoolean(string propertyAlias, string? culture = null, string? segment = null) {
        return GetProperty(propertyAlias, culture, segment)?.GetBoolean() ?? false;
    }

    /// <summary>
    /// Returns the value of the specified property as a string.
    /// </summary>
    /// <param name="propertyAlias">The alias of the property.</param>
    /// <param name="culture">The culture of the property value.</param>
    /// <param name="segment">The segment of the property value.</param>
    /// <returns>A string value if successful; otherwise, <see langword="null"/>.</returns>
    public string? GetString(string propertyAlias, string? culture = null, string? segment = null) {
        return GetProperty(propertyAlias, culture, segment)?.GetString();
    }

    /// <summary>
    /// Attempts to get the value of the specified property as a boolean.
    /// </summary>
    /// <param name="propertyAlias">The alias of the property.</param>
    /// <param name="result">When this method returns, holds the boolean value if successful; otherwise, <see langword="false"/>.</param>
    /// <param name="culture">The culture of the property value.</param>
    /// <param name="segment">The segment of the property value.</param>
    /// <returns><see langword="true"/> if successful; otherwise, <see langword="false"/>.</returns>
    public bool TryGetBoolean(string propertyAlias, out bool result, string? culture = null, string? segment = null) {
        result = false;
        return TryGetProperty(propertyAlias, out UnusedMediaBlockListProperty? property, culture, segment) && property.TryGetBoolean(out result);
    }

    /// <summary>
    /// Attempts to get the value of the specified property as a string.
    /// </summary>
    /// <param name="propertyAlias">The alias of the property.</param>
    /// <param name="result">When this method returns, holds the string value if successful; otherwise, <see langword="null"/>.</param>
    /// <param name="culture">The culture of the property value.</param>
    /// <param name="segment">The segment of the property value.</param>
    /// <returns><see langword="true"/> if successful; otherwise, <see langword="false"/>.</returns>
    public bool TryGetString(string propertyAlias, [NotNullWhen(true)] out string? result, string? culture = null, string? segment = null) {
        result = GetString(propertyAlias, culture, segment);
        return result is not null;
    }

    #endregion

}