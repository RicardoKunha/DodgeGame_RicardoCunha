using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TheAdventure;

public static class HighScoreManager
{
    private const string filename = "highscores.txt";

    public static List<int> LoadScores(){
        if (!File.Exists(filename))
        {
            return new List<int>();
        }
        return File.ReadAllLines(filename)
            .Select(line => int.TryParse(line, out int score) ? score : 0)
            .ToList();

    }

    public static void SaveScore(int score){
        var scores = LoadScores();

        scores.Add(score);

        scores=scores
        .OrderByDescending(s => s)
        .Take(10)
        .ToList();

        File.WriteAllLines(
            filename,
            scores.Select(s => s.ToString())
        );
    }
}