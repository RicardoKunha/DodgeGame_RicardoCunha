namespace TheAdventure;

public class LeftEnemy : Enemy
{  

    public LeftEnemy(int x, int y) : base(x, y){}

    public override void Update()
    {
        posX += 3; //move right at a constant speed
    }
    

}