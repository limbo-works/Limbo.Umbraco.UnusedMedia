using System.Diagnostics.CodeAnalysis;
using Skybrud.Essentials.Strings;

namespace Limbo.Umbraco.UnusedMedia.Models.BlockList;

/// <summary>
/// Class representing a property value of a block list content or settings entry.
/// </summary>
public class UnusedMediaBlockListProperty {

    /// <summary>
    /// Gets the alias of the property editor, or <see langword="null"/> if not specified.
    /// </summary>
    public string? EditorAlias { get; }

    /// <summary>
    /// Gets the culture of the property value, or <see langword="null"/> if the value is culture invariant.
    /// </summary>
    public string? Culture { get; }

    /// <summary>
    /// Gets the segment of the property value, or <see langword="null"/> if the value is segment invariant.
    /// </summary>
    public string? Segment { get; }

    /// <summary>
    /// Gets the alias of the property.
    /// </summary>
    public string Alias { get; }

    /// <summary>
    /// Gets the value of the property.
    /// </summary>
    public object? Value { get; }

    #region Constructors

    /// <summary>
    /// Initializes a new instance with the specified <paramref name="alias"/> and <paramref name="value"/>.
    /// </summary>
    /// <param name="alias">The alias of the property.</param>
    /// <param name="value">The value of the property.</param>
    public UnusedMediaBlockListProperty(string alias, object? value)
        : this(null, null, null, alias, value) { }

    /// <summary>
    /// Initializes a new instance with the specified property information.
    /// </summary>
    /// <param name="editorAlias">The alias of the property editor.</param>
    /// <param name="culture">The culture of the property value.</param>
    /// <param name="segment">The segment of the property value.</param>
    /// <param name="alias">The alias of the property.</param>
    /// <param name="value">The value of the property.</param>
    public UnusedMediaBlockListProperty(string? editorAlias, string? culture, string? segment, string alias, object? value) {
        EditorAlias = editorAlias;
        Culture = culture;
        Segment = segment;
        Alias = alias;
        Value = value;
    }

    #endregion

    #region Member methods

    /// <summary>
    /// Returns the property value as a boolean. If the value cannot be parsed as a boolean, this method returns <see langword="false"/>.
    /// </summary>
    /// <returns>The boolean value if successful; otherwise, <see langword="false"/>.</returns>
    public bool GetBoolean() {
        return Value is true || StringUtils.ParseBoolean(Value?.ToString());
    }

    /// <summary>
    /// Returns the property value as a string, or <see langword="null"/> if the property has no value.
    /// </summary>
    /// <returns>A string value if successful; otherwise, <see langword="null"/>.</returns>
    public string? GetString() {
        return Value?.ToString();
    }

    /// <summary>
    /// Attempts to get the property value as a boolean.
    /// </summary>
    /// <param name="result">When this method returns, holds the boolean value if successful; otherwise, <see langword="false"/>.</param>
    /// <returns><see langword="true"/> if successful; otherwise, <see langword="false"/>.</returns>
    public bool TryGetBoolean(out bool result) {
        if (Value is bool b) {
            result = b;
            return true;
        }
        return StringUtils.TryParseBoolean(Value?.ToString(), out result);
    }

    /// <summary>
    /// Attempts to get the property value as a string.
    /// </summary>
    /// <param name="result">When this method returns, holds the string value if successful; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if successful; otherwise, <see langword="false"/>.</returns>
    public bool TryGetString([NotNullWhen(true)] out string? result) {
        result = GetString();
        return result is not null;
    }

    #endregion

}