using Comments.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

[ApiController]
[Route("[controller]")]
public class CaptchaController : ControllerBase
{
    private readonly CaptchaService _captcha;
    private readonly IMemoryCache _cache;

    public CaptchaController(
        CaptchaService captcha,
        IMemoryCache cache)
    {
        _captcha = captcha;
        _cache = cache;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var captcha = _captcha.Generate();

        string id = Guid.NewGuid().ToString();

        _cache.Set(
            "captcha_" + id,
            captcha.Code,
            TimeSpan.FromMinutes(3));

        Response.Headers["Cache-Control"] = "no-store";

        return Ok(new
        {
            id,
            image = Convert.ToBase64String(captcha.Image)
        });
    }

    [HttpPost]
    public IActionResult Verify([FromBody] VerifyRequest request)
    {
        string key = "captcha_" + request.Id;

        if (!_cache.TryGetValue(key, out string? correctCode))
            return BadRequest("CAPTCHA истекла");

        _cache.Remove(key);

        bool valid = string.Equals(
            correctCode,
            request.Code?.Trim(),
            StringComparison.OrdinalIgnoreCase);

        return valid
            ? Ok(new { success = true })
            : BadRequest(new { success = false });
    }
}

public class VerifyRequest
{
    public string Id { get; set; } = "";
    public string Code { get; set; } = "";
}