using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Skolprojekt.P_HjälpMedel
{
    public class MinRectangle
    {
        protected Rectangle rectangle;
        private Vector2 Centrum;
        public MinRectangle(int x, int y, int width,int height)
        {
            rectangle=new Rectangle(x-width/2,y-width/2,width,height);
            Centrum=new Vector2(x,y);
        }
        public float centrum_x
        {
            get => centrum.X; set
            {
                Centrum.X=value;
                rectangle.X=(int)Centrum.X-rectangle.Width/2;
            }
        }
        public float centrum_y
        {
            get => Centrum.Y; set
            {
                Centrum.Y=value;
                rectangle.Y=(int)Centrum.Y-rectangle.Height/2;
            }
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