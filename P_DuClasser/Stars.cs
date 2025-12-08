using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Skolprojekt.P_HjälpMedel;

namespace Skolprojekt.P_DuClasser
{
    public class Stars : MinRectangle
    {
        protected float Scale;
        public float scale{get=>Scale;}
        protected float Rotation;
        public float R{get=>Rotation;}
        public Stars(): base(0, 0, 2, 2)
        {
            Random ran = new Random();
            centrum_x=ran.Next(-2000,2001);
            centrum_y=ran.Next(-2000,2001);
            Scale=ran.Next(3,10)/10;
            Rotation=MathHelper.ToRadians(ran.Next(0,361));
        }
        static Random ran = new Random();

        public void Update(Vector2 Origo)
        {
            // ---- X-Wrap ----
            if (centrum.X < Origo.X - 2000 || centrum.X > Origo.X + 2000)
            {
                int offsetX;

                // Vi spawna UTANFÖR synliga skärmen
                if (ran.Next(0, 2) == 0)
                {
                    // Vänster sida (men inte inuti synliga skärmen)
                    offsetX = ran.Next(-2000, -1900);
                }
                else
                {
                    // Höger sida (men inte inuti synliga skärmen)
                    offsetX = ran.Next(1900, 2001);
                }

                centrum_x = Origo.X + offsetX;

                Rotation = MathHelper.ToRadians(ran.Next(0, 361));
                Scale = ran.Next(3, 10) / 10f;
            }

            // ---- Y-Wrap ----
            if (centrum.Y < Origo.Y - 2000 || centrum.Y > Origo.Y + 2000)
            {
                int offsetY;

                if (ran.Next(0, 2) == 0)
                {
                    // Nedanför (inte inom synliga höjd)
                    offsetY = ran.Next(-2000, -1900);
                }
                else
                {
                    // Ovanför (inte inom synliga höjd)
                    offsetY = ran.Next(1900, 2001);
                }

                centrum_y = Origo.Y + offsetY;

                Rotation = MathHelper.ToRadians(ran.Next(0, 361));
                Scale = ran.Next(3, 10) / 10f;
            }
        }


    }
}