using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Skolprojekt.P_HjälpMedel;

namespace Skolprojekt
{
    public class Menu
    {
        private List<MenuRectangels> MenuRecs = new List<MenuRectangels>();
        private List<SettingsRectangle> Settings = new List<SettingsRectangle>();
        private MenuRectangels m1 = new MenuRectangels("Start",900,500,80,40); // start
        private MenuRectangels m2 = new MenuRectangels("Settings",900,700,120,40); // settnings
        private SettingsRectangle s1 = new SettingsRectangle(Color.Red,"Aim at mouse",900,500,200,40); // 
        private SettingsRectangle s2 = new SettingsRectangle(Color.Gray,"Back",900,700,80,40); // 
        private MenuRectangels g2 = new MenuRectangels("Pause",1700,50,100,50); // pause
        private MouseState mstate;
        private bool Click = true;
        private bool GameRun = false;
        public bool GameOver = false;
        public bool gamerun{
            get=>GameRun;
            set
            {
                GameRun=false;
                MenuRecs.Clear();
                MenuRecs.Add(m1); 
                MenuRecs.Add(m2); 
                Settings.Add(s1);
                Settings.Add(s2);
            }
        }
        public bool ShowSettings = false;
        public List<MenuRectangels> menus{get=>MenuRecs;}
        public List<SettingsRectangle> settings{get=>Settings;}

        public Menu()
        {
            MenuRecs.Add(m1); 
            MenuRecs.Add(m2); 
            Settings.Add(s1);
            Settings.Add(s2);
            
        }
        public void Update()
        {
            mstate = Mouse.GetState();
            MinRectangle mm = new MinRectangle(mstate.X,mstate.Y,10,10);
            foreach(MenuRectangels min in MenuRecs)
            {
                if (min.meaning=="Start"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                {
                    Click = false;
                    GameRun=true;
                    GameOver=false;
                    MenuRecs.Clear();
                    MenuRecs.Add(g2);
                    break;
                }else if(min.meaning=="Settings"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                {
                    Click=false;
                    ShowSettings = true;
                    menus.Clear();
                    break;
                }
                if (min.meaning=="Pause"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                {
                    Click = false;
                    GameRun=false;
                    MenuRecs.Clear();
                    MenuRecs.Add(m1);
                    MenuRecs.Add(m2);
                    break;
                }
            }
            if(ShowSettings){
                foreach(SettingsRectangle min in Settings)
                {
                    if (min.meaning=="Aim at mouse"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                    {
                        Click = false;
                        if (min.set)
                        {
                            min.set=false;
                            min.color = Color.Green;
                        }else{
                            min.set=true;
                            min.color = Color.Red;
                        }
                    }
                    if (min.meaning=="Back"&&mm.rec.Intersects(min.rec) && mstate.LeftButton == ButtonState.Pressed && Click)
                    {
                        Click = false;
                        ShowSettings = false;
                        MenuRecs.Add(m1);
                        MenuRecs.Add(m2);
                        break;
                    }

                }
            }

            if (mstate.LeftButton == ButtonState.Released)
            {
                Click = true;
            }
        }

    }
}