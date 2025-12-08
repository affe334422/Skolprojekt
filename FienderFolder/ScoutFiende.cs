using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Skolprojekt.P_HjälpMedel
{
    public class ScoutFiende : BasFiender
    {
        public ScoutFiende(float scale,int Tex,int x,int y,int width,int height) : base(scale,Tex,x,y,width,height)
        {
            Max[0] = -14;
            Max[1] = 14;
            Friction = 0.998f; // fin slipa det sen.
        }
    }
}