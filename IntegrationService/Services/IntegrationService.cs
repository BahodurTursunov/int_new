using IntegrationService.Helpers;

namespace IntegrationService.Services;

public class IntegrationService : IIntegrationService
{
    private readonly ILogger<IntegrationService> _logger;
    private readonly string _baseSavePath;

    // Семафор для предотвращения одновременной записи в один и тот же файл
    private static readonly SemaphoreSlim _fileLock = new SemaphoreSlim(1, 1);

    public IntegrationService(ILogger<IntegrationService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _baseSavePath = configuration.GetValue<string>("IntegrationSettings:XmlSavePath")
                        ?? Path.Combine(Directory.GetCurrentDirectory(), "ReceivedData");
    }

    public async Task AcceptBusResponseAsync(string xmlContent)
    {
        if (string.IsNullOrWhiteSpace(xmlContent)) return;

        try
        {
            if (xmlContent.Contains("<Document>"))
            {
                var contractsPath = Path.Combine(_baseSavePath, "contracts");

                // Блокируем поток, чтобы только один запрос мог писать в файл одновременно
                await _fileLock.WaitAsync();
                try
                {
                    _logger.LogInformation("Saving contract...");
                    await XmlHelper.AppendElementToFileAsync(xmlContent, "Document", contractsPath, "contracts.xml");
                }
                finally
                {
                    _fileLock.Release();
                }
            }
            else if (xmlContent.Contains("<Counterparty>"))
            {
                var counterpartiesPath = Path.Combine(_baseSavePath, "counterparties");

                await _fileLock.WaitAsync();
                try
                {
                    _logger.LogInformation("Saving counterparty...");
                    await XmlHelper.AppendChildrenToFileAsync(xmlContent, "Counterparty", counterpartiesPath, "counterparties.xml", "Counterparty");
                }
                finally
                {
                    _fileLock.Release();
                }
            }
            else
            {
                // Raw файлы можно писать без блокировки, так как имена файлов уникальны (GUID)
                var filename = $"BusMessage_{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.xml";
                var rawPath = Path.Combine(_baseSavePath, "Raw");

                await XmlHelper.SaveStringToFileAsync(xmlContent, rawPath, filename);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving bus response");
            throw;
        }
    }
}