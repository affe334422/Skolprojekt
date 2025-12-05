using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Skolprojekt.P_HjälpMedel
{
    public class SpawnFiender
    {
        protected List<BasFiender> Fiender = new List<BasFiender>(); //ska vara fiender sen.
        protected Vector2 Centrum = new Vector2(0,0);
        public List<BasFiender> fiender{get=>Fiender;}
        public void Clear()
        {
            Fiender.Clear();
        } 
        public SpawnFiender()
        {
            
        }
        public virtual void Update(Vector2 Centrum)
        {
            this.Centrum=Centrum;
            Fiender.ForEach(F=>F.Update(Centrum));
        }
        public void NewFiende()
        {
            int[] kords = Kordinats();
            Fiender.Add(new BasFiender(kords[0],kords[1],30,30));
        }
        private int[] Kordinats()
        {
            Random ran = new Random();
            int x = ran.Next((int)Centrum.X-1000,(int)Centrum.X+1001);
            int y = ran.Next((int)Centrum.Y-600,(int)Centrum.Y+601);
            if(ran.Next(0,2)==1){
                if (x > Centrum.X-900 && x < Centrum.X+900)
                {
                    if (ran.Next(0, 2) == 1)
                    {
                        y=ran.Next((int)Centrum.Y-600,(int)Centrum.Y-499);
                    }
                    else
                    {
                        y=ran.Next((int)Centrum.Y+500,(int)Centrum.Y+601);
                    }
                }
                else
                {
                    y=ran.Next((int)Centrum.Y-600,(int)Centrum.Y+601);
                }
            }
            else
            {
                if (y > Centrum.Y-500 && y < Centrum.Y+500)
                {
                    if (ran.Next(0, 2) == 1)
                    {
                        x=ran.Next((int)Centrum.X-1000,(int)Centrum.X-899);
                    }
                    else
                    {
                        x=ran.Next((int)Centrum.X+900,(int)Centrum.X+1001);
                    }
                }
                else
                {
                    x=ran.Next((int)Centrum.X-1000,(int)Centrum.X+1001);
                }
            }

            return new int[]{x,y};
        }
    }
}