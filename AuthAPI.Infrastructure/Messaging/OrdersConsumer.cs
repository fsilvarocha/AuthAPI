using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using rabbitmq.service;
using System.Text.Json;

namespace AuthAPI.Infrastructure.Messaging;

public sealed class OrdersConsumer(RabbitMqBus bus, ILogger<OrdersConsumer> logger) : BackgroundService
{
    private readonly RabbitMqBus _bus = bus;
    private readonly ILogger<OrdersConsumer> _logger = logger;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var retorno =
         _bus.SubscribeAsync<dynamic>(
            queue: "orders.created.q",
            bindingRoutingKey: "orders.created",
            handler: async (msg, ea, ct) =>
            {
                // processa a mensagem
                _logger.LogInformation("OrdersConsumer recebeu: {Body}", JsonSerializer.Serialize((object)msg));

                // TODO: chamar Application/Services para regras de negócio
                await Task.CompletedTask;

                return true; // ACK
            },
            ct: stoppingToken
        );

        return retorno;
    }
}
