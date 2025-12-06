using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Skolprojekt.P_HjälpMedel
{
    public class SpawnFiender
    {
        protected List<BasFiender> Fiender = new List<BasFiender>(); //ska vara fiender sen.
        protected Vector2 Centrum = new Vector2(0,0);
        protected float Points = 0;
        protected Stopwatch Spawn = new Stopwatch();
        protected float Cooldown = 200; //ändra beroende på level eller poäng
        public List<BasFiender> fiender{get=>Fiender;}
        public void Clear()
        {
            Fiender.Clear();
        } 
        public SpawnFiender()
        {
            Spawn.Start();
        }
        public virtual void Update(Vector2 Centrum,float Points)
        {
            this.Points=Points;
            this.Centrum=Centrum;
            Fiender.ForEach(F=>F.Update(Centrum));
            FixCollisions();
            if (Spawn.ElapsedMilliseconds > Cooldown)
            {
                Spawn.Restart();
                NewFiende();
                
            }
        }
        protected void NewFiende()
        {
            int[] kords = Kordinats();
            Random ran = new Random();
            int whatF = ran.Next(0,(int)Points); 
            // ändra antingen så det beror på lvl eller i våger. 
            // vågerna är till exemple int[]{4,5,0} så 4 av en 5 av en annan 0 av något. 
            // eller göra en text fil där varje rad läses ut och som då säger hur många av varje ska skapas och kanske vilken lvl.
            if (whatF <Points/3)
            {
                Fiender.Add(new ScoutFiende(1.5f,1,kords[0],kords[1],15,15));
            }else{
                Fiender.Add(new BasFiender(0.5f,0,kords[0],kords[1],30,30));
            }
        }
        protected int[] Kordinats()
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
        protected void FixCollisions()
        {
            for (int i = 0; i < Fiender.Count; i++)
            {
                for (int j = i + 1; j < Fiender.Count; j++)
                {
                    

                    if (!Fiender[i].rec.Intersects(Fiender[j].rec)) continue;
                    // Räkna ut överlapp
                    int overlapX = Math.Min(Fiender[i].rec.Right, Fiender[j].rec.Right) - Math.Max(Fiender[i].rec.Left, Fiender[j].rec.Left);
                    int overlapY = Math.Min(Fiender[i].rec.Bottom, Fiender[j].rec.Bottom) - Math.Max(Fiender[i].rec.Top, Fiender[j].rec.Top);

                    // Putta isär i minsta riktningen
                    if (overlapX < overlapY)
                    {
                        // putta horisontellt
                        if (Fiender[i].centrum.X < Fiender[j].centrum.X)
                        {
                            Fiender[i].centrum_x -= overlapX / 2f;
                            Fiender[j].centrum_x += overlapX / 2f;
                        }
                        else
                        {
                            Fiender[i].centrum_x += overlapX / 2f;
                            Fiender[j].centrum_x -= overlapX / 2f;
                        }
                    }
                    else
                    {
                        // putta vertikalt
                        if (Fiender[i].centrum.Y < Fiender[j].centrum.Y)
                        {
                            Fiender[i].centrum_y -= overlapY / 2f;
                            Fiender[j].centrum_y += overlapY / 2f;
                        }
                        else
                        {
                            Fiender[i].centrum_y += overlapY / 2f;
                            Fiender[j].centrum_y -= overlapY / 2f;
                        }
                    }
                }
            }
        }
    }
}