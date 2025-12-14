using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintusViki
{
    // Alaposztály az akadályoknak minden akadálynak van költsége
    public class Akadaly
    {
        // az akadály költsége 
        public int Koltseg { get; set; }

        // az akadály neve
        public string Nev { get; protected set; }

        // konstruktor
        public Akadaly(int koltseg, string nev)
        {
            Koltseg = koltseg;
            Nev = nev;
        }

        // Elhelyezi az akadályt egy mezőn 
        public virtual void Elhelyez(Mezo mezo)
        {
            mezo.Koltseg = Koltseg;
            // biztosítjuk hogy az akadály nem fal, át lehet rajta menni
            mezo.Fal = false;
        }
    }
}
