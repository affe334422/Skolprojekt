using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Skolprojekt.P_DuClasser;
using Skolprojekt.P_HjälpMedel;

namespace Skolprojekt;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D texture;
    private SpriteFont Font;
    private Camera2D camera2D;
    private KeyboardState kstate;
    private Du du = new Du(500,500,30,30);
    private SpawnFiender SF = new SpawnFiender();

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _graphics.PreferredBackBufferHeight = 1000;
        _graphics.PreferredBackBufferWidth = 1800;
    }
    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        camera2D = new Camera2D(GraphicsDevice);
        base.Initialize();
    }
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        Font = Content.Load<SpriteFont>("Font1");
        texture = new Texture2D(GraphicsDevice, 1, 1);
        texture.SetData(new[] { Color.White });

        // TODO: use this.Content to load your game content here
    }
    protected override void Update(GameTime gameTime)
    {
        kstate = Keyboard.GetState();
        du.Update();
        du.mag.ForEach(B=>B.Update());
        SF.Update(du.centrum);
        if (kstate.IsKeyDown(Keys.Space))
        {
            du.Shoot(ClosestTarget());
        }
        if (kstate.IsKeyDown(Keys.E))
        {
            SF.NewFiende();
        }
        if (kstate.IsKeyDown(Keys.C))
        {
            SF.Clear();
        }




        camera2D.Pos=du.centrum;
        if (kstate.IsKeyDown(Keys.Escape)){
            Exit();
        }
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin(transformMatrix: camera2D.get_transformation());

            _spriteBatch.Draw(texture,du.rec,Color.Blue);
            du.mag.ForEach(B=>_spriteBatch.Draw(texture,B.rec,Color.Orange));
            SF.fiender.ForEach(F=>_spriteBatch.Draw(texture,F.rec,Color.Red));

        _spriteBatch.End();
        base.Draw(gameTime);
    }

    Vector2 ClosestTarget()
    {
        List<float> Hyp = new List<float>();
        SF.fiender.ForEach(F=>Hyp.Add((float)Math.Pow(Math.Pow(du.centrum.X-F.centrum.X,2)+Math.Pow(du.centrum.Y-F.centrum.Y,2),0.5)));
        int ret = 0;
        for(int i = 0; i < Hyp.Count; i++)
        {
            if (Hyp[ret] > Hyp[i])
            {
                ret=i;
            }
        }
        if(SF.fiender.Count>0){
            return SF.fiender[ret].centrum;
        }
        else
        {
            Random ran = new Random();
            Vector2 v = new Vector2(ran.Next(-50,51),ran.Next(-50,51));
            return du.centrum+v;
        }

    }
}
