namespace TheAdventure;

public class RightEnemy : Enemy
{  

    public RightEnemy(int x, int y) : base(x, y){}

    public override void Update()
    {
        posX -= 3; //move left at a constant speed
    }
    

}