// AI-generated
using System;
using System.Collections.Generic;
using Silk.NET.SDL;
using Silk.NET.Maths;

namespace TheAdventure;

public unsafe class BitmapFont
{
    private readonly Sdl _sdl;
    private readonly Renderer* _renderer;
    private readonly Texture* _texture;

    private const int Columns = 10;
    private const int CharWidth = 32;
    private const int CharHeight = 32;

    // 👇 ESCALA DA FONTE (ajusta aqui)
    public float Scale { get; set; } = 0.4f;

    private readonly Dictionary<char, int> _map = new();

    public BitmapFont(Sdl sdl, Renderer* renderer, Texture* texture)
    {
        _sdl = sdl;
        _renderer = renderer;
        _texture = texture;

        string chars =
            "ABCDEFGHIJ" +
            "KLMNOPQRST" +
            "UVWXYZ1234" +
            "567890:!?";

        for (int i = 0; i < chars.Length; i++)
        {
            _map[chars[i]] = i;
        }
    }

    public void DrawText(string text, int x, int y)
    {
        int drawX = x;

        foreach (char c in text.ToUpper())
        {
            if (c == ' ')
            {
                drawX += (int)(CharWidth * Scale);
                continue;
            }

            if (!_map.TryGetValue(c, out int index))
                continue;

            int srcX = (index % Columns) * CharWidth;
            int srcY = (index / Columns) * CharHeight;

            var src = new Rectangle<int>(srcX, srcY, CharWidth, CharHeight);

            var dst = new Rectangle<int>(
                drawX,
                y,
                (int)(CharWidth * Scale),
                (int)(CharHeight * Scale)
            );

            _sdl.RenderCopy(_renderer, _texture, &src, &dst);

            drawX += (int)(CharWidth * Scale);
        }
    }
}
// end AI-generated