namespace TheAdventure;

public static class EnemyFactory
{
    private static readonly Random rand = new Random();

    public static Enemy SpawnRandom(){
        int direction = rand.Next(0, 4);
        switch (direction)
        {
            case 0:
                return new TopEnemy(rand.Next(20, 780), 20);
            case 1:
                return new BottomEnemy(rand.Next(20, 780), 780);
            case 2:
                return new LeftEnemy(20, rand.Next(20, 780));
            case 3:
                return new RightEnemy(780, rand.Next(20, 780));
            default:
                throw new ArgumentException("Invalid direction");
        }
    }
}