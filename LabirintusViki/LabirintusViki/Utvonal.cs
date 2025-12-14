using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintusViki
{
    
    //tartalmazza a mezők listáját hogy melyik mezőkön kell végigmenni és a teljes költséget
    public class Utvonal
    {
        // Az útvonal mezőinek listája eleejtol a vegeig
        public List<Mezo> Mezok { get; set; }

        // Az útvonal teljes költsége akadalyok koltsegeinek osszege
        public int Koltseg { get; set; }

        // kontruktor
        public Utvonal(List<Mezo> mezok, int koltseg)
        {
            Mezok = mezok;
            Koltseg = koltseg;
        }
    }
}
