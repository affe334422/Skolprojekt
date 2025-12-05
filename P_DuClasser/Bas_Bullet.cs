using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Skolprojekt.P_HjälpMedel;

namespace Skolprojekt.P_DuClasser
{
    public class Bas_Bullet : MinRectangle
    {
        protected Vector2 Riktning;
        protected float BulSpeed;
        public Bas_Bullet(Vector2 Start,Vector2 Target,float Speed) : base((int)Start.X,(int)Start.Y,10,10)
        {
            BulSpeed=Speed;
            float[] XY = {0,0};
            XY[0] = Target.X - Start.X;
            XY[1] = Target.Y - Start.Y;
            double V = Math.Atan2(XY[1], XY[0]);
            Riktning = new Vector2((float)Math.Cos(V)*BulSpeed, (float)Math.Sin(V)*BulSpeed);
        }
        public virtual void Update()
        {
            centrum+=Riktning;
        }
    }
}