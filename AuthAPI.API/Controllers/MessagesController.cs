using Microsoft.AspNetCore.Mvc;
using rabbitmq.service;

namespace AuthAPI.API.Controllers;

[ApiController]
[Route("messages")]
public class MessagesController : ControllerBase
{
    private readonly RabbitMqBus _bus;
    public MessagesController(RabbitMqBus bus) => _bus = bus;

    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] object payload, CancellationToken ct)
    {
        await _bus.PublishAsync("orders.created", payload, ct: ct);
        return Ok(new { published = true });
    }
}
