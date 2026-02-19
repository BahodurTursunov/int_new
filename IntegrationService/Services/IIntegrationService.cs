using IntegrationService.Models;

namespace IntegrationService.Services;

public interface IIntegrationService
{
    Task AcceptBusResponseAsync(string xmlContent);
}
