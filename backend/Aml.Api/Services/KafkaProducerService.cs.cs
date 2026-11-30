using System.Text.Json;
using Confluent.Kafka;

namespace Aml.Api.Services;

public class KafkaProducerService : IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly string _topic;

    public KafkaProducerService(IConfiguration config)
    {
        _topic = config["Kafka:TransactionsTopic"] ?? "transactions.raw";
        var producerConfig = new ProducerConfig
        {
            BootstrapServers = config["Kafka:BootstrapServers"] ?? "localhost:9092"
        };
        _producer = new ProducerBuilder<string, string>(producerConfig).Build();
    }

    public async Task PublishTransactionAsync<T>(string key, T payload)
    {
        var json = JsonSerializer.Serialize(payload);
        await _producer.ProduceAsync(_topic, new Message<string, string>
        {
            Key = key,
            Value = json
        });
    }

    public void Dispose() => _producer.Dispose();
}