using System.Text.Json.Nodes;
using Shiki.Common.Result;

namespace Shiki.FileSystem.Storage.Codec;

/// <summary>
/// Serializer for files, enforcing a file extension
///
/// This allows multiple serialization methods to coexist and use their own file extension when saving
/// </summary>
public interface IStorageFileCodec : IStorageCodec
{
    /// <summary>
    /// The primary file extension for this codec
    /// </summary>
    string PrimaryFileExtension { get; }
    
    /// <summary>
    /// MIME content type
    /// </summary>
    string ContentType { get; }
    
    /// <summary>
    /// All applicable file extensions for this codec
    /// </summary>
    IReadOnlySet<string> FileExtensions => new HashSet<string>(StringComparer.OrdinalIgnoreCase) { PrimaryFileExtension };
    
    /// <summary>
    /// The file extension search glob for this codec
    /// </summary>
    public string FileExtensionGlob => FileExtensions.Count switch
    {
        0 => "*",
        1 => $"*.{FileExtensions.First().TrimStart('.')}",
        _ => $"*.{{{string.Join(",", FileExtensions.Select(e => e.TrimStart('.')))}}}"
    };
    
    /// <summary>
    /// A list of file extension search patterns for this codec
    /// </summary>
    public IEnumerable<string> FileExtensionPatterns => FileExtensions.Count != 0
                                                            ? FileExtensions.Select(e => $"*.{e.TrimStart('.')}")
                                                            : ["*"];
}

/// <summary>
/// codec for files, enforcing a file extension
///
/// This allows multiple serialization methods to coexist and use their own file extension when saving
/// </summary>
/// <typeparam name="T">The type being serialized</typeparam>
public interface IStorageFileCodec<T> : IStorageFileCodec, IStorageCodec<T>;

/// <summary>
/// Storage type codec
/// </summary>
public interface IStorageCodec
{
    /// <summary>
    /// Deserializes a value of given type from the given stream
    /// </summary>
    /// <param name="type">The type to deserialize</param>
    /// <param name="stream">The stream</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>The deserialized value</returns>
    Task<Result<object?, Exception>> DeserializeAsync(Type type, Stream stream, CancellationToken ct = default);
    
    /// <summary>
    /// Serializes the given value into the given stream
    /// </summary>
    /// <param name="type">The type to serialize</param>
    /// <param name="stream">The stream</param>
    /// <param name="data">The value to serialize</param>
    /// <param name="ct">Cancellation token</param>
    Task<BooleanResult<Exception>> SerializeAsync(Type type, Stream stream, object? data, CancellationToken ct = default);
}

/// <summary>
/// Storage codec supporting an options type
/// </summary>
/// <typeparam name="TOptions">The options type</typeparam>
public interface IStorageCodecWithOptions<in TOptions> : IStorageCodec
{
    /// <summary>
    /// Deserializes a value of given type from the given stream
    /// </summary>
    /// <param name="type">The type to deserialize</param>
    /// <param name="stream">The stream</param>
    /// <param name="options">The options</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>The deserialized value</returns>
    Task<Result<object?, Exception>> DeserializeAsync(Type type, Stream stream, TOptions options, CancellationToken ct = default);

    /// <summary>
    /// Serializes the given value into the given stream
    /// </summary>
    /// <param name="type">The type to serialize</param>
    /// <param name="stream">The stream</param>
    /// <param name="data">The value to serialize</param>
    /// <param name="options">The options</param>
    /// <param name="ct">Cancellation token</param>
    Task<BooleanResult<Exception>> SerializeAsync(Type type, Stream stream, object? data, TOptions options, CancellationToken ct = default);
} 


/// <summary>
/// Storage type codec
/// </summary>
/// <typeparam name="T">The type being serialized</typeparam>
public interface IStorageCodec<T> : IStorageCodec
{
    /// <inheritdoc/>
    async Task<BooleanResult<Exception>> IStorageCodec.SerializeAsync(Type type, Stream stream, object? data, CancellationToken ct) => data is T t ? await SerializeAsync(stream, t, ct) : new InvalidCastException(nameof(data));

    /// <inheritdoc/>
    async Task<Result<object?, Exception>> IStorageCodec.DeserializeAsync(Type type, Stream stream, CancellationToken ct) => type.IsAssignableFrom(typeof(T)) ? await DeserializeAsync(type, stream, ct) : new InvalidCastException(nameof(type));

    /// <summary>
    /// Deserializes a value of given type from the given stream
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>The deserialized value</returns>
    Task<Result<T, Exception>> DeserializeAsync(Stream stream, CancellationToken ct = default);
    
    /// <summary>
    /// Serializes the given value into the given stream
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="data">The value to serialize</param>
    /// <param name="ct">Cancellation token</param>
    Task<BooleanResult<Exception>> SerializeAsync(Stream stream, T data, CancellationToken ct = default);
}

/// <summary>
/// Storage codec supporting an options type
/// </summary>
/// <typeparam name="TOptions">The options type</typeparam>
/// <typeparam name="T">The type being serialized</typeparam>
public interface IStorageCodecWithOptions<T, in TOptions> : IStorageCodec<T>
{
    /// <summary>
    /// Deserializes a value of given type from the given stream
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="options">The options</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>The deserialized value</returns>
    Task<Result<T, Exception>> DeserializeAsync(Stream stream, TOptions options, CancellationToken ct = default);

    /// <summary>
    /// Serializes the given value into the given stream
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="data">The value to serialize</param>
    /// <param name="options">The options</param>
    /// <param name="ct">Cancellation token</param>
    Task<BooleanResult<Exception>> SerializeAsync(Stream stream, T data, TOptions options, CancellationToken ct = default);
} 

/// <summary>
/// Storage codec supporting serialization of a node tree
/// </summary>
public interface IStorageKeyValueNodeCodec : IStorageCodec<JsonNode?>
{
    /// <summary>
    /// Deserializes a node from the given stream
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>The deserialized node</returns>
    Task<Result<JsonNode?, Exception>> DeserializeNodeAsync(Stream stream, CancellationToken ct = default);
    /// <summary>
    /// Serializes the given node into the given stream
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="node">The node to serialize</param>
    /// <param name="ct">Cancellation token</param>
    Task<BooleanResult<Exception>> SerializeNodeAsync(Stream stream, JsonNode? node, CancellationToken ct = default);

    /// <inheritdoc/>
    Task<Result<JsonNode?, Exception>> IStorageCodec<JsonNode?>.DeserializeAsync(Stream stream, CancellationToken ct) =>
        DeserializeNodeAsync(stream, ct);

    /// <inheritdoc/>
    Task<BooleanResult<Exception>> IStorageCodec<JsonNode?>.SerializeAsync(Stream stream, JsonNode? data, CancellationToken ct) =>
        SerializeNodeAsync(stream, data, ct);
}