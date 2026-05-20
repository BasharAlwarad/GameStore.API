using GameStore.Api.Endpoints;
using GameStore.API.Data;

var builder = WebApplication.CreateBuilder(args);
builder.AddGameStoreDb();

var app = builder.Build();

app.MapGet("/",()=>"hello");

app.MapGamesEndpoints();
app.MigrateDb();
app.Run();
