using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using Microsoft.AspNetCore.SignalR;
using MQTTnet.Client.Receiving;
using System.Text;

public class MqttService : BackgroundService
{
 private readonly IHubContext<MqttHub> _hub;

    public MqttService(IHubContext<MqttHub> hub)
    {
        _hub = hub;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new MqttFactory();
        var client = factory.CreateMqttClient();

        client.UseApplicationMessageReceivedHandler(e =>
        {
            var msg = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
            
            if (msg.StartsWith("Hum_"))
            {
                Console.WriteLine($"Topic: {e.ApplicationMessage.Topic}");
                Console.WriteLine($"Message Humidity: {msg.Replace("Hum_", "")}");
                _hub.Clients.All.SendAsync("UpdateHumidity",msg.Replace("Hum_", ""));
            }
            else if(msg.StartsWith("Temp_"))
            {
                Console.WriteLine($"Topic: {e.ApplicationMessage.Topic}");
                Console.WriteLine($"Message Temprature:  {msg.Replace("Temp_", "")}");
                _hub.Clients.All.SendAsync("UpdateTemprature", msg.Replace("Temp_", ""));
            }
            
        });

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer("broker.hivemq.com", 1883)
            .WithClientId("dotnet5-client")
            .Build();

        await client.ConnectAsync(options);

        await client.SubscribeAsync("test/topic");
        
    }
}