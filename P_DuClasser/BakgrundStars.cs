using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Skolprojekt.P_DuClasser
{
    public class BakgrundStars
    {
        protected List<Stars> stars = new List<Stars>();
        public Texture2D StarTexture;
        public List<Stars> GetStars{get=>stars;}
        public void Update(Vector2 Origo)
        {
            stars.ForEach(S=>S.Update(Origo));
        }
        public BakgrundStars(int antal)
        {
            for(int i = 0; i < antal; i++)
            {
                stars.Add(new Stars());
            }
        }
    }
}