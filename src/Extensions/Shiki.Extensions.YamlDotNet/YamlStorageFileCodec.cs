using System.Text;
using System.Text.Json.Nodes;
using Shiki.Common.Result;
using Shiki.FileSystem.Storage.Codec;
using Yaml2JsonNode;
using YamlDotNet.RepresentationModel;
using YamlDotNet.Serialization;

namespace Shiki.Extensions.YamlDotNet;

/// <summary>
/// Storage codec for the YAML file format
/// </summary>
public class YamlStorageCodec(ISerializer serializer, IDeserializer deserializer) : IStorageFileCodec, IStorageKeyValueNodeCodec
{
    /// <inheritdoc/>
    public string PrimaryFileExtension => "yml";

    /// <inheritdoc/>
    public IReadOnlySet<string> FileExtensions => new HashSet<string>(StringComparer.OrdinalIgnoreCase) { PrimaryFileExtension, "yaml" };

    /// <inheritdoc/>
    public string ContentType => "application/yaml";
    
    public YamlStorageCodec() : this(new SerializerBuilder().Build(), new DeserializerBuilder().Build())
    {
    }

    /// <inheritdoc/>
    public Task<Result<object?, Exception>> DeserializeAsync(Type type, Stream stream, CancellationToken ct = default)
    => Task.FromResult(Result<object?, Exception>.FromWrapped(() =>
    {
        using StreamReader reader = new(stream, Encoding.UTF8, leaveOpen: true);
        return deserializer.Deserialize(reader, type);
    }));

    /// <inheritdoc/>
    public async Task<BooleanResult<Exception>> SerializeAsync(Type type, Stream stream, object? data,
                                                               CancellationToken ct = default)
    {
        try
        {
            await using StreamWriter writer = new(stream, Encoding.UTF8, leaveOpen: true);

            await writer.FlushAsync(ct);
            serializer.Serialize(writer, data, type);
            await writer.FlushAsync(ct);
        }
        catch (Exception e)
        {
            return e;
        }
        
        return BooleanResult<Exception>.Successful;
    }

    /// <inheritdoc/>
    public Task<Result<JsonNode?, Exception>> DeserializeNodeAsync(Stream stream, CancellationToken ct = default)
        => Task.FromResult(Result<JsonNode?, Exception>.FromWrapped(() =>
        {
            using StreamReader reader = new(stream, Encoding.UTF8, leaveOpen: true);
            YamlStream yamlStream = []; //ienumerable "stream" </3
            yamlStream.Load(reader);

            return yamlStream.Documents.Count > 0 ? yamlStream.Documents[0].ToJsonNode() : null;
        }));

    /// <inheritdoc/>
    public async Task<BooleanResult<Exception>> SerializeNodeAsync(Stream stream, JsonNode? node, CancellationToken ct = default)
    {
        YamlNode yamlNode = node?.ToYamlNode() ?? new YamlScalarNode(string.Empty); 
        YamlDocument doc = new(yamlNode);
        YamlStream yamlStream = new(doc);
        
        await using StreamWriter writer = new(stream, Encoding.UTF8, leaveOpen: true);
        yamlStream.Save(writer, assignAnchors: false);
        await writer.FlushAsync(ct);
        
        return BooleanResult<Exception>.Successful;
    }
}

/// <summary>
/// Storage codec for the YAML file format
/// </summary>
/// <typeparam name="T">The type being serialized</typeparam>
public class YamlStorageCodec<T>(ISerializer serializer, IDeserializer deserializer)
    : YamlStorageCodec(serializer, deserializer), IStorageFileCodec<T>
{
    public YamlStorageCodec() : this(new SerializerBuilder().Build(), new DeserializerBuilder().Build())
    {
    }

    /// <inheritdoc/>
    public Task<Result<T, Exception>> DeserializeAsync(Stream stream, CancellationToken ct = default)
    {
        try
        {
            using StreamReader reader = new(stream, Encoding.UTF8, leaveOpen: true);
            return Task.FromResult<Result<T, Exception>>(deserializer.Deserialize<T>(reader));
        }
        catch (Exception e)
        {
            return Task.FromResult<Result<T, Exception>>(e);
        }
    }

    /// <inheritdoc/>
    public async Task<BooleanResult<Exception>> SerializeAsync(Stream stream, T data, CancellationToken ct = default)
    {
        try
        {
            await using StreamWriter writer = new(stream, Encoding.UTF8, leaveOpen: true);

            await writer.FlushAsync(ct);
            serializer.Serialize(writer, data);
            await writer.FlushAsync(ct);

            return BooleanResult<Exception>.Successful;
        }
        catch (Exception e)
        {
            return e;
        }
    }
}