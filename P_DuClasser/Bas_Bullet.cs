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
        public float  Max = 15;
        protected int Pirce;
        public int Sprite;
        private List<BasFiender> Fiender = new List<BasFiender>();
        public List<BasFiender> fiender{set=>Fiender=value;}
        public Bas_Bullet(int Sprite, int pirce,Vector2 Start,double riktning) : base((int)Start.X,(int)Start.Y,10,10)
        {
            Pirce=pirce;
            this.Sprite = Sprite;
            Riktning=new Vector2((float)Math.Cos(riktning)*Max,(float)Math.Sin(riktning)*Max);
            Rotation=(float)riktning;
        }
        public virtual void Update()
        {
            foreach(BasFiender F in Fiender)
            {
                if (F.rec.Intersects(rec)&&!F.Dead)
                {
                    F.HP-=Pirce;
                    Pirce--;
                    if(Pirce<=0){
                        Dead=true;
                    }
                    if (F.HP <= 0)
                    {
                        F.Dead=true;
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