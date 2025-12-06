using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Skolprojekt.P_HjälpMedel
{
    public class Experianse : MinRectangle
    {
        protected float Exp;
        protected Vector2 vel = new Vector2(0,0);
        protected float Friction = 0.95f;
        public bool Remove = false;
        
        public float exp{get=>Exp;}
        public Experianse(Vector2 Start,float exp) : base((int)Start.X,(int)Start.Y,(int)exp,(int)exp)
        {
            Exp=exp;
        }
        public void Magnetic(Vector2 Origo, bool Magnet,int Drag)
        {
            float x = Origo.X - centrum.X;
            float y = Origo.Y - centrum.Y;
            double hyp = Math.Pow(Math.Pow(x,2)+Math.Pow(y,2),0.5);
            if (Magnet||hyp<Drag)
            {
                double V = Math.Atan2(y, x);
                vel+= new Vector2((float)(Math.Cos(V)*4),(float)(Math.Sin(V)*4));
                Friction=0.5f;
            }else{
                Friction=0.95f;
            }
            centrum+=vel;
            vel.X*=Friction;
            vel.Y*=Friction;
        }
    }
}