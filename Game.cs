namespace TheAdventure;

public class Game
{
    public Player Player {get; private set;}
    public List <Enemy> Enemies {get; private set;}
    public int Score {get; private set;}
    public bool IsGameOver {get; set;}
    private int Timer;
    

    public Game()
    {
        Player = new Player(400, 400); //default position given in example
        Enemies = new List<Enemy>();
        Score = 0;
        IsGameOver = false;
        Timer = 60; //1 second at 60 FPS
    }

    public void Update(ReadOnlySpan<byte> keyboardState)
    {
        if (IsGameOver)
        {
             return;
        }

        Player.Update(keyboardState);

        //spawn enemies
        Timer--;
        if (Timer <= 0)
        {
            Enemies.Add(EnemyFactory.SpawnRandom()); //SpawnRandom possibly  spawnEnemy in future
            Timer = 60; //reset timer
        }

        foreach (var enemy in Enemies)
        {
            enemy.Update();

            if (Collision.Check(Player, enemy))
            {
                if(!Player.IsInvincible)
                {
                    IsGameOver = true;
                    Score = Score / 60; // since it increments every frame, gotta make it 
                    return;
                }
                else
                {
                    Score += 60; //bonus point given for dodging an enemy while invincible, since it is a risk to use the ability
                }
                
            }
        }
        //remove enemies that are out of bounds
        Enemies.RemoveAll(enemy => enemy.IsOffScreen()); 

        Score++;
    }
}