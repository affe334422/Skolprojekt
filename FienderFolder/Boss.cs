using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Skolprojekt.P_HjälpMedel;

namespace Skolprojekt.FienderFolder
{
    public class Boss : BasFiender
    {
        public Stopwatch CoolDown = new Stopwatch();

        public Boss(float scale, int tex,int x, int y, int width, int height) : base(scale,tex,x,y,width,height)
        {
            CoolDown.Start();
            HP=100;
        }
        public Boss(float scale, int tex,Vector2 xy, int width, int height) : base(scale,tex,xy,width,height)
        {
            CoolDown.Start();
            HP=100;
        }

        public override void Update(Vector2 Target)
        {
            Move(Target);
        }

        public List<BasFiender> SpwanLackys()
        {
            List<BasFiender> ff = new List<BasFiender>();
            int fiendeCount = 4;
            Random ran = new Random();
            for(int i = 0; i < fiendeCount; i++)
            {
                ff.Add(new ScoutFiende(1.5f, 1,MathHelper.ToRadians(ran.Next(0,360)),centrum, 15, 15));
            }
            return ff;
        }

        public List<FiendeBullets> ShootSpread()
        {
            List<FiendeBullets> bullets = new List<FiendeBullets>();
            int bulletCount = 5;
            float spacing = 3f;
            Vector2 line = new Vector2((float)Math.Cos(V+MathHelper.ToRadians(90))*-10,(float)Math.Sin(V-MathHelper.ToRadians(90))*10);
            float startOffset = -(bulletCount - 1) / 2f;
            for (int i = 0; i < bulletCount; i++)
            {
                float offset = (startOffset + i) * spacing;
                Vector2 spawnPos = centrum + line * offset;
                bullets.Add(new FiendeBullets(1,1,spawnPos, V));
            }
            return bullets;
        }

        protected override void Move(Vector2 Target)
        {
            float[] XY = {0,0};
            XY[0] = Target.X - centrum.X;
            XY[1] = Target.Y - centrum.Y;
            float aimV = (float)Math.Atan2(XY[1], XY[0]);
            float turnSpeed = 0.03f; // radians per frame (adjust)

            float delta = MathHelper.WrapAngle(aimV - V);
            V += MathHelper.Clamp(delta, -turnSpeed, turnSpeed);
            Vel += new Vector2((float)Math.Cos(V) * Speed,(float)Math.Sin(V) * Speed);
            double distance = Math.Pow(Math.Pow(XY[0],2)+Math.Pow(XY[1],2),0.5);
            if (distance > 1000) // om den är längre än 500 pixlar ifrån så får den en speed boost, och ny max hastighet
            {
                Max=100;
            }
            else if(distance>700){
                Vel*=Friction;
            }
            else
            {
                Max=5;
            }
            double Hyp = Math.Pow(Math.Pow(Vel.X,2)+Math.Pow(Vel.Y,2),0.5);
            if(Hyp > Max){
                Vel.X = (float)(Max *Math.Cos(V));
                Vel.Y = (float)(Max *Math.Sin(V));
            }
            Rotation=MathHelper.ToRadians(90)+(float)Math.Atan2(Vel.Y, Vel.X);
            centrum += Vel;
        }

        // dreadnought
        // ändra så den vrider sig långsammare. typ dens
        // den kan spawna nya fiender , vilken vet jag inte än, förmodligen scout.
        // implementera hp sen.

    }
}