using GameStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/",()=>"hello");

List<GameDto> games= [
    new(1,"Street Fighter1","Fighting",19.99M,new DateOnly(1990,7,1)),
    new(2,"Street Fighter2","Fighting",9.99M,new DateOnly(1992,5,1)),
    new(3,"Street Fighter3","Fighting",1.99M,new DateOnly(1994,5,1)),
];

app.MapGet("/games",()=>games);
app.MapGet("/games/{id}",(int id)=>games.Find(game=>game.Id==id));
app.Run();
