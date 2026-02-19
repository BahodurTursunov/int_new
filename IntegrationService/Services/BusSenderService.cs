using System.Text;

namespace IntegrationService.Services;

public interface IBusSenderService
{
    Task SendContractsAsync(long[] ids);

    Task SendCounterpartiesAsync(long[] ids);
}

public class BusSenderService : IBusSenderService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BusSenderService> _logger;
    private readonly string _busUrl;
    private readonly string _callbackUrl;

    public BusSenderService(HttpClient httpClient, ILogger<BusSenderService> logger, IConfiguration config)
    {
        _httpClient = httpClient;
        _logger = logger;
        _busUrl = config["IntegrationSettings:BusUrl"] ?? "http://10.10.2.53:9850";
        // URL, на который шина должна прислать ответ (ваш текущий IP и порт)
        _callbackUrl = config["IntegrationSettings:CallbackUrl"] ?? "127.0.0.1:5000/Integration/odata/Integration/ProcessResponseFromIS";

        // Увеличим таймаут на всякий случай
        _httpClient.Timeout = TimeSpan.FromSeconds(60);
    }

    public async Task SendContractsAsync(long[] ids)
    {
        _logger.LogInformation("Starting background sending for {Count} contracts...", ids.Length);

        int count = 0;
        foreach (var id in ids)
        {
            count++;
            try
            {
                var dict = new Dictionary<string, string> { { "ExternalID", id.ToString() } };
                string requestXml = BuildRequest("R_DR_GET_CONTRACT", dict);

                _logger.LogInformation("[{Count}/{Total}] Sending Contract {Id}...", count, ids.Length, id);
                await PostXmlAsync(requestXml);

                // Небольшая задержка, чтобы не заспамить шину насмерть
                await Task.Delay(1000);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending Contract {Id}", id);
            }
        }
        _logger.LogInformation("Finished sending contracts.");
    }

    public async Task SendCounterpartiesAsync(long[] ids)
    {
        _logger.LogInformation("Starting background sending for {Count} counterparties...", ids.Length);

        int count = 0;
        foreach (var id in ids)
        {
            count++;
            try
            {
                var dict = new Dictionary<string, string> { { "CounterpartyId", id.ToString() } };
                string requestXml = BuildRequest("R_DR_GET_COUNTERPARTY", dict);

                _logger.LogInformation("[{Count}/{Total}] Sending Counterparty {Id}...", count, ids.Length, id);
                await PostXmlAsync(requestXml);

                await Task.Delay(1000);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending Counterparty {Id}", id);
            }
        }
        _logger.LogInformation("Finished sending counterparties.");
    }

    private string BuildRequest(string requestType, Dictionary<string, string> tags)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
        sb.AppendLine("<root>");
        sb.AppendLine("    <head>");
        sb.AppendLine($"        <session_id>{Guid.NewGuid()}</session_id>");
        // Добавляем ## в конце, как было в вашем коде
        sb.AppendLine($"        <application_key>{_callbackUrl}##</application_key>");
        sb.AppendLine("    </head>");
        sb.AppendLine("    <request>");
        sb.AppendLine("        <protocol-version>1.00</protocol-version>");
        sb.AppendLine("        <request-type>R_DR_GET_DATA</request-type>");
        sb.AppendLine($"        <dictionary>{requestType}</dictionary>");
        foreach (var kvp in tags)
        {
            sb.AppendLine($"        <{kvp.Key}>{System.Net.WebUtility.HtmlEncode(kvp.Value)}</{kvp.Key}>");
        }
        sb.AppendLine("    </request>");
        sb.AppendLine("</root>");

        return sb.ToString();
    }

    private async Task PostXmlAsync(string xml)
    {
        var content = new StringContent(xml, Encoding.UTF8, "application/xml");
        var response = await _httpClient.PostAsync(_busUrl, content);
        response.EnsureSuccessStatusCode();
    }
}