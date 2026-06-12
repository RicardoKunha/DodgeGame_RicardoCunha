namespace TheAdventure;

public class Player
{
    public int posX; //em vez de so X
    public int posY; //em vez de so Y
    public bool IsInvincible;
    private int invincibilityTimer;
    public const int size = 20; //size for the player
    public Player(int x, int y)
    {
        posX = x;
        posY = y;
    }

    public void Update(ReadOnlySpan<byte> keyboardState)
    {
        //move the player based on keyboard input (WASD)
        if (keyboardState[(byte)KeyCode.W] > 0 && posY > 20) //move up
        {
            posY -= 3; 
        }
        if (keyboardState[(byte)KeyCode.S] > 0 && posY < 780) //move down
        {
            posY += 3; 
        }
        if (keyboardState[(byte)KeyCode.A] > 0 && posX > 20) //move left
        {
            posX -= 3; 
        }
        if (keyboardState[(byte)KeyCode.D] > 0 && posX < 780) //move right
        {
            posX += 3;
        }
        //keep player within bounds
        if(posX < 20){
           posX = 20;
        }
        if(posX > 780){
           posX = 780;
        }
        if(posY < 20){
           posY = 20;
        }
        if(posY > 780){
           posY = 780;
        }

        //ability to become invincible for a short time

        if(keyboardState[(byte)KeyCode.Space] > 0 &&  invincibilityTimer <= 0)
        {
            IsInvincible = true;
            invincibilityTimer = 120; //2 seconds at 60 FPS
        }

        if (IsInvincible)
        {
            invincibilityTimer--;
            if (invincibilityTimer == 0)
            {
                IsInvincible = false;
            }
        }
    }
}