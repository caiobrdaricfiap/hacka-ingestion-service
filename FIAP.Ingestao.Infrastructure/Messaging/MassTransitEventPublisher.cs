using MassTransit;
using Microsoft.Extensions.Logging;

namespace FIAP.Ingestao.Infrastructure.Messaging;

public class MassTransitEventPublisher : IEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<MassTransitEventPublisher> _logger;

    public MassTransitEventPublisher(
        IPublishEndpoint publishEndpoint,
        ILogger<MassTransitEventPublisher> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        _logger.LogInformation("Publishing event {EventType}", typeof(T).Name);

        await _publishEndpoint.Publish(message, cancellationToken);

        _logger.LogInformation("Event {EventType} published successfully", typeof(T).Name);
    }
}
