
using System.Buffers;
using System.Text.Json;
using MassTransit.Internals.Caching;
using Microsoft.Extensions.Caching.Distributed;
using Test.Common.Application.Caching;

namespace Test.Common.Infrastructure.Caching;

public class CacheService(IDistributedCache cache) : ICacheService
{
    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        byte[]? bytes = await cache.GetAsync(key, cancellationToken);
        return bytes is null ? default : Deserialize<T>(bytes);
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await cache.RemoveAsync(key, cancellationToken);
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        byte[] bytes = Serialize(value);
        await cache.SetAsync(key, bytes, CacheOptions.Create(expiration), cancellationToken);
    }
    private static T? Deserialize<T>(byte[] bytes)
    {
        return System.Text.Json.JsonSerializer.Deserialize<T>(bytes);
    }
    private static byte[] Serialize<T>(T value)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using var writer = new Utf8JsonWriter(buffer);
        JsonSerializer.Serialize(writer, value);
        return buffer.WrittenSpan.ToArray();
    }

}

