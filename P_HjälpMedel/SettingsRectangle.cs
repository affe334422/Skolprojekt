using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Skolprojekt.P_HjälpMedel
{
    public class SettingsRectangle : MenuRectangels
    {
        public bool set = true;
        public Color color;
        public SettingsRectangle(Color color,string a, int x, int y, int width, int height) : base(a, x, y, width, height)
        {
            this.color = color;
        }
    }
}