using System.Diagnostics;
using System.Text;
using RabbitMQ.Client;

namespace Order.Services
{
    public interface INotificationService
    {
        Task SendNotifiction(string message);
    }

    public class NotificationService : INotificationService
    {
        private readonly IConfiguration _config;
        private readonly string QUEUE_NAME = "Notification-Queue";
        public NotificationService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendNotifiction(string message)
        {
            Console.WriteLine("Start Send Async");

            var factory = new ConnectionFactory()
            {
                HostName = _config["RabbitMQ:Host"],
                Port = Convert.ToInt32(_config["RabbitMQ:Port"])
            };

            try{
                using var connection = await factory.CreateConnectionAsync();
                using var channel = await connection.CreateChannelAsync();

               await channel.QueueDeclareAsync(
                    queue: QUEUE_NAME,
                    durable: true,
                    exclusive: false,
                    autoDelete: false);

                Console.WriteLine("Produccer Running");
                var body = Encoding.UTF8.GetBytes(message);


                await channel.BasicPublishAsync(
                    exchange: "",
                    routingKey: QUEUE_NAME,
                    body: body);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Send Message");
                Console.WriteLine(ex.Message);
            }
        }

    }
}