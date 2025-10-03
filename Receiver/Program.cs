using Common;
using Grpc.Net.Client;
using GrpcAgent;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Receiver.Services;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls(EndpointsConstants.SubscribersAddress);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<NotificationService>();
app.MapGet("/", () => "Receiver is running");

app.Start();

await Subscribe(app);

Console.WriteLine("Please enter to exit");
Console.ReadLine();

static async Task Subscribe(Microsoft.AspNetCore.Builder.IApplicationBuilder host)
{

    var channel = GrpcChannel.ForAddress(EndpointsConstants.BrokerAddress);
    var client = new Subscribe.SubscribeClient(channel);
    
    var address = host.ServerFeatures.Get<IServerAddressesFeature>().Addresses.First();
    Console.WriteLine($"Subscriber listening at: {address}");

    Console.WriteLine("Enter the topic: ");
    var topic = Console.ReadLine()?.ToLower();
    
    
    var request = new SubscribeRequest { Topic = topic, Address = address };

    try
    {
        var reply = client.Subscribe(request);
        Console.WriteLine($"Subscribe Reply: {reply.IsSuccess}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"Error subscribing: {e.Message}");
    }
}