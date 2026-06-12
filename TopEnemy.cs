namespace TheAdventure;

public class TopEnemy : Enemy
{  

    public TopEnemy(int x, int y) : base(x, y){}

    public override void Update()
    {
        posY += 3; //move down at a constant speed
    }
    

}