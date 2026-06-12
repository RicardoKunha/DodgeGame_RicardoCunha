namespace TheAdventure;

public static class Collision
{
    public static bool Check(Player p, Enemy e)
    {   
        return Math.Abs(p.posX-e.posX) < Player.size && 
        Math.Abs(p.posY-e.posY) < Player.size; 
    }
}