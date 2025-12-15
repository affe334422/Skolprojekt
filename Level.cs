using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Skolprojekt.P_DuClasser;
using Skolprojekt.P_HjälpMedel;

namespace Skolprojekt
{
    public class Level
    {
        public List<MenuRectangels> LevelRecs = new List<MenuRectangels>();
        private Du du;
        private string[] whatitdo = {"Antal Skot","Spridning på skot","Penetrering","Avfyringshastighet","Upplocknings radie","Max hastighet"};
        private Vector2[] vecs = {new Vector2(450,500),new Vector2(900,500),new Vector2(1350,500)};
        private bool Click = true;
        public bool UpgradeDone = false;
        public Level(Du du)
        {
            this.du=du;
            Random ran = new Random();
            int[] uppgrade = {ran.Next(0,6),ran.Next(0,6),ran.Next(0,6)};
            for(int i = 0; i < 3; i++)
            {
                LevelRecs.Add(new MenuRectangels(whatitdo[uppgrade[i]],vecs[i],120*2,120*3));
            }
        }
        public void Update()
        {
            MouseState mstate = Mouse.GetState();
            MinRectangle mm = new MinRectangle(mstate.X,mstate.Y,10,10);
            foreach(MenuRectangels min in LevelRecs)
            {
                if (min.meaning=="Antal Skot"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                {
                    Click = false;
                    du.Upgrades[0]++;
                    UpgradeDone = true;
                    break;
                }else if(min.meaning=="Spridning på skot"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                {
                    Click = false;
                    du.Upgrades[2]--;
                    UpgradeDone = true;
                    break;
                }else if(min.meaning=="Penetrering"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                {
                    Click = false;
                    du.Upgrades[3]++;
                    UpgradeDone = true;
                    break;
                }else if(min.meaning=="Avfyringshastighet"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                {
                    Click = false;
                    du.Upgrades[4]-=20;
                    UpgradeDone = true;
                    break;
                }else if(min.meaning=="Upplocknings radie"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                {
                    Click = false;
                    du.Upgrades[5]+=20;
                    UpgradeDone = true;
                    break;
                }else if(min.meaning=="Max hastighet"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                {
                    Click = false;
                    du.Upgrades[6]++;
                    UpgradeDone = true;
                    break;
                }
            }
            if (mstate.LeftButton == ButtonState.Released)
            {
                Click = true;
            }
        }
    }
}