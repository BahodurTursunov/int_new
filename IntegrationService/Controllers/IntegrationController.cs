using IntegrationService.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace IntegrationService.Controllers;

[ApiController]
[Route("Integration/odata/Integration/")]
public class IntegrationController : ControllerBase
{
    private readonly IIntegrationService _integrationService;
    private readonly ILogger<IntegrationController> _logger;

    public IntegrationController(
        IIntegrationService integrationService,
        ILogger<IntegrationController> logger)
    {
        _integrationService = integrationService;
        _logger = logger;
    }

    [HttpPost("ProcessResponseFromIS")]
    [Consumes("application/xml", "text/xml")] // Указываем, что ждем XML
    public async Task<IActionResult> ProcessResponseFromIS()
    {
        try
        {
            string xmlContent;

            // Считываем сырое тело запроса (Raw XML)
            using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
            {
                xmlContent = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrWhiteSpace(xmlContent))
            {
                _logger.LogWarning("Received empty request body.");
                return BadRequest("Invalid request: XML body is empty.");
            }

            _logger.LogInformation("Received XML request. Length: {Length}", xmlContent.Length);

            // Передаем XML строку в сервис для сохранения
            // Декодирование Base64 больше не нужно, так как мы получаем XML напрямую
            await _integrationService.AcceptBusResponseAsync(xmlContent);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing XML request");
            return StatusCode(500, "Internal server error");
        }
    }
}