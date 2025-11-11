using GraphQLDemo.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureServices(builder.Configuration);

builder.Services.AddMemoryCache();


builder.Services.AddHttpClient("open-meteo", client => {
    client.BaseAddress = new Uri("https://"); // we'll use full URLs in client methods
    client.Timeout = TimeSpan.FromSeconds(10);
});
var app = builder.Build();

app.MapGraphQL("/graphql");

app.Run();
