using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace TheGreatKitchenWar;

public class Player
{
    public Texture2D Texture;
    public Vector2 Position;
    public int Health = 100;
    public float Speed = 350f;
    private float shootCooldown = 0.3f; 
    private float shootTimer = 0f;
    private bool isPlayerTwo;

    public int Width = 80;
    public int Height = 80;

    public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);
    
   
    public Vector2 GetShootPoint() 
    {
        if (!isPlayerTwo) return new Vector2(Position.X + Width + 5, Position.Y + Height / 2);
        else return new Vector2(Position.X - 25, Position.Y + Height / 2); 
    }

    public Player(Texture2D texture, Vector2 position, bool isP2)
    {
        Texture = texture;
        Position = position;
        isPlayerTwo = isP2;
    }

    public void Update(GameTime gameTime)
    {
        var k = Keyboard.GetState();
        float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (!isPlayerTwo) {
            if (k.IsKeyDown(Keys.W)) Position.Y -= Speed * dt;
            if (k.IsKeyDown(Keys.S)) Position.Y += Speed * dt;
            if (k.IsKeyDown(Keys.A)) Position.X -= Speed * dt;
            if (k.IsKeyDown(Keys.D)) Position.X += Speed * dt;
        } else {
            if (k.IsKeyDown(Keys.Up)) Position.Y -= Speed * dt;
            if (k.IsKeyDown(Keys.Down)) Position.Y += Speed * dt;
            if (k.IsKeyDown(Keys.Left)) Position.X -= Speed * dt;
            if (k.IsKeyDown(Keys.Right)) Position.X += Speed * dt;
        }

        Position.X = MathHelper.Clamp(Position.X, 0, 800 - Width);
        Position.Y = MathHelper.Clamp(Position.Y, 0, 600 - Height);
        shootTimer += dt;
    }

    public bool CanShoot() => shootTimer >= shootCooldown;
    public void ResetShoot() => shootTimer = 0f;

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Bounds, Color.White);
    }
}