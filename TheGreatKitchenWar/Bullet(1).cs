using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TheGreatKitchenWar;

public class Bullet
{
    public Texture2D Texture; 
    public Vector2 Position;
    public Vector2 Direction;
    public float Speed; 
    public int Size; 

    
    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Size, Size);

    public Bullet(Texture2D texture, Vector2 position, Vector2 direction, int level)
    {
        Texture = texture;
        Position = position;
        Direction = direction;
        Speed = 700f; 
        
       
        Size = 60; 

        if (Direction != Vector2.Zero) Direction.Normalize();
    }

    public void Update(GameTime gameTime)
    {
        Position += Direction * Speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
    }
}