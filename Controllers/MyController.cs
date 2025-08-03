using Microsoft.AspNetCore.Mvc;
using RestKafka.Domain;
using RestKafka.Services;

namespace RestKafka.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class MyController : ControllerBase
    {
        private readonly IKafkaProducerService _producerService;
        private readonly ILogger<MyController> _logger;

        public MyController(IKafkaProducerService producerService, 
            ILogger<MyController> logger)
        {
            _producerService = producerService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] MyPayload payload)
        {
            _logger.LogInformation("Received payload: {@Payload}", payload);

            await _producerService.ProduceAsync("my-topic", Guid.NewGuid().ToString(), payload);
            return Ok(new { status = "Sent to kafka", payload });
        }
    }
}
