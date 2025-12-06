using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
    private Texture2D[] EnemyShip = new Texture2D[2];
    private Texture2D Bullets;
    private SpriteFont Font;
    private Camera2D camera2D;
    private KeyboardState kstate;
    private bool KeysUp = true;
    private Du du;
    private Stopwatch ShootCoolDownTime = new Stopwatch();
    private SpawnFiender SF = new SpawnFiender();
    private List<Experianse> Exps = new List<Experianse>();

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
        ShootCoolDownTime.Start();
    }
    protected override void LoadContent()
    {
        Bullets = Content.Load<Texture2D>("11");
        du = new Du(Content.Load<Texture2D>("Fighter"),500,500,30,30);
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        Font = Content.Load<SpriteFont>("Font1");
        EnemyShip[1] = Content.Load<Texture2D>("Scout");
        EnemyShip[0] = Content.Load<Texture2D>("Battlecruiser");
        texture = new Texture2D(GraphicsDevice, 1, 1);
        texture.SetData(new[] { Color.White });

        // TODO: use this.Content to load your game content here
    }
    protected override void Update(GameTime gameTime)
    {
        kstate = Keyboard.GetState();
        du.Update(Exps);
        Exps.ForEach(Ex=>Ex.Magnetic(du.centrum,false,du.Upgrades[5]));
        du.mag.ForEach(B=>B.Update(SF.fiender));
        SF.Update(du.centrum,du.Exp);
        if (ShootCoolDown()||kstate.IsKeyDown(Keys.Space))
        {
            du.Shoot(ClosestTarget());
        }
        if (kstate.IsKeyDown(Keys.R))
        {
            du.mag.Clear();
            SF.fiender.Clear();
            List<int> b = du.Baslevels.ToList();
            du.Upgrades = b.ToArray();
            foreach(int a in du.Upgrades)
            {
                Console.Write(a+" ");
            }
            Console.WriteLine();
            foreach(int a in du.Baslevels)
            {
                Console.Write(a+" ");
            }
            Console.WriteLine();
            Exps.Clear();
        }
        DropExp();
        

        if (kstate.IsKeyDown(Keys.U) && KeysUp)
        {
            du.Upgrades[0]++;
            KeysUp=false;
        }
        if (kstate.IsKeyDown(Keys.I) && KeysUp)
        {
            du.Upgrades[2]-=3;
            KeysUp=false;
        }
        if (kstate.IsKeyDown(Keys.O) && KeysUp)
        {
            du.Upgrades[3]++;
            KeysUp=false;
        }
        if (kstate.IsKeyDown(Keys.P) && KeysUp)
        {
            du.Upgrades[4]=(int)(du.Upgrades[4]*0.8f);
            KeysUp=false;
        }
        if (kstate.IsKeyDown(Keys.J) && KeysUp)
        {
            du.Upgrades[5]+=10;
            KeysUp=false;
        }
        


        if (kstate.IsKeyDown(Keys.C))
        {
            SF.Clear();
        }
        if (kstate.IsKeyUp(Keys.U)&&kstate.IsKeyUp(Keys.I)&&kstate.IsKeyUp(Keys.O)&&kstate.IsKeyUp(Keys.P)&&kstate.IsKeyUp(Keys.J))
        {
            KeysUp=true;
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

            Exps.ForEach(Ex=>_spriteBatch.Draw(texture,Ex.rec,Color.Green));
            du.mag.ForEach(B=>_spriteBatch.Draw(Bullets,B.centrum,null,Color.Blue,B.Rotation,new Vector2(Bullets.Width/2,Bullets.Height/2),0.2f,SpriteEffects.None,0)); 
            _spriteBatch.Draw(du.Ship,du.centrum,null,Color.SkyBlue,du.Rotation,new Vector2(du.Ship.Width/2,du.Ship.Height/2),1.5f,SpriteEffects.None,0);
            foreach(BasFiender F in SF.fiender){
                //_spriteBatch.Draw(texture,F.rec,Color.Red);
                _spriteBatch.Draw(EnemyShip[F.Tex],F.centrum,null,Color.White,F.rotation,new Vector2(EnemyShip[F.Tex].Width/2,EnemyShip[F.Tex].Height/2),F.Scale,SpriteEffects.None,0);
            }
            
        _spriteBatch.End();
        _spriteBatch.Begin();
            _spriteBatch.DrawString(Font,""+du.Exp,new Vector2(0,0),Color.White);
        _spriteBatch.End();
        base.Draw(gameTime);
    }


    private void DropExp()
    {
        for(int i = SF.fiender.Count - 1; i > -1; i--)
        {
            if (SF.fiender[i].Dead)
            {
                Exps.Add(new Experianse(SF.fiender[i].centrum,5)); // gör 5 till en variablel av hur mycket fiende är värd och en uppgradering
                SF.fiender.RemoveAt(i);
            }
        }
        for(int i = Exps.Count - 1; i >= 0; i--)
        {
            if (Exps[i].Remove)
            {
                Exps.RemoveAt(i);
            }
        }

    }
    private bool ShootCoolDown()
    {
        if (ShootCoolDownTime.ElapsedMilliseconds > du.Upgrades[4])//ändra hundra till en sak du kan öka o sänka
        {
            ShootCoolDownTime.Restart();
            return true;
        }
        return false;
    }
    private Vector2 ClosestTarget()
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
