using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintusViki
{
    // Mély gödör magasabb költségű akadály
    public class Godor : Akadaly
    {
        // konstruktor
        public Godor(int koltseg = 5) : base(koltseg, "Mély gödör")
        {
        }
    }
}
