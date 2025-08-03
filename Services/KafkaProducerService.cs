using KafkaFlow.Producers;

namespace RestKafka.Services
{
    public interface IKafkaProducerService
    {
        Task ProduceAsync<T>(string toppic, string key, T payload);
    }
    public class KafkaProducerService : IKafkaProducerService
    {
        private readonly IProducerAccessor _producerAccessor;

        public KafkaProducerService(IProducerAccessor producerAccessor)
        {
            _producerAccessor = producerAccessor;
        }

        private readonly string _producerName = "my-producer";


        public async Task ProduceAsync<T>(string toppic, string key, T payload)
        {
            var producer = _producerAccessor.GetProducer(_producerName);
            await producer.ProduceAsync(toppic, key, payload);
        }
    }
}
