using System.ComponentModel;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddHostedService<MqttService>();

var app = builder.Build();
app.UseStaticFiles();    // wwwroot
app.MapHub<MqttHub>("/mqttHub");
app.MapGet("/", (context) =>
{
    context.Response.Redirect("/navigator.html");
    return Task.CompletedTask;   
});

app.Run();
