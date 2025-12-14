using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintusViki
{
    // ez egy mezot ir le a labirintusban
    public class Mezo
    {

        public int Sor { get; set; }

        public int Oszlop { get; set; }

        //  ha ez a mező fal ...
        public bool Fal { get; set; }

        // A mező költsége 1 alap akadaly otbb
        public int Koltseg { get; set; }

        // konstruktor
        public Mezo(int sor, int oszlop)
        {
            Sor = sor;
            Oszlop = oszlop;
            Fal = false; 
            Koltseg = 1;
        }
    }
}
