using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
    private Texture2D[] EnemyShip = new Texture2D[4];
    private Texture2D[] Bullets = new Texture2D[2];
    private SpriteFont Font;
    
    private Camera2D camera2D;
    private KeyboardState kstate;
    private bool KeysUp = true;
    private Du du;
    private Stopwatch ShootCoolDownTime = new Stopwatch();
    private string[] Waves = File.ReadAllLines("Waves.txt"); // finns i bin/debug/ net nånting nånting. använd den för att föra våger
    private int WhichWave = 0;
    private SpawnFiender SF;
    private List<Experianse> Exps = new List<Experianse>();
    private BakgrundStars bakgrundStars;
    private Menu menu = new Menu();
    private Level lvlUp;
    private float Points = 50;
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
        Random ran = new Random();
        camera2D = new Camera2D(GraphicsDevice);
        bakgrundStars = new BakgrundStars(ran.Next(100,400));

        base.Initialize();
        ShootCoolDownTime.Start();
    }
    protected override void LoadContent()
    {
        bakgrundStars.StarTexture=Content.Load<Texture2D>("Star");
        Bullets[0] = Content.Load<Texture2D>("11");
        Bullets[1] = Content.Load<Texture2D>("14");
        du = new Du(Content.Load<Texture2D>("Fighter"),30,30);
        lvlUp = new Level(du);
        SF = new SpawnFiender(Waves[WhichWave],du);
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        Font = Content.Load<SpriteFont>("Font1");
        EnemyShip[3] = Content.Load<Texture2D>("Dreadnought");
        EnemyShip[2] = Content.Load<Texture2D>("Bomber");
        EnemyShip[1] = Content.Load<Texture2D>("Scout");
        EnemyShip[0] = Content.Load<Texture2D>("Battlecruiser");
        texture = new Texture2D(GraphicsDevice, 1, 1);
        texture.SetData(new[] { Color.White });

        // TODO: use this.Content to load your game content here
    }
    protected override void Update(GameTime gameTime)
    {
        bakgrundStars.Update(du.centrum);
        menu.Update();
        if(menu.gamerun&&lvlUp.UpgradeDone){
            kstate = Keyboard.GetState();
            du.Update(Exps);
            if (du.Exp > Points)
            {
                Points*=1.5f;
                lvlUp=new Level(du);
            }
            Exps.ForEach(Ex=>Ex.Magnetic(du.centrum,false,du.Upgrades[5]));
            du.mag.ForEach(B=>B.fiender=SF.fiender);
            du.mag.ForEach(B=>B.Update());
            SF.Update(du);
            if (SF.fiender.Count == 0)
            {
                if(SF.BatchDone){
                    WhichWave++;
                    if (WhichWave == Waves.Length)
                    {
                        WhichWave=0;
                    }
                    SF = new SpawnFiender(Waves[WhichWave],du);
                }
                else
                {
                    SF.SpawnBatchEnemies(true);
                }
            }
            if (ShootCoolDown()||kstate.IsKeyDown(Keys.Space))
            {
                du.Shoot(ClosestTarget());
            }
            DropExp();
        }else if (!lvlUp.UpgradeDone && menu.gamerun)
        {
            lvlUp.Update();
        }
        
        if (kstate.IsKeyDown(Keys.R)||du.HP<0)
        {
            du = new Du(Content.Load<Texture2D>("Fighter"),30,30);
            SF.fiender.Clear();
            WhichWave = 0;
            menu.gamerun=false;
            menu.GameOver=true;
            Exps.Clear();
        }
        

        if (kstate.IsKeyDown(Keys.U) && KeysUp)
        {
            du.Upgrades[0]++;
            KeysUp=false;
        }
        if (kstate.IsKeyDown(Keys.I) && KeysUp)
        {
            du.Upgrades[2]-=1;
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
        if (kstate.IsKeyDown(Keys.K))
        {
            du.Upgrades[6]++;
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
            bakgrundStars.GetStars.ForEach(S=>_spriteBatch.Draw(bakgrundStars.StarTexture,S.centrum,null,Color.SkyBlue,S.R,new Vector2(bakgrundStars.StarTexture.Width/2,bakgrundStars.StarTexture.Height/2),S.scale,SpriteEffects.None,0));
            
            Exps.ForEach(Ex=>_spriteBatch.Draw(texture,Ex.rec,Color.Blue));
            du.mag.ForEach(B=>_spriteBatch.Draw(Bullets[B.Sprite],B.centrum,null,Color.White,B.Rotation,new Vector2(Bullets[B.Sprite].Width/2,Bullets[B.Sprite].Height/2),0.2f,SpriteEffects.None,0)); 
            _spriteBatch.Draw(du.Ship,du.centrum,null,Color.DeepSkyBlue,du.Rotation,new Vector2(du.Ship.Width/2,du.Ship.Height/2),1.5f,SpriteEffects.None,0);
            foreach(BasFiender F in SF.fiender){
                //_spriteBatch.Draw(texture,F.rec,Color.Red);
                _spriteBatch.Draw(EnemyShip[F.Tex],F.centrum,null,Color.White,F.rotation,new Vector2(EnemyShip[F.Tex].Width/2,EnemyShip[F.Tex].Height/2),F.Scale,SpriteEffects.None,0);
                
                /*if(F is BomberFiende) // för att uppdatera bombarnas skott. ändra dem så de regestreas på dig.
                {
                    BomberFiende Bom = (BomberFiende)F;
                    foreach(Bas_Bullet B in Bom.fiendebullets){
                        _spriteBatch.Draw(Bullets[B.Sprite],B.centrum,null,Color.White,B.Rotation,new Vector2(Bullets[B.Sprite].Width/2,Bullets[B.Sprite].Height/2),0.2f,SpriteEffects.None,0);
                    }
                }*/
            }
            foreach(Bas_Bullet B in SF.fiendebullets){
                _spriteBatch.Draw(Bullets[B.Sprite],B.centrum,null,Color.White,B.Rotation,new Vector2(Bullets[B.Sprite].Width/2,Bullets[B.Sprite].Height/2),0.2f,SpriteEffects.None,0);
            }
            
            
        _spriteBatch.End();
        _spriteBatch.Begin();
            _spriteBatch.DrawString(Font,"Exp: "+du.Exp,new Vector2(0,0),Color.White);
            _spriteBatch.DrawString(Font,"Wave: "+(1+WhichWave),new Vector2(0,30),Color.White);
            foreach(MenuRectangels men in menu.menus)
            {
                _spriteBatch.Draw(texture,men.rec,Color.Gray);
                _spriteBatch.DrawString(Font,men.meaning,men.pos,Color.White);
            }
            if (menu.ShowSettings)
            {
                foreach(SettingsRectangle men in menu.settings)
                {
                    _spriteBatch.Draw(texture,men.rec,men.color);
                    _spriteBatch.DrawString(Font,men.meaning,men.pos,Color.White);
                }
            }
            if (!lvlUp.UpgradeDone && menu.gamerun)
            {
                foreach(MenuRectangels men in lvlUp.LevelRecs)
                {
                    _spriteBatch.Draw(texture,men.rec,Color.Gray);
                    _spriteBatch.DrawString(Font,men.meaning,men.pos,Color.White);
                }
            }
            if(menu.GameOver){
                _spriteBatch.DrawString(Font,"Gameover",new Vector2(825,400),Color.Red);
            }
            _spriteBatch.DrawString(Font,""+du.HP,new Vector2(900,10),Color.White);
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
        
        if(menu.settings[0].set){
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
        else
        {
            return Mouse.GetState().Position.ToVector2()-new Vector2(900,500)+du.centrum;
        }

    }
}
