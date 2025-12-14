using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintusViki
{
    // Összeomlott falak ez  közepes költségű akadály
    public class Omles : Akadaly
    {
        // konstruktor
        public Omles(int koltseg = 3) : base(koltseg, "Összeomlott fal")
        {
        }
    }
}
