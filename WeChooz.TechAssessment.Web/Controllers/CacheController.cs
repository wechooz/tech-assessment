using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace WeChooz.TechAssessment.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CacheController : ControllerBase
{
    private readonly IConnectionMultiplexer _redis;

    public CacheController(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    [HttpGet("keys")]
    public async Task<IActionResult> GetCacheKeys()
    {
        try
        {
            var server = _redis.GetServer(_redis.GetEndPoints().First());
            var keys = server.Keys(pattern: "*").ToList();

            var result = new
            {
                TotalKeys = keys.Count,
                Keys = keys.Select(k => k.ToString()).ToList()
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error accessing Redis: {ex.Message}");
        }
    }

    [HttpGet("key/{*keyName}")]
    public async Task<IActionResult> GetCacheValue(string keyName)
    {
        try
        {
            var db = _redis.GetDatabase();
            var value = await db.StringGetAsync(keyName);
            var ttl = await db.KeyTimeToLiveAsync(keyName);

            if (!value.HasValue)
            {
                return NotFound($"Key '{keyName}' not found");
            }

            var result = new
            {
                Key = keyName,
                Value = value.ToString(),
                TTL = ttl?.TotalSeconds ?? -1,
                Length = value.ToString().Length
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest($"Error accessing Redis key: {ex.Message}");
        }
    }
}