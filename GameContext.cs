using System.Diagnostics;
using Silk.NET.SDL;
using Silk.NET.Maths; 
namespace TheAdventure;

public class GameContext
{
    public Sdl SDL { get; }
    public nint Renderer { get; }
    public Game Game { get; set;}
    public BitmapFont Font { get;}

    public GameContext(Sdl sdl, nint renderer, Game game, BitmapFont font)
    {
        SDL = sdl;
        Renderer = renderer;
        Game = game;
        Font = font;
    }
}