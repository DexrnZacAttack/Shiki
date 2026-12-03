using System.Text.Json;
using System.Text.Json.Nodes;
using Shiki.Common.Result;

namespace Shiki.FileSystem.Storage.Codec;

/// <summary>
/// (De)Serializes values in JSON
/// </summary>
/// <param name="defaultOptions">Default JSON options</param>
public class JsonStorageCodec(JsonSerializerOptions? defaultOptions = null) : IStorageFileCodec, IStorageCodecWithOptions<JsonSerializerOptions>, IStorageKeyValueNodeCodec
{
    /// <inheritdoc/>
    public string PrimaryFileExtension => "json";
    
    /// <inheritdoc/>
    public string ContentType => "application/json";

    /// <inheritdoc/>
    public async Task<Result<object?, Exception>> DeserializeAsync(Type type, Stream stream, CancellationToken ct = default) => await Result<object?, Exception>.FromWrappedAsync(async () => await JsonSerializer.DeserializeAsync(stream, type, defaultOptions, ct));
    /// <inheritdoc/>
    public async Task<Result<object?, Exception>> DeserializeAsync(Type type, Stream stream, JsonSerializerOptions options, CancellationToken ct = default) => await Result<object?, Exception>.FromWrappedAsync(async () => await JsonSerializer.DeserializeAsync(stream, type, options, ct));

    /// <inheritdoc/>
    public async Task<BooleanResult<Exception>> SerializeAsync(Type type, Stream stream, object? data,
                                                               CancellationToken ct = default)
    {
        try
        {
            await JsonSerializer.SerializeAsync(stream, data, type, defaultOptions, ct);
        }
        catch (Exception e)
        {
            return e;
        }
        
        return BooleanResult<Exception>.Successful;
    }

    /// <inheritdoc/>
    public async Task<BooleanResult<Exception>> SerializeAsync(Type type, Stream stream, object? data,
                                                               JsonSerializerOptions options,
                                                               CancellationToken ct = default)
    {
        try
        {
            await JsonSerializer.SerializeAsync(stream, data, type, options, ct);
        }
        catch (Exception e)
        {
            return e;
        }
        
        return BooleanResult<Exception>.Successful;
    }

    /// <inheritdoc/>
    public async Task<Result<JsonNode?, Exception>> DeserializeNodeAsync(Stream stream, CancellationToken ct = default) => await Result<JsonNode?,Exception>.FromWrappedAsync(async () => await JsonNode.ParseAsync(stream, cancellationToken: ct));

    /// <inheritdoc/>
    public async Task<BooleanResult<Exception>> SerializeNodeAsync(Stream stream, JsonNode? node,
                                                                   CancellationToken ct = default)
    {
        try
        {
            await JsonSerializer.SerializeAsync(stream, node, defaultOptions, ct);
        }
        catch (Exception e)
        {
            return e;
        }
        
        return BooleanResult<Exception>.Successful;
    }
}

/// <summary>
/// (De)Serializes values in JSON
/// </summary>
/// <param name="defaultOptions">Default JSON options</param>
/// <typeparam name="T">The type being serialized</typeparam>
public class JsonStorageCodec<T>(JsonSerializerOptions? defaultOptions = null) : JsonStorageCodec, IStorageCodecWithOptions<T, JsonSerializerOptions>, IStorageFileCodec<T>
{
    /// <inheritdoc/>
    public async Task<Result<T, Exception>> DeserializeAsync(Stream stream, CancellationToken ct = default) => await Result<T,Exception>.FromWrappedAsync(async () => await JsonSerializer.DeserializeAsync<T>(stream, defaultOptions, ct));

    /// <summary>
    /// Deserializes a value of given type from the given stream, providing the given JsonSerializerOptions to JsonSerializer
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="options">The JSON options</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>The deserialized value</returns>
    public async Task<Result<T, Exception>> DeserializeAsync(Stream stream, JsonSerializerOptions options, CancellationToken ct = default) => await Result<T,Exception>.FromWrappedAsync(async () => await JsonSerializer.DeserializeAsync<T>(stream, options, ct));

    /// <inheritdoc/>
    public async Task<BooleanResult<Exception>> SerializeAsync(Stream stream, T data, CancellationToken ct = default)
    {
        try
        {
            await JsonSerializer.SerializeAsync(stream, data, defaultOptions, ct);
        }
        catch (Exception e)
        {
            return e;
        }

        return BooleanResult<Exception>.Successful;
    }

    /// <summary>
    /// Serializes the given value into the given stream, providing the given JsonSerializerOptions to JsonSerializer
    /// </summary>
    /// <param name="stream">The stream</param>
    /// <param name="data">The value to serialize</param>
    /// <param name="options">The JSON options</param>
    /// <param name="ct">Cancellation token</param>
    public async Task<BooleanResult<Exception>> SerializeAsync(Stream stream, T data, JsonSerializerOptions options,
                                                               CancellationToken ct = default)
    {
        try
        {
            await JsonSerializer.SerializeAsync(stream, data, options, ct);
        }
        catch (Exception e)
        {
            return e;
        }

        return BooleanResult<Exception>.Successful;
    }
}