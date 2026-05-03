using GameStore.Api.Dtos;
const string GetGameEndPoint="GetGame";

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


app.MapGet("/",()=>"hello");

List<GameDto> games= [
    new(1,"Street Fighter1","Fighting",19.99M,new DateOnly(1990,7,1)),
    new(2,"Street Fighter2","Fighting",9.99M,new DateOnly(1992,5,1)),
    new(3,"Street Fighter3","Fighting",1.99M,new DateOnly(1994,5,1)),
];

app.MapGet("/games",()=>games);
app.MapGet("/games/{id}",(int id)=>games.Find(game=>game.Id==id)).WithName(GetGameEndPoint);
app.MapPost("/games",(CreateGameDto newGame) =>
{
    GameDto game= new(
        Id:games.Count +1,
        newGame.Name,
        newGame.Genre,
        newGame.Price,
        newGame.ReleaseDate
    );
    games.Add(game);
    return Results.CreatedAtRoute(GetGameEndPoint,new {id=game.Id},game);
});
app.MapPut("/games/{id}",(int id, UpdateGameDto updatedGame) =>
{
    var index=games.FindIndex(game=>game.Id==id);
    games[index]=new GameDto(
        id,
        updatedGame.Name,
        updatedGame.Genre,
        updatedGame.Price,
        updatedGame.ReleaseDate
    );
    return Results.NoContent();
});
app.Run();
