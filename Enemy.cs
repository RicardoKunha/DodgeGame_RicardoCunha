namespace TheAdventure;

public abstract class Enemy
{  
    public int posX;
    public int posY;
    public const int size = 20; //size for the enemies

    public Enemy(int x, int y)
    {
        posX = x;
        posY = y;
    }

    public abstract void Update(); 

    public bool IsOffScreen()
    {
        return posY > 780 || 
               posY < 20  || 
               posX > 780 || 
               posX < 20;
    }
}