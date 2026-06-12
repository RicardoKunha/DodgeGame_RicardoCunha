namespace TheAdventure;

public class BottomEnemy : Enemy
{  

    public BottomEnemy(int x, int y) : base(x, y){}

    public override void Update()
    {
        posY -= 3; //move up at a constant speed
    }
    

}