using System.Globalization;
using StackExchange.Redis;

namespace Aml.Api.Services;

public record VelocitySummary(int TxCountLast5Min, decimal TotalAmountLast5Min, bool HighVelocityFlag);

public class RedisVelocityService
{
    private readonly IDatabase _db;

    public RedisVelocityService(IConnectionMultiplexer redis)
    {
        _db = redis.GetDatabase();
    }

    public async Task<VelocitySummary> RecordAndEvaluateAsync(string accountId, Guid txId, decimal amount)
    {
        var key = $"aml:velocity:{accountId}";
        var nowUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var windowStartUnix = nowUnix - 300; // 5-minute sliding window

        // 1. Remove entries older than 5 minutes
        await _db.SortedSetRemoveRangeByScoreAsync(key, double.NegativeInfinity, windowStartUnix);

        // 2. Add current transaction (member = "txId:amount", score = timestamp)
        var member = $"{txId}:{amount.ToString(CultureInfo.InvariantCulture)}";
        await _db.SortedSetAddAsync(key, member, nowUnix);

        // 3. Set key expiry so idle accounts clean themselves up automatically
        await _db.KeyExpireAsync(key, TimeSpan.FromMinutes(10));

        // 4. Read all entries currently inside the 5-minute window
        var entries = await _db.SortedSetRangeByScoreAsync(key, windowStartUnix, double.PositiveInfinity);

        int count = entries.Length;
        decimal total = 0m;

        foreach (var entry in entries)
        {
            var parts = entry.ToString().Split(':');
            if (parts.Length == 2 && decimal.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedAmt))
            {
                total += parsedAmt;
            }
        }

        // Example AML velocity threshold: >= 3 transactions or >= 10,000 in 5 minutes
        bool highVelocity = count >= 3 || total >= 10000m;

        return new VelocitySummary(count, total, highVelocity);
    }
}