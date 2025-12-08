using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Skolprojekt.P_DuClasser;

namespace Skolprojekt.FienderFolder
{
    public class FiendeBullets : Bas_Bullet
    {
        private Du Du;
        public Du du{set=>Du=value;}
        public FiendeBullets(int Sprite, int pirce,Vector2 Start,Vector2 riktning) : base(Sprite,pirce,Start,riktning)
        {
            
        }

        public override void Update()
        {
            if (Du.rec.Intersects(rec))
            {
                Du.HP--;
                Pirce--;
                if(Pirce<=0){
                    Dead=true;
                }
            }
            centrum+=Riktning;
        }
    }
}