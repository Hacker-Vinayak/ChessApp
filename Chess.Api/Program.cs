using Chess.Core.Models;
using Chess.Core.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Register GameService so it lives for the entire app lifetime
builder.Services.AddSingleton<GameService>();

// Allow React (running on another port) to call this API
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();

// Simple ping endpoint
app.MapGet("/", () => "Chess API is running");

// Return current board state as JSON
app.MapGet("/api/game/state", (GameService game) =>
{
    var pieces = new List<object>();

    foreach (var (pos, piece) in game.GetAllPieces())
    {
        pieces.Add(new
        {
            file = pos.File,
            rank = pos.Rank,
            color = piece.Color.ToString(),
            type = piece.Type.ToString()
        });
    }

    return Results.Ok(new
    {
        pieces,
        currentTurn = game.CurrentTurn.ToString()
    });
});

app.Run();
