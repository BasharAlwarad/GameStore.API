using GameStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


app.MapGet("/",()=>"hello");

app.MapGamesEndpoints();

app.Run();
