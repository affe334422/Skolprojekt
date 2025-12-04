using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Skolprojekt.P_HjälpMedel
{
    public class MinRectangle
    {
        private Rectangle rectangle;
        private Vector2 Centrum;
        public MinRectangle(int x, int y, int width,int height)
        {
            rectangle=new Rectangle(x,y,width,height);
            Centrum=new Vector2(x+width/2,y+height/2);
        }
        public Rectangle rec{get=>rectangle;}
        public Vector2 centrum{
            get=>Centrum;
            set{
                Centrum=value;
                rectangle.X=(int)(Centrum.X-rectangle.Width/2);
                rectangle.Y=(int)(Centrum.Y-rectangle.Height/2);
            }
        }
    }
}