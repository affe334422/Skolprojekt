using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Skolprojekt.FienderFolder;
using Skolprojekt.P_DuClasser;

namespace Skolprojekt.P_HjälpMedel
{
    public class SpawnFiender
    {
        protected List<BasFiender> Fiender = new List<BasFiender>(); //ska vara fiender sen.
        protected Vector2 Centrum;
        protected float Points = 0;
        protected Stopwatch Spawn = new Stopwatch();
        protected Random ran = new Random();
        protected float Cooldown = 5000; //ta bort
        public List<BasFiender> fiender{get=>Fiender;}
        protected float[] Wave;
        private float batchInterval = 5000; // 5 sec per batch
        private int batchIndex = 0;

        // % of the wave that each batch spawns
        private float[] batchDistribution = new float[] { 0.2f, 0.3f, 0.5f };
        public List<FiendeBullets> fiendebullets = new List<FiendeBullets>();
        public bool BatchDone = false;
        private List<BasFiender> bosslackys = new List<BasFiender>();
        public void Clear()
        {
            Fiender.Clear();
        } 
        public SpawnFiender(string wave, Du du)
        {
            Centrum = du.centrum;
            Wave = wave.Split(',').Select(float.Parse).ToArray();
            if (Wave[1] > 80)
            {
                batchDistribution = new float[]{0.1f,0.1f,0.1f,0.2f,0.2f,0.3f};
            }
            Spawn.Start();
            SpawnBatchEnemies(false);
        }
        public virtual void Update(Du du)
        {
            this.Points=du.Exp;
            this.Centrum=du.centrum;
            SpawnBatchEnemies(false);
            foreach(BasFiender F in Fiender)
            {
                if (F.rec.Intersects(du.rec))
                {
                    int h = du.HP;
                    du.HP-=F.HP;
                    F.HP-=h;
                    if(F.HP<=0){
                        F.Dead=true;
                    }
                }
            }
            foreach(BasFiender F in Fiender)
            {
                F.Update(Centrum);
                if(F is BomberFiende) // för att bombarna ska skjuta
                {
                    BomberFiende Bom = (BomberFiende)F;
                    if(Bom.CoolDown.ElapsedMilliseconds>1000){
                        //Bom.CoolDown.Restart();
                        if(ran.Next(0,4)==0){
                            Bom.CoolDown.Restart();
                            fiendebullets.Add(Bom.Shoot(Centrum));
                        }
                    }
                }
                if(F is Boss)
                {
                    Boss boss = (Boss)F;
                    if(boss.CoolDown.ElapsedMilliseconds>1000){
                        if(ran.Next(0,3)==0){
                            boss.CoolDown.Restart();
                            fiendebullets.AddRange(boss.ShootSpread());
                            bosslackys.AddRange(boss.SpwanLackys());
                        }
                    }
                }
            }
            foreach(FiendeBullets B in fiendebullets)
            {
                B.du=du;
                B.Update();
                B.BulletIsOut(Centrum);
            }
            for(int i = fiendebullets.Count - 1; i > -1; i--)
            {
                if (fiendebullets[i].Dead)
                {
                    fiendebullets.RemoveAt(i);
                }
            }
            
            FixCollisions();
            Fiender.AddRange(bosslackys);
            bosslackys.Clear();
            
        }

        public void SpawnBatchEnemies(bool skip)
        {
            if (batchIndex >= batchDistribution.Length){
                BatchDone = true;
                return; // All batches done
            }

            // Has 5 seconds passed?
            if (Spawn.ElapsedMilliseconds >= batchInterval||skip)
            {
                Spawn.Restart();

                // Spawn next batch
                for (int type = 0; type < Wave.Length; type++)
                {
                    int amountThisBatch = (int)(Wave[type] * batchDistribution[batchIndex]);

                    for (int i = 0; i < amountThisBatch; i++)
                        SpawnOneEnemy(type);
                }

                batchIndex++;
            }
        }

        private void SpawnOneEnemy(int type)
        {
            int[] kords = Kordinats();

            switch (type)
            {
                case 0:
                    Fiender.Add(new BasFiender(0.5f, 0, kords[0], kords[1], 30, 30));
                    break;

                case 1:
                    Fiender.Add(new BomberFiende(ran.Next(300, 500), 1, 2, kords[0], kords[1], 25, 25));
                    break;

                case 2:
                    Fiender.Add(new ScoutFiende(1.5f, 1, kords[0], kords[1], 15, 15));
                    break;

                case 3:
                    Fiender.Add(new Boss(1,3,kords[0],kords[1],50,50));
                    break;
            }
        }


        protected void NewFiende(float[] WaveE)
        {
            Random ran = new Random();
            // ändra antingen så det beror på lvl eller i våger. vågerna är till exemple int[]{4,5,0} så 4 av en 5 av en annan 0 av något. eller göra en text fil där varje rad läses ut och som då säger hur många av varje ska skapas och kanske vilken lvl. 
            for(int i=0;i<WaveE.Length;i++){
                for(int antal=0;antal<WaveE[i];antal++){
                    int[] kords = Kordinats();
                    if (i==2)
                    {
                        Fiender.Add(new ScoutFiende(1.5f,1,kords[0],kords[1],15,15));
                    }
                    else if (i==1)
                    {
                        Fiender.Add(new BomberFiende(ran.Next(300,500),1,2,kords[0],kords[1],25,25));
                    }else if(i==0){
                        Fiender.Add(new BasFiender(0.5f,0,kords[0],kords[1],30,30));
                    }
                }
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