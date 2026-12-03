using Shiki.Common.Result;

namespace Shiki.FileSystem.Storage.Codec;

public sealed class StorageCodecAdapter<T>(IStorageFileCodec inner) : IStorageFileCodec<T>
{
    /// <inheritdoc/>
    public string PrimaryFileExtension => inner.PrimaryFileExtension;
    /// <inheritdoc/>
    public IReadOnlySet<string> FileExtensions => inner.FileExtensions;
    /// <inheritdoc/>
    public string ContentType => inner.ContentType;

    /// <inheritdoc/>
    public async Task<Result<T, Exception>> DeserializeAsync(Stream stream, CancellationToken ct = default)
    {
        var res = await inner.DeserializeAsync(typeof(T), stream, ct);
        if (res.HasValue)
        {
            if (res.Value is not T t)
                return new InvalidCastException("Failed to cast to " + typeof(T).Name);
            
            return t;
        }

        return res.Error;
    }

    /// <inheritdoc/>
    public Task<BooleanResult<Exception>> SerializeAsync(Stream stream, T data, CancellationToken ct = default) =>
        inner.SerializeAsync(typeof(T), stream, data, ct);
}