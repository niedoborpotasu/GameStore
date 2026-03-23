using GameStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

List<GameDto> games = [
    new (
        1, 
        "Street Fighter II", 
        "Fighting", 
        19.99M, 
        new DateOnly(1992, 7, 15)),
    new (
        2, 
        "The Witcher 3: Wild Hunt", 
        "RPG", 
        29.99M, 
        new DateOnly(2015, 5, 19)),
    new (
        3, 
        "Cyberpunk 2077", 
        "RPG", 
        59.99M, 
        new DateOnly(2020, 12, 10)),
    new (
        4, 
        "Elden Ring", 
        "RPG", 
        59.99M, 
        new DateOnly(2022, 2, 25)),
    new (
        5, 
        "Red Dead Redemption 2", 
        "Adventure", 
        39.99M, 
        new DateOnly(2018, 10, 26)),
    new (
        6, 
        "Liftoff: FPV Drone Racing", 
        "Simulator", 
        19.99M, 
        new DateOnly(2018, 9, 13))
];

//GET /games
app.MapGet("/games", () => games);

//GET /games/1
app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id));

//POST /games
// app.MatPost("/games", (CreateGameDto newGame) =>
// {
//    GameDto game = new(
//     games.Count + 1,
//     newGame.Name
//    ) 
// });

app.Run();
