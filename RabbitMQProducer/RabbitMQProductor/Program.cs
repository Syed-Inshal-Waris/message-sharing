

using RabbitMQ.Client;
using System.Text;

var factory = new ConnectionFactory() { HostName = "localhost" };
using (var connection = factory.CreateConnection())
using (var channel = connection.CreateModel())
{

    channel.ExchangeDeclare(exchange: "direct_log", type: ExchangeType.Direct, durable: true);
    var routingkey = "info";
    var body = Encoding.UTF8.GetBytes("This is Inshal");
    int i = 1;
    while (true)
    {
       
        channel.BasicPublish(exchange: "direct_log",
            routingKey: routingkey,
            basicProperties: null,
            body: body);
        Console.WriteLine(i+". Sent '{0}' : This is Inshal", routingkey);
        Thread.Sleep(10000);
        i++;
    }

}