using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Skolprojekt.P_HjälpMedel;

namespace Skolprojekt.P_DuClasser
{
    public class Du : MinRectangle
    {
        protected KeyboardState kstate;
        public Texture2D Ship;
        public float Rotation = 0;
        protected Vector2 Vel = new Vector2(0,0);
        public int HP = 10; // ändra kanske.
        protected bool Space;
        protected float Friction = 0.9f;
        public float Exp = 0;
        protected int[] Max = {-10,10};
        protected int[] BasLevels = {0,10,12,1,500,100};
        public int[] Baslevels{get=>BasLevels;}
        public int[] Upgrades = {0,10,12,1,500,100};// {antal skot,hastighet på skot,vinkel på nya skot}
        protected List<Bas_Bullet> Mag = new List<Bas_Bullet>();
        public List<Bas_Bullet> mag{get=>Mag;set=>Mag=value;}
        public Du(Texture2D Ship, int width, int height) : base(0, 0, width, height)
        {
            this.Ship = Ship;
        }
        public virtual void Update(List<Experianse> Exps)
        {
            Move();
            foreach(Experianse ex in Exps)
            {
                if (rec.Intersects(ex.rec))
                {
                    Exp+=ex.exp;
                    ex.Remove=true;
                }
            }
            Mag.ForEach(B=>B.BulletIsOut(centrum));
            for(int i = Mag.Count - 1; i > -1; i--)
            {
                if (Mag[i].Dead)
                {
                    Mag.RemoveAt(i);
                }
            }
        }
        protected virtual void Move()
        {
            kstate = Keyboard.GetState();
            if (kstate.IsKeyUp(Keys.A) && kstate.IsKeyUp(Keys.D)||kstate.IsKeyDown(Keys.A)&&kstate.IsKeyDown(Keys.D)){ 
                Vel.X *= Friction;
                if (Vel.X < 1 && -1 < Vel.X)
                {
                    Vel.X = 0;
                }
            }
            else if (kstate.IsKeyDown(Keys.A))
            {
                Vel.X -= 1;
                if(Vel.X>0){
                    Vel.X*=Friction;
                }
            }
            else if (kstate.IsKeyDown(Keys.D))
            {
                Vel.X += 1;
                if(Vel.X<0){
                    Vel.X*=Friction;
                }
            }
            if (kstate.IsKeyUp(Keys.W) && kstate.IsKeyUp(Keys.S)||kstate.IsKeyDown(Keys.W) && kstate.IsKeyDown(Keys.S)){ 
                Vel.Y *= Friction;
                if (Vel.Y < 1 && -1 < Vel.Y)
                {
                    Vel.Y = 0;
                }
            }
            else if (kstate.IsKeyDown(Keys.W))
            {
                Vel.Y -= 1;
                if(Vel.Y>0){
                    Vel.Y*=Friction;
                }
            }
            else if (kstate.IsKeyDown(Keys.S))
            {
                Vel.Y += 1;
                if(Vel.Y<0){
                    Vel.Y*=Friction;
                }
            }
            
            if (Vel.Y > Max[1])
            {
                Vel.Y = Max[1];
            }
            else if (Vel.Y < Max[0])
            {
                Vel.Y = Max[0];
            }
            if (Vel.X > Max[1])
            {
                Vel.X = Max[1];
            }
            else if (Vel.X < Max[0])
            {
                Vel.X = Max[0];
            }

            if (Vel.X == 0 && Vel.Y == 0){}
            else{
                Rotation = (float)Math.Atan2(Vel.Y,Vel.X)+MathHelper.ToRadians(90);
            }
            centrum += Vel;
        }
        public virtual void Shoot(Vector2 Target)
        {
            Random ran = new Random();
            float[] XY = {0,0};
            XY[0] = Target.X - centrum.X;
            XY[1] = Target.Y - centrum.Y;
            double V = Math.Atan2(XY[1], XY[0]);
            double Spread = MathHelper.ToRadians(Upgrades[2]);
            float amount = 1+2*Upgrades[0];
            for(int i = 0; i < amount; i++)
            {
                // t går från -1 till +1
                float t = i - (amount/2-0.5f);

                // Vinkel för just denna kula
                double angle = V + t * Spread;

                // Riktning
                Vector2 Riktning = new Vector2((float)Math.Cos(angle),(float)Math.Sin(angle));

                // Lägg till kula
                Mag.Add(new Bas_Bullet(0,Upgrades[3],centrum, Riktning * Upgrades[1]));
            }
        }   
    }
}