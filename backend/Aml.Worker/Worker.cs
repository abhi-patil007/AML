using System.Text.Json;
using Aml.Worker.Data;
using Aml.Worker.Models;
using Confluent.Kafka;

namespace Aml.Worker;

public record TransactionEvent(
    Guid Id,
    string AccountId,
    decimal Amount,
    string Currency,
    string CounterpartyCountry,
    DateTime CreatedAtUtc
);

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _config;
    private readonly IServiceScopeFactory _scopeFactory;

    public Worker(ILogger<Worker> logger, IConfiguration config, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _config = config;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _config["Kafka:BootstrapServers"] ?? "localhost:9092",
            GroupId = _config["Kafka:GroupId"] ?? "aml-worker-group",
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        var topic = _config["Kafka:TransactionsTopic"] ?? "transactions.raw";

        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe(topic);

        _logger.LogInformation("Aml.Worker subscribed to Kafka topic {Topic}", topic);

        await Task.Yield();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);
                if (result?.Message is null) continue;

                var tx = JsonSerializer.Deserialize<TransactionEvent>(result.Message.Value);
                if (tx is null) continue;

                _logger.LogInformation(
                    "Consumed Tx {TxId} | Account={AccountId} | Amount={Amount} {Currency} | Country={Country}",
                    tx.Id, tx.AccountId, tx.Amount, tx.Currency, tx.CounterpartyCountry
                );

                if (tx.Amount >= 10000m)
                {
                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<WorkerDbContext>();

                    var alert = new AmlAlert
                    {
                        TransactionId = tx.Id,
                        AccountId = tx.AccountId,
                        Amount = tx.Amount,
                        Currency = tx.Currency,
                        Reason = $"High-value transaction >= 10000 {tx.Currency}"
                    };

                    db.AmlAlerts.Add(alert);
                    await db.SaveChangesAsync(stoppingToken);

                    _logger.LogWarning("ALERT CREATED {AlertId} for Tx {TxId}", alert.Id, tx.Id);
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing Kafka message");
            }
        }

        consumer.Close();
    }
}