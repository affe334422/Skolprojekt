using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Skolprojekt.P_HjälpMedel
{
    public class MenuRectangels : MinRectangle
    {
        private string Meaning;
        private Vector2 Pos;
        public Vector2 pos{get=>Pos;}
        public MenuRectangels(string whatitdo,int x,int y, int width, int height): base(x, y, width, height)
        {
            Meaning = whatitdo;
            Pos=new Vector2((x-width/2)+3,(y-height/2)+3);
        }
        public MenuRectangels(String whatitdo,Vector2 xy,int width,int height) : base(xy, width, height)
        {
            Meaning = whatitdo;
            Pos=new Vector2((xy.X-width/2)+3,(xy.Y-height/2)+3);
        }
        public string meaning{get=>Meaning;}
        
    }
}