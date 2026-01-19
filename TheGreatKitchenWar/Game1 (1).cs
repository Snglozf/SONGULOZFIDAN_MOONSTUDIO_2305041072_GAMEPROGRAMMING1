using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace TheGreatKitchenWar;

public class BulletWithOwner : Bullet
{
    public int OwnerID { get; set; } 
    public BulletWithOwner(Texture2D tex, Vector2 pos, Vector2 dir, int ownerId, int level) 
        : base(tex, pos, dir, level) { OwnerID = ownerId; }
}

public class Game1 : Game
{
    GraphicsDeviceManager graphics;
    SpriteBatch spriteBatch;
    SpriteFont gameFont;
  
    Texture2D candyTexture, cupcakeTexture, broccoliTexture, peaTexture, pixel, backgroundTexture;

    Player cupcakePlayer, broccoliPlayer; 
    List<BulletWithOwner> bullets = new();
    GameState state = GameState.Menu;
    KeyboardState prevKeyboard;

    int cupcakeScore = 0;
    int broccoliScore = 0;
    int globalLevel = 1;

    public Game1()
    {
        graphics = new GraphicsDeviceManager(this);
        graphics.PreferredBackBufferWidth = 800;
        graphics.PreferredBackBufferHeight = 600;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);
        candyTexture = Content.Load<Texture2D>("candy");
        cupcakeTexture = Content.Load<Texture2D>("cupcake");
        broccoliTexture = Content.Load<Texture2D>("broccoli");
        
        peaTexture = Content.Load<Texture2D>("pea"); 
        
        backgroundTexture = Content.Load<Texture2D>("ARKAPLAN1");
        gameFont = Content.Load<SpriteFont>("scoreFont");
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });

        cupcakePlayer = new Player(cupcakeTexture, new Vector2(50, 250), false);
        broccoliPlayer = new Player(broccoliTexture, new Vector2(680, 250), true);
    }

    protected override void Update(GameTime gameTime)
    {
        var keyboard = Keyboard.GetState();
        
        if (state == GameState.Menu)
        {
            if (keyboard.IsKeyDown(Keys.Space) && prevKeyboard.IsKeyUp(Keys.Space)) state = GameState.Playing;
            prevKeyboard = keyboard;
            return;
        }

        if (state == GameState.GameOver)
        {
            if (keyboard.IsKeyDown(Keys.R)) Restart();
            return;
        }

        cupcakePlayer.Update(gameTime);
        broccoliPlayer.Update(gameTime);

       
        if (keyboard.IsKeyDown(Keys.Space) && prevKeyboard.IsKeyUp(Keys.Space) && cupcakePlayer.CanShoot())
        {
            bullets.Add(new BulletWithOwner(candyTexture, cupcakePlayer.GetShootPoint(), new Vector2(1, 0), 1, globalLevel));
            cupcakePlayer.ResetShoot();
        }

        if (keyboard.IsKeyDown(Keys.Enter) && prevKeyboard.IsKeyUp(Keys.Enter) && broccoliPlayer.CanShoot())
        {
            bullets.Add(new BulletWithOwner(peaTexture, broccoliPlayer.GetShootPoint(), new Vector2(-1, 0), 2, globalLevel));
            broccoliPlayer.ResetShoot();
        }

       
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            bullets[i].Update(gameTime);
            
            if (bullets[i].OwnerID == 1 && bullets[i].Bounds.Intersects(broccoliPlayer.Bounds))
            {
                broccoliPlayer.Health -= 10;
                cupcakeScore += 10;
                bullets.RemoveAt(i);
            }
            else if (bullets[i].OwnerID == 2 && bullets[i].Bounds.Intersects(cupcakePlayer.Bounds))
            {
                cupcakePlayer.Health -= 10;
                broccoliScore += 10;
                bullets.RemoveAt(i);
            }
            else if (bullets[i].Position.X < -50 || bullets[i].Position.X > 850) bullets.RemoveAt(i);
        }

        globalLevel = 1 + (cupcakeScore + broccoliScore) / 100;

        if (cupcakePlayer.Health <= 0 || broccoliPlayer.Health <= 0) state = GameState.GameOver;

        prevKeyboard = keyboard;
        base.Update(gameTime);
    }

    void Restart() 
    { 
        cupcakePlayer.Health = 100; broccoliPlayer.Health = 100; 
        cupcakeScore = 0; broccoliScore = 0; globalLevel = 1;
        cupcakePlayer.Position = new Vector2(50, 250);
        broccoliPlayer.Position = new Vector2(680, 250);
        bullets.Clear(); 
        state = GameState.Playing; 
    }

    protected override void Draw(GameTime gameTime)
    {
        spriteBatch.Begin();
        spriteBatch.Draw(backgroundTexture, new Rectangle(0, 0, 800, 600), Color.White);

        if (state == GameState.Menu)
        {
            spriteBatch.DrawString(gameFont, "CUPCAKE VS BROCCOLI", new Vector2(240, 200), Color.White);
            spriteBatch.DrawString(gameFont, "PRESS SPACE TO START", new Vector2(250, 260), Color.Yellow);
        }
        else if (state == GameState.Playing || state == GameState.GameOver)
        {
            cupcakePlayer.Draw(spriteBatch);
            broccoliPlayer.Draw(spriteBatch);

            spriteBatch.Draw(pixel, new Rectangle(20, 20, cupcakePlayer.Health * 2, 20), Color.HotPink);
            spriteBatch.Draw(pixel, new Rectangle(580, 20, broccoliPlayer.Health * 2, 20), Color.LimeGreen);

            spriteBatch.DrawString(gameFont, "Score: " + cupcakeScore, new Vector2(20, 45), Color.White);
            spriteBatch.DrawString(gameFont, "Score: " + broccoliScore, new Vector2(600, 45), Color.White);

            string levelMsg = "BATTLE LEVEL: " + globalLevel;
            Vector2 msgSize = gameFont.MeasureString(levelMsg);
            spriteBatch.DrawString(gameFont, levelMsg, new Vector2(400 - (msgSize.X / 2), 20), Color.Yellow);

            foreach (var b in bullets)
            {
                Color bulletColor = (b.OwnerID == 1) ? Color.White : Color.LimeGreen;
                spriteBatch.Draw(b.Texture, b.Bounds, bulletColor);
            }
        }

      if (state == GameState.GameOver)
{
    string winMsg = (cupcakePlayer.Health > 0) ? "CUPCAKE WINS!" : "BROCCOLI WINS!";
    
    
    spriteBatch.DrawString(gameFont, winMsg, new Vector2(280, 250), Color.White);
    
    spriteBatch.DrawString(gameFont, "PRESS R TO RESTART", new Vector2(280, 280), Color.Yellow);
}

        spriteBatch.End();
        base.Draw(gameTime);
    }
}