using AuthServer.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthServerServices(builder.Configuration);

var app = builder.Build();

await app.InitializeAuthServerAsync();

app.UseAuthServerPipeline();
app.MapAuthServerEndpoints();

app.Run();
