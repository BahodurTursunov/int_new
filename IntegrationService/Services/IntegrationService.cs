using IntegrationService.Helpers;

namespace IntegrationService.Services;

public class IntegrationService : IIntegrationService
{
    private readonly ILogger<IntegrationService> _logger;
    private readonly string _baseSavePath = "@C:\\Users\\umaru\\.gemini\\antigravity\\scratch\\IntegrationService";

    public IntegrationService(ILogger<IntegrationService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _baseSavePath = configuration.GetValue<string>("XmlSavePath") ?? "ReceivedData";
    }

    public async Task AcceptBusResponseAsync(string xmlContent)
    {
        if (string.IsNullOrWhiteSpace(xmlContent))
        {
            _logger.LogWarning("Received empty or whitespace-only content. Skipping save.");
            return;
        }

        try
        {
            // If it's a contract (contains <Document>), save to aggregated file
            if (xmlContent.Contains("<Document>"))
            {
                var contractsPath = Path.Combine(_baseSavePath, "contracts");
                _logger.LogInformation("Saving contract data to {Path}/contracts.xml", contractsPath);
                
                await XmlHelper.AppendElementToFileAsync(xmlContent, "Document", contractsPath, "contracts.xml");
                
                _logger.LogInformation("Successfully appended document to contracts.xml");
            }
            // If it's a counterparty (contains <Counterparty>), save to aggregated file
            else if (xmlContent.Contains("<Counterparty>"))
            {
                var counterpartiesPath = Path.Combine(_baseSavePath, "counterparties");
                _logger.LogInformation("Saving counterparty data to {Path}/counterparties.xml", counterpartiesPath);
                
                // Save children of <Counterparty> (Company/Person) into a single <Counterparty> root
                await XmlHelper.AppendChildrenToFileAsync(xmlContent, "Counterparty", counterpartiesPath, "counterparties.xml", "Counterparty");
                
                _logger.LogInformation("Successfully appended counterparty data to counterparties.xml");
            }
            else
            {
                // For other data, keep saving as individual raw files
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var guid = Guid.NewGuid().ToString("N").Substring(0, 6);
                var filename = $"BusMessage_{timestamp}_{guid}.xml";
                var path = Path.Combine(_baseSavePath, "Raw");

                _logger.LogInformation("Saving raw content to {Path} as {Filename}", path, filename);

                await XmlHelper.SaveStringToFileAsync(xmlContent, path, filename);

                _logger.LogInformation("Successfully saved raw content: {Filename}", filename);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving bus response");
            throw;
        }
    }
}
