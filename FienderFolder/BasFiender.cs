using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Skolprojekt.P_DuClasser;

namespace Skolprojekt.P_HjälpMedel
{
    public class BasFiender : MinRectangle
    {
        public Vector2 Vel = new Vector2(0,0);
        public int Tex;
        public float Scale;
        protected float Max = 5 ;
        protected float Friction = 0.9f;
        protected float Speed = 1;
        public int HP;
        public bool Dead=false;
        protected float V;
        protected float Rotation;
        public float rotation{get=>Rotation;}
        
        public BasFiender(float scale, int tex,int x, int y, int width, int height) : base(x, y, width, height)
        {
            Scale=scale;
            Tex=tex;
            HP=1;
        }
        public BasFiender(float scale,int tex,Vector2 xy,int width,int height) : base(xy, width, height)
        {
            Scale=scale;
            Tex=tex;
            HP=1;
        }
        public virtual void Update(Vector2 Target)
        {
            Move(Target);
        }
        protected virtual void Move(Vector2 Target)
        {
            float[] XY = {0,0};
            XY[0] = Target.X - centrum.X;
            XY[1] = Target.Y - centrum.Y; 
            V = (float)Math.Atan2(XY[1], XY[0]); // räknar ut vinklen som den ska färdas i för att träffa
            Vel.X = Vel.X * Friction;
            Vel.Y = Vel.Y * Friction;
            Vel += new Vector2((float)Math.Cos(V) * Speed,(float)Math.Sin(V) * Speed); // så att den rör sig mot target
            Rotation=MathHelper.ToRadians(90)+(float)Math.Atan2(Vel.Y, Vel.X); // för att vrida
            
            double Vink = Math.Atan2(Vel.Y,Vel.X);
            double Hyp = Math.Pow(Math.Pow(Vel.X,2)+Math.Pow(Vel.Y,2),0.5);
            if(Hyp > Max){
                Vel.X = (float)(Max *Math.Cos(Vink));
                Vel.Y = (float)(Max *Math.Sin(Vink));
            }
            centrum += Vel;
        }
        
    }
}