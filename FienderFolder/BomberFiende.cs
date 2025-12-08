using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Skolprojekt.FienderFolder;
using Skolprojekt.P_DuClasser;

namespace Skolprojekt.P_HjälpMedel
{
    public class BomberFiende : BasFiender
    {
        protected float Radie;
        public Stopwatch CoolDown = new Stopwatch();
        
        public BomberFiende(float radie,float scale, int tex, int x, int y, int width, int height) : base(scale, tex, x, y, width, height)
        {
            Radie = radie;
            Speed = 2;
            Max[0]=-10;
            Max[1]=10;
            CoolDown.Start();
        }
        public override void Update(Vector2 Target)
        {
            Move(Target);
        }
        protected override void Move(Vector2 Target)
        {
            float[] XY = {0,0};
            XY[0] = Target.X - centrum.X;
            XY[1] = Target.Y - centrum.Y;
            V = (float)Math.Atan2(XY[1], XY[0]);
            Vector2 Aim = new Vector2(Target.X-(float)Math.Cos(V)*Radie,Target.Y-(float)Math.Sin(V)*Radie);
            XY[0] = Aim.X - centrum.X;
            XY[1] = Aim.Y - centrum.Y;
            float newV = (float)Math.Atan2(XY[1], XY[0]);
            Vel += new Vector2((float)Math.Cos(newV) * Speed,(float)Math.Sin(newV) * Speed);
            V+=MathHelper.ToRadians(90);
            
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
            
            if (10 > Math.Pow(Math.Pow(XY[0], 2) + Math.Pow(XY[1], 2), 0.5))
            {
                Vel.X = Vel.X * 0.3f;
                Vel.Y = Vel.Y * 0.3f;
            }
            else
            {
                Vel.X = Vel.X * Friction;
                Vel.Y = Vel.Y * Friction;
            }
            centrum += Vel;
            
        }
        public virtual FiendeBullets Shoot(Vector2 Target)
        {
            float[] XY = {0,0};
            XY[0] = Target.X - centrum.X;
            XY[1] = Target.Y - centrum.Y;
            double V = Math.Atan2(XY[1], XY[0]);
            Vector2 Riktning = new Vector2((float)Math.Cos(V),(float)Math.Sin(V));
            return new FiendeBullets(1,1,centrum, Riktning * 3);
        }
    }
}