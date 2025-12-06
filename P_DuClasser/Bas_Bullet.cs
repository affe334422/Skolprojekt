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
        public float Rotation;
        public bool Dead = false;
        protected int Pirce;
        public Bas_Bullet(int pirce,Vector2 Start,Vector2 riktning) : base((int)Start.X,(int)Start.Y,10,10)
        {
            Pirce=pirce;
            Riktning=riktning;
            Rotation=(float)Math.Atan2(riktning.Y,riktning.X);
        }
        public virtual void Update(List<BasFiender> Fiender)
        {
            foreach(BasFiender F in Fiender)
            {
                if (F.rec.Intersects(rec)&&!F.Dead)
                {
                    F.Dead = true;
                    Pirce--;
                    if(Pirce<=0){
                        Dead=true;
                    }
                    break;
                }
            }
            centrum+=Riktning;
        }
        public void BulletIsOut(Vector2 Origo)
        {
            if (centrum.X < -2200+Origo.X || centrum.X > 2200+Origo.X)
            {
                Dead=true;
            }else if (centrum.Y < -1800+Origo.Y || centrum.Y > 1800+Origo.Y)
            {
                Dead=true;
            }
        }
    
    }
}