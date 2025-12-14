using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintusViki
{
    public class Labirintus
    {
        // labirintus magassága 
        public int Magassag { get; private set; }

        //  labirintus szélessége 
        public int Szelesseg { get; private set; }

        // matrixunk a mezo
        public Mezo[,] Racs { get; private set; }

        public Mezo Bejarat { get; private set; }

        // kijáratok listája
        public List<Mezo> Kijaratok { get; private set; }

        // konstruktor
        public Labirintus(int magassag, int szelesseg)
        {
            Magassag = magassag;
            Szelesseg = szelesseg;
            Racs = new Mezo[Magassag, Szelesseg];
            Kijaratok = new List<Mezo>();

            // létrehozzuk az összes mezőt
            for (int sor = 0; sor < Magassag; sor++)
            {
                for (int oszlop = 0; oszlop < Szelesseg; oszlop++)
                {
                    Racs[sor, oszlop] = new Mezo(sor, oszlop);
                }
            }

            // kigeneráljuk a labirintust
            GeneralLabirintus();
        }

        // backstrackel
        private void GeneralLabirintus()
        {
            Random rnd = new Random();

            for (int sor = 0; sor < Magassag; sor++)
            {
                for (int oszlop = 0; oszlop < Szelesseg; oszlop++)
                {
                    // külso falak
                    if (sor == 0 || sor == Magassag - 1 || oszlop == 0 || oszlop == Szelesseg - 1)
                    {
                        Racs[sor, oszlop].Fal = true;
                    }
                    else
                    {
                        // Belső mezők először minden második mezot falnak tezsunk
                       // majd a backtracking kinyitja uresse
                        Racs[sor, oszlop].Fal = true;
                    }
                }
            }

            // Bejárat a bal oldalon 
            int bejaratSor = Magassag / 2;
            Racs[bejaratSor, 0].Fal = false;
            Bejarat = Racs[bejaratSor, 0];

            // backtrackel generáljuk a labirintust
            bool[,] latogatott = new bool[Magassag, Szelesseg];
            
            // kinyitjuk a bejárat melletti belső mezőt
            if (Szelesseg > 1)
            {
                Racs[bejaratSor, 1].Fal = false;
            }
            
            // backtrack 
            if (Szelesseg > 1)
            {
                BacktrackingLabirintus(bejaratSor, 1, latogatott, rnd);
            }

            // kijáratok generálása
            int maxKijaratok = Math.Max(1, (int)(Szelesseg * 0.2));
            
            List<int> kijaratSorok = new List<int>();
            int probalkozasok = 0;
            int maxProbalkozasok = (Magassag - 2) * 20; 

            while (kijaratSorok.Count < maxKijaratok && probalkozasok < maxProbalkozasok)
            {
                int kijaratSor = rnd.Next(1, Magassag - 1);
                if (!kijaratSorok.Contains(kijaratSor))
                {
                    kijaratSorok.Add(kijaratSor);
                }
                probalkozasok++;
            }

            // biztositun klegalabb egy kijaraott
            if (kijaratSorok.Count == 0)
            {
                kijaratSorok.Add(Magassag / 2);
            }

           // mindenkijarat elérheto legyen lehát el lehessen addig biztosan jutni
            foreach (int kijaratSor in kijaratSorok)
            {
                // kinyitjuk a kijáratot és a melletti belső mezőt
                if (Szelesseg > 2)
                {
                    Racs[kijaratSor, Szelesseg - 2].Fal = false;
                }
                Racs[kijaratSor, Szelesseg - 1].Fal = false;
                
                // ellenőrizzük, hogy elérhető-e
                int celOszlop = Szelesseg > 2 ? Szelesseg - 2 : Szelesseg - 1;
                if (!ElerhetoE(bejaratSor, 0, kijaratSor, celOszlop))
                {
                    BiztositUtatKijarathoz(bejaratSor, 0, kijaratSor, celOszlop);
                }
                
                // hozzáadjuk a kijáratot a listához
                Kijaratok.Add(Racs[kijaratSor, Szelesseg - 1]);
            }

            // tovabbi falak hozzáadása hogy labirintus szerűbb legyen
            HozzaadTovabbiFalakat(rnd, bejaratSor);

            foreach (var kijarat in Kijaratok)
            {
                int celOszlop = Szelesseg > 2 ? Szelesseg - 2 : Szelesseg - 1;
                if (!ElerhetoE(bejaratSor, 0, kijarat.Sor, celOszlop))
                {
                    // Ha nem elérhető, kinyitjuk az utat hozzá
                    BiztositUtatKijarathoz(bejaratSor, 0, kijarat.Sor, celOszlop);
                }
            }
        }

        // labirintus generálás
        private void BacktrackingLabirintus(int sor, int oszlop, bool[,] latogatott, Random rnd)
        {
            // Ha már látogattuk kakor visszalépünk
            if (latogatott[sor, oszlop])
                return;

            latogatott[sor, oszlop] = true;
            if (sor > 0 && sor < Magassag - 1 && oszlop > 0 && oszlop < Szelesseg - 1)
            {
                Racs[sor, oszlop].Fal = false;
            }


            var iranyok = new List<(int sorElteres, int oszlopElteres)>
            {
                (-1, 0), // fel
                (1, 0),  // le
                (0, -1), // balra
                (0, 1)   // jobbra
            };

            // véletlensszeruen keverjuk az iranyokat
            for (int i = iranyok.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                var temp = iranyok[i];
                iranyok[i] = iranyok[j];
                iranyok[j] = temp;
            }

            foreach (var (sorElteres, oszlopElteres) in iranyok)
            {
                // következő mező 
                int kovetkezoSor = sor + sorElteres;
                int kovetkezoOszlop = oszlop + oszlopElteres;

                // Ha a következő mező érvényes 
                if (kovetkezoSor >= 0 && kovetkezoSor < Magassag && 
                    kovetkezoOszlop >= 0 && kovetkezoOszlop < Szelesseg)
                {
                    // Belső mezők akkor folytatjuk
                    if (kovetkezoSor > 0 && kovetkezoSor < Magassag - 1 && 
                        kovetkezoOszlop > 0 && kovetkezoOszlop < Szelesseg - 1)
                    {
                        if (!latogatott[kovetkezoSor, kovetkezoOszlop])
                        {
                            // Kinyitjuk a következő mezőt
                            Racs[kovetkezoSor, kovetkezoOszlop].Fal = false;

                            BacktrackingLabirintus(kovetkezoSor, kovetkezoOszlop, latogatott, rnd);
                        }
                    }
                }
            }
        }

        // Ellenőrzi, hogy elérhető-e egy mező egy másik mezőtől
        private bool ElerhetoE(int kezdoSor, int kezdoOszlop, int celSor, int celOszlop)
        {
            if (kezdoSor == celSor && kezdoOszlop == celOszlop)
                return true;

            bool[,] latogatott = new bool[Magassag, Szelesseg];
            Queue<(int sor, int oszlop)> sor = new Queue<(int sor, int oszlop)>();
            
            sor.Enqueue((kezdoSor, kezdoOszlop));
            latogatott[kezdoSor, kezdoOszlop] = true;

            var iranyok = new (int sorElteres, int oszlopElteres)[]
            {
                (-1, 0), 
                (1, 0),
                (0, -1), 
                (0, 1) 
            };

            while (sor.Count > 0)
            {
                var (jelenlegiSor, jelenlegiOszlop) = sor.Dequeue();

                foreach (var (sorElteres, oszlopElteres) in iranyok)
                {
                    int ujSor = jelenlegiSor + sorElteres;
                    int ujOszlop = jelenlegiOszlop + oszlopElteres;

                    if (ujSor >= 0 && ujSor < Magassag && ujOszlop >= 0 && ujOszlop < Szelesseg)
                    {
                        if (ujSor == celSor && ujOszlop == celOszlop)
                            return true;

                        if (!latogatott[ujSor, ujOszlop] && !Racs[ujSor, ujOszlop].Fal)
                        {
                            latogatott[ujSor, ujOszlop] = true;
                            sor.Enqueue((ujSor, ujOszlop));
                        }
                    }
                }
            }

            return false;
        }

        // Biztosít egy utat a bejárattól a kijáratig
        private void BiztositUtatKijarathoz(int kezdoSor, int kezdoOszlop, int celSor, int celOszlop)
        {
            // Egyszerű út vízszintesen és függőlegesen haladunk
            int jelenlegiSor = kezdoSor;
            int jelenlegiOszlop = kezdoOszlop;

            // először vízszintesen haladunk
            while (jelenlegiOszlop < celOszlop)
            {
                Racs[jelenlegiSor, jelenlegiOszlop].Fal = false;
                jelenlegiOszlop++;
            }
            while (jelenlegiOszlop > celOszlop)
            {
                Racs[jelenlegiSor, jelenlegiOszlop].Fal = false;
                jelenlegiOszlop--;
            }

            // aztán függőlegesen
            while (jelenlegiSor < celSor)
            {
                Racs[jelenlegiSor, jelenlegiOszlop].Fal = false;
                jelenlegiSor++;
            }
            while (jelenlegiSor > celSor)
            {
                Racs[jelenlegiSor, jelenlegiOszlop].Fal = false;
                jelenlegiSor--;
            }

            Racs[celSor, celOszlop].Fal = false;
        }

        // Hozzáadunk további falakat hogy labirintusszerűbb legyen
        private void HozzaadTovabbiFalakat(Random rnd, int bejaratSor)
        {
           
            int probalkozasok = (Magassag - 2) * (Szelesseg - 2) / 4;
            
            for (int i = 0; i < probalkozasok; i++)
            {
                int sor = rnd.Next(1, Magassag - 1);
                int oszlop = rnd.Next(1, Szelesseg - 1);
                
                
                if (Racs[sor, oszlop].Fal)
                    continue;
                
                if (sor == bejaratSor && oszlop == 0)
                    continue;
                
                if (Kijaratok.Contains(Racs[sor, oszlop]))
                    continue;
                
                // ne tegyük falnak a kijáratok melletti mezőket
                bool kijaratMellettiMezo = false;
                foreach (var kijarat in Kijaratok)
                {
                    // Ha a kijárat melletti belső mező
                    if (kijarat.Oszlop == Szelesseg - 1 && sor == kijarat.Sor && oszlop == Szelesseg - 2)
                    {
                        kijaratMellettiMezo = true;
                        break;
                    }
                }
                
                if (kijaratMellettiMezo)
                    continue;
                
                // Ideiglenesen falnak tesszük
                Racs[sor, oszlop].Fal = true;
                
                // Ellenőrizzük, hogy minden kijárat még elérhető-e
                // A kijárat melletti belső mezőt ellenőrizzük
                bool elerheto = true;
                foreach (var kijarat in Kijaratok)
                {
                    // Ellenőrizzük a kijárat melletti  mező elerheto-e
                    int celOszlop = Szelesseg > 2 ? Szelesseg - 2 : Szelesseg - 1;
                    if (!ElerhetoE(bejaratSor, 0, kijarat.Sor, celOszlop))
                    {
                        elerheto = false;
                        break;
                    }
                }
                
                // Ha nem elérhető, visszaállítjuk
                if (!elerheto)
                {
                    Racs[sor, oszlop].Fal = false;
                }
            }
        }
    }
}
