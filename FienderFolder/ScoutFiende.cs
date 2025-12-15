using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Skolprojekt.P_HjälpMedel
{
    public class ScoutFiende : BasFiender
    {
        public ScoutFiende(float scale,int Tex,int x,int y,int width,int height) : base(scale,Tex,x,y,width,height)
        {
            Max = 14;
            Friction = 0.998f; // fin slipa det sen.
        }
        public ScoutFiende(float scale,int Tex,Vector2 xy,int width,int height):base(scale, Tex, xy, width, height)
        {
            Max=14;
            Friction = 0.998f;
        }
        public ScoutFiende(float scale,int Tex,float Vinkel,Vector2 xy,int width,int height):base(scale, Tex, xy, width, height)
        {
            Max=14;
            Friction = 0.998f;
            V = Vinkel;
            Vel = new Vector2((float)Math.Cos(V)*14,(float)Math.Sin(V)*14);
        }
    }
}