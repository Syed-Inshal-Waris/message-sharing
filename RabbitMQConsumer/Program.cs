// See https://aka.ms/new-console-template for more information
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

Console.WriteLine("Hello, World!");

var factory = new ConnectionFactory() { HostName = "localhost" };
using (var connection = factory.CreateConnection())
using (var channel = connection.CreateModel())
{
    Console.WriteLine("Waiting for message....");
    var consumer =new  EventingBasicConsumer(channel);

    consumer.Received += (model, ea) =>
    {
        var body = ea.Body.ToArray();
        var message = Encoding.UTF8.GetString(body);
        var routingkey = ea.RoutingKey;
        Console.WriteLine(" Received Message '{0}':'{1}'", routingkey, message);

    };
    channel.BasicConsume(queue: "info",
        autoAck: true,
        consumer: consumer
        );
    Console.WriteLine("Press [Enter] key to Exit");
    Console.ReadLine();


}
