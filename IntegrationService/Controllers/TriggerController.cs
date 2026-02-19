using IntegrationService.Services;
using Microsoft.AspNetCore.Mvc;

namespace IntegrationService.Controllers;

[ApiController]
[Route("api/trigger")]
public class TriggerController : ControllerBase
{
    private readonly IBusSenderService _senderService;

    public TriggerController(IBusSenderService senderService)
    {
        _senderService = senderService;
    }

    // Пример тела запроса: [12345, 67890, 55555]
    [HttpPost("contracts")]
    public IActionResult TriggerContracts([FromBody] long[] ids)
    {
        if (ids == null || ids.Length == 0)
            return BadRequest("List of IDs is empty.");

        // Запускаем в фоне ("Fire and forget")
        Task.Run(() => _senderService.SendContractsAsync(ids));

        return Accepted(new { Message = $"Started processing {ids.Length} contracts in background." });
    }

    // Пример тела запроса: [111, 222, 333]
    [HttpPost("counterparties")]
    public IActionResult TriggerCounterparties([FromBody] long[] ids)
    {
        if (ids == null || ids.Length == 0)
            return BadRequest("List of IDs is empty.");

        // Запускаем в фоне
        Task.Run(() => _senderService.SendCounterpartiesAsync(ids));

        return Accepted(new { Message = $"Started processing {ids.Length} counterparties in background." });
    }
}