using GameStore.Api.Data;
using GameStore.Api.Endpoints;
using GameStore.API.Data;

var builder = WebApplication.CreateBuilder(args);

var connString="Data Source=GameStore.db";
builder.Services.AddSqlite<GameStoreContext>(connString);

var app = builder.Build();

app.MapGet("/",()=>"hello");

app.MapGamesEndpoints();
app.MigrateDb();
app.Run();
