using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintusViki
{
    // Csapdaajtó közepes költségű akadály
    public class Csapdaajto : Akadaly
    {
        // konstruktor
        public Csapdaajto(int koltseg = 4) : base(koltseg, "Csapdaajtó")
        {
        }
    }
}
