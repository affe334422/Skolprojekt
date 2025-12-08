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
        protected float[] Max = { -5, 5 };
        protected float Friction = 0.9f;
        protected float Speed = 1;
        public bool Dead=false;
        protected float V;
        public float rotation{get=>V;}
        
        public BasFiender(float scale, int tex,int x, int y, int width, int height) : base(x, y, width, height)
        {
            Scale=scale;
            Tex=tex;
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
            V = (float)Math.Atan2(XY[1], XY[0]);
            Vel.X = Vel.X * Friction;
            Vel.Y = Vel.Y * Friction;
            Vel += new Vector2((float)Math.Cos(V) * Speed,(float)Math.Sin(V) * Speed);
            V=MathHelper.ToRadians(90)+(float)Math.Atan2(Vel.Y, Vel.X);
            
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
            
            centrum += Vel;
        }
        
    }
}