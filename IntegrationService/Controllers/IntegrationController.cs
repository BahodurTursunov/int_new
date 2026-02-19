using IntegrationService.Services;
using Microsoft.AspNetCore.Mvc;

namespace IntegrationService.Controllers;

[ApiController]
[Route("Migration")]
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

    public class IntegrationRequest
    {
        public string XmlData { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> ProcessResponseFromIS([FromBody] IntegrationRequest request)
    {
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.XmlData))
            {
                return BadRequest("Invalid request: xmlData is missing or empty.");
            }

            _logger.LogInformation("Received JSON request. xmlData length: {Length}", request.XmlData.Length);

            // Decode Base64 XML
            string decodedXml;
            try
            {
                var base64Bytes = Convert.FromBase64String(request.XmlData);
                decodedXml = System.Text.Encoding.UTF8.GetString(base64Bytes);
                _logger.LogInformation("Successfully decoded Base64 XML. Length: {Length}", decodedXml.Length);
            }
            catch (FormatException)
            {
                return BadRequest("Invalid Base64 string in xmlData.");
            }

            // Forward decoded XML to service for processing and saving
            await _integrationService.AcceptBusResponseAsync(decodedXml);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing request");
            return StatusCode(500, "Internal server error");
        }
    }
}