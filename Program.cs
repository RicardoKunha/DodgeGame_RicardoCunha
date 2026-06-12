using System.Diagnostics;
using Silk.NET.SDL;
using Silk.NET.Maths;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
namespace TheAdventure;
public static class Program
{   
    static bool quit = false;

    // AI-generated

  static unsafe Texture* LoadTextureFromImage(Sdl sdl, Renderer* renderer, string path)
{
    using Image<Rgba32> image = Image.Load<Rgba32>(path);

    int width = image.Width;
    int height = image.Height;

    byte[] pixels = new byte[width * height * 4];
    image.CopyPixelDataTo(pixels);

    fixed (byte* ptr = pixels)
    {
        Texture* texture = sdl.CreateTexture(
            renderer,
            (uint)PixelFormatEnum.Bgra8888,
            (int)TextureAccess.Static,
            width,
            height
        );

        sdl.UpdateTexture(texture, null, ptr, width * 4);

        return texture;
    }
}
    // end AI-generated

    static void UpdateMenu(ReadOnlySpan<byte> keyboardState, ref GameState state)
    {
        if (keyboardState[(int)KeyCode.P] != 0) //plays game
        {
            state = GameState.Playing;
        }

        if (keyboardState[(int)KeyCode.H] != 0) //shows highscores
        {
            state=GameState.HighScores;
        }

        if(keyboardState[(int)KeyCode.Escape] != 0) //quits game
        {
            quit = true;
        }
    }
    static void RenderMenu(GameContext gctx)
    {
        unsafe
        {   
            var r =  (Renderer*)gctx.Renderer;
            gctx.SDL.SetRenderDrawColor(r, 0, 0, 0, 255);
            gctx.SDL.RenderClear(r);
            gctx.Font.DrawText("DODGE GAME", 120, 150);
            gctx.Font.DrawText("PLAY : PRESS P", 120, 300);
            gctx.Font.DrawText("HIGHSCORES : PRESS H", 120, 360);
            gctx.Font.DrawText("QUIT : PRESS ESC", 120, 420);
            gctx.SDL.RenderPresent(r);
            
        }
    }

    static void RenderGame(GameContext gctx)
    {
        unsafe
        {
            var r = (Renderer*)gctx.Renderer;
            gctx.SDL.SetRenderDrawColor(r, 0, 0, 0, 255);
            gctx.SDL.RenderClear(r);

            //player color depends on invincibility state
             if (gctx.Game.Player.IsInvincible){
                gctx.SDL.SetRenderDrawColor(r, 0, 0, 255, 80);} //blue
             else{
                gctx.SDL.SetRenderDrawColor(r, 0, 255, 0, 255);} //green


                var playerRect = new Rectangle<int>
                (
                    gctx.Game.Player.posX,
                    gctx.Game.Player.posY,
                    Player.size, //width
                    Player.size //height
                );
    
                gctx.SDL.RenderFillRect(r, &playerRect);

                gctx.SDL.SetRenderDrawColor(r, 255, 0, 0, 255); //red

                foreach (var enemy in gctx.Game.Enemies)
                {
                    var enemyRect = new Rectangle<int>
                    (
                        enemy.posX,
                        enemy.posY,
                        Enemy.size, //width
                        Enemy.size //height
                    );
                     gctx.SDL.RenderFillRect(r, &enemyRect);
                }
                gctx.Font.DrawText($"SCORE: {gctx.Game.Score/60} ! ENEMIES: {gctx.Game.Enemies.Count}", 10, 10);
                gctx.SDL.RenderPresent(r);
        }
    }
    
    static void RenderHighScores(GameContext gctx)
    {
        unsafe
        {
            var r=(Renderer*)gctx.Renderer;
            gctx.SDL.SetRenderDrawColor(r,0,0,0,255);
            gctx.SDL.RenderClear(r);

            gctx.Font.DrawText("HIGH SCORES", 120, 100);

            var scores = HighScoreManager.LoadScores();

            int y = 150;

            foreach(var score in scores)
            {
                gctx.Font.DrawText(
                    score.ToString(),
                    120,
                    y
                );

                y+=40;
            }

            gctx.Font.DrawText(
                "RETURN : PRESS M",
                100,
                650
            );

         gctx.SDL.RenderPresent(r);
        }
    }

    static void UpdateHighScores(ReadOnlySpan<byte> keyboardState,ref GameState state){
        if(keyboardState[(int)KeyCode.M] != 0)
        {
            state=GameState.Menu;
        }
    }

    public static void Main()
    {
        var sdl = new Sdl(new SdlContext());
        GameContext gctx;
        GameState state = GameState.Menu;
        ReadOnlySpan<byte> keyboardState;
        var ev = new Event();

        //Init sdl
        sdl.Init(Sdl.InitVideo | Sdl.InitEvents);

        IntPtr window;
        IntPtr renderer;

        unsafe
        {
            window = (IntPtr)sdl.CreateWindow(
                "Dodge Game",
                Sdl.WindowposUndefined,
                Sdl.WindowposUndefined,
                800,
                800,
                (uint)WindowFlags.Resizable
            );

            renderer = (IntPtr)sdl.CreateRenderer((Window*)window, -1, (uint)RendererFlags.Accelerated);
            sdl.RenderSetVSync((Renderer*)renderer, 1);
        }
        unsafe
        {
             var fontTexture = LoadTextureFromImage(sdl, (Renderer*)renderer, "assets/font_img.bmp");
             var font = new BitmapFont(sdl, (Renderer*)renderer, fontTexture);
             gctx = new GameContext(sdl, renderer, new Game(), font);
        } 
        while (!quit)
        {
            //input
            while (sdl.PollEvent(ref ev) != 0)
            {
                if (ev.Type == (uint)EventType.Quit)
                    quit = true;
            }

             unsafe{
                keyboardState = new(sdl.GetKeyboardState(null), (int)KeyCode.Count);
                }

            switch (state)
            {
                case GameState.Menu:
                    UpdateMenu(keyboardState, ref state);
                    RenderMenu(gctx);
                    break;
                case GameState.HighScores:
                UpdateHighScores(keyboardState, ref state);
                RenderHighScores(gctx);
                break;
                case GameState.Playing:
                    
                    gctx.Game.Update(keyboardState);
                    //game over check
                   if (gctx.Game.IsGameOver){
                  Console.WriteLine($"Game Over! Final Score: {gctx.Game.Score}");
                  HighScoreManager.SaveScore(gctx.Game.Score);
                  gctx.Game = new Game();
                  state = GameState.Menu;
                  }
                    RenderGame(gctx);
                    break;
            }
            
           
        }

        //cleanup
        unsafe
        {
            sdl.DestroyWindow((Window*)window);
        }

        sdl.Quit();
    }
}
