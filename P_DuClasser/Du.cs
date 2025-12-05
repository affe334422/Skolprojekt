using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Skolprojekt.P_HjälpMedel;

namespace Skolprojekt.P_DuClasser
{
    public class Du : MinRectangle
    {
        protected KeyboardState kstate;
        protected Vector2 Vel = new Vector2(0,0);
        protected bool Space;
        protected float Friction = 0.9f;
        protected int[] Max = {-200,200};
        protected List<Bas_Bullet> Mag = new List<Bas_Bullet>();
        public List<Bas_Bullet> mag{get=>Mag;set=>Mag=value;}
        public Du(int x,int y, int width, int height) : base(x, y, width, height)
        {
            
        }
        public virtual void Update()
        {
            Move();
        }
        protected virtual void Move()
        {
            kstate = Keyboard.GetState();
            if (kstate.IsKeyUp(Keys.A) && kstate.IsKeyUp(Keys.D)){ 
                Vel.X *= Friction;
                if (Vel.X < 1 && -1 < Vel.X)
                {
                    Vel.X = 0;
                }
            }
            if (kstate.IsKeyUp(Keys.W) && kstate.IsKeyUp(Keys.S)){ 
                Vel.Y *= Friction;
                if (Vel.Y < 1 && -1 < Vel.Y)
                {
                    Vel.Y = 0;
                }
            }
            if (kstate.IsKeyDown(Keys.A))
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
            if (kstate.IsKeyDown(Keys.W))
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
            
            /*if (X < -Width)
            {
                X = 1800;
            }
            else if (X > 1800)
            {
                X = -Width;
            }
            if (Y < -Height)
            {
                Y = 1000;
            }
            else if (Y > 1000)
            {
                Y = -Height;
            }
            */
            centrum += Vel;
        }
        public virtual void Shoot(Vector2 Target)
        {
            Mag.Add(new Bas_Bullet(centrum,Target,10));// ändra 1 till något som du kan öka
        }
        
    }
}