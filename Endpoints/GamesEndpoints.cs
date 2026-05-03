using System.ComponentModel.DataAnnotations;
using GameStore.Api.Dtos;

namespace GameStore.Api.Endpoints;
public static class GamesEndpoints
{
    const string GetGameEndPoint="GetGame";

    private static readonly List<GameDto> games= [
        new(1,"Street Fighter1","Fighting",19.99M,new DateOnly(1990,7,1)),
        new(2,"Street Fighter2","Fighting",9.99M,new DateOnly(1992,5,1)),
        new(3,"Street Fighter3","Fighting",1.99M,new DateOnly(1994,5,1)),
    ];

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group=app.MapGroup("/games");
        // GET /games
        group.MapGet("/",()=>games);

        // GET /games/{id}
        group.MapGet("/{id}",(int id)=>{
            var game= games.Find(game=>game.Id==id);
            return game is null? Results.NotFound() : Results.Ok(game);

            }).WithName(GetGameEndPoint);

        // POST /games
        group.MapPost("/",(CreateGameDto newGame) =>{
            var validationError = Validate(newGame);
            if (validationError is not null)
            {
                return validationError;
            }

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

        // PUT /games/{id}
        group.MapPut("/{id}",(int id, UpdateGameDto updatedGame) =>{
            var validationError = Validate(updatedGame);
            if (validationError is not null)
            {
                return validationError;
            }

            var index=games.FindIndex(game=>game.Id==id);
            if (index==-1)
            {
                return Results.NotFound();
            }
            games[index]=new GameDto(
                id,
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );
            return Results.NoContent();
        });

        // DELETE /games/{id}
        group.MapDelete("/{id}",(int id)=>{
            var index=games.FindIndex(game=>game.Id==id);
            if (index==-1)
            {
                return Results.NotFound();
            }
            games.RemoveAll(game=>game.Id==id);
            return Results.NoContent();
            });
    }

    private static IResult? Validate<T>(T model)
    {
        var validationResults = new List<ValidationResult>();
        var validationContext = new ValidationContext(model!);

        if (Validator.TryValidateObject(model!, validationContext, validationResults, validateAllProperties: true))
        {
            return null;
        }

        var errors = validationResults
            .SelectMany(result => result.MemberNames.Select(memberName => new { memberName, result.ErrorMessage }))
            .GroupBy(item => item.memberName)
            .ToDictionary(
                group => group.Key,
                group => group.Select(item => item.ErrorMessage ?? "Invalid value").ToArray());

        return Results.ValidationProblem(errors);
    }
}