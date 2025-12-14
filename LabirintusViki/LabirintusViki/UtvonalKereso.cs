using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintusViki
{
    // az útkereső felel az összes út számításáért a labirintusban
    // a kezdőmezőtől a kijáratig, figyelembe véve az akadályok költségeit is
    public class UtvonalKereso
    {
        // megkeresi egy adott mező összes szomszédját fel le bal jobbra
        // csak azokat adja vissza, amelyek nem falak és a labirintus határain belül vanna
        private List<Mezo> Szomszedok(Labirintus labirintus, Mezo mezo)
        {
            var lista = new List<Mezo>();

            int sor = mezo.Sor;
            int oszlop = mezo.Oszlop;

           
            // sorElteres => mennyivel változik a sor indexe -1 = fel, +1 = le
            // oszlopElteres: mennyivel változik az oszlop indexe -1 = balra, +1 = jobbra
            var iranyok = new (int sorElteres, int oszlopElteres)[]
            {
                (-1, 0), // FEL egy sort 
                (1, 0),  // LE egy sort 
                (0, -1), // BALRA egy oszlopot 
                (0, 1)   // JOBBRA egy oszlopot 
            };

            foreach (var (sorElteres, oszlopElteres) in iranyok)
            {
                int ujSor = sor + sorElteres;
                int ujOszlop = oszlop + oszlopElteres;

                if (ujSor >= 0 && ujSor < labirintus.Magassag &&
                    ujOszlop >= 0 && ujOszlop < labirintus.Szelesseg)
                {
                    Mezo szomszed = labirintus.Racs[ujSor, ujOszlop];

                    if (!szomszed.Fal)
                        lista.Add(szomszed);
                }
            }

            return lista;
        }

        // tartalmazza a mezők listáját és a teljes költséget
        public Utvonal LegrovidebbUtvonal(Labirintus lab, Mezo kezdo, Mezo cel)
        {
            // azok a mezők amiket még nem vizsgáltunk végig kezdjük a kezdőmezővel
            var nyitott = new List<Mezo> { kezdo };

            // elozoMezok minden mezőnél tároljuk, melyik mezőről érkeztünk oda
            // ez kell ugye hogy később visszafejtsük az útvonalat
            var elozoMezok = new List<Mezo>();          // melyik mezőről jöttünk
            var elozoMezokIndexei = new List<Mezo>();   // melyik mezőhöz tartozik az előző mező

            // koltsegekminden mezőhöz a legrövidebb út teljes költségét tároljuk
            // két párhuzamos listegyikben a mezők másikban a hozzájuk tartozó költségek 
            var koltsegMezok = new List<Mezo>();    // melyik mezők
            var koltsegErtekek = new List<int>();   // azoknak a mezőknek a költsége
            koltsegMezok.Add(kezdo);
            koltsegErtekek.Add(0); // a kezdőmező költsége 0

            while (nyitott.Count > 0)
            {
                // kiválasztjuk a legkisebb költségű mezőt a nyitott listábol
                Mezo aktualis = null;
                int legkisebbKoltseg = int.MaxValue;
                int aktualisIndex = -1;

                for (int i = 0; i < nyitott.Count; i++)
                {
                    Mezo mezo = nyitott[i];
                    int mezoIndex = koltsegMezok.IndexOf(mezo);
                    if (mezoIndex >= 0 && koltsegErtekek[mezoIndex] < legkisebbKoltseg)
                    {
                        legkisebbKoltseg = koltsegErtekek[mezoIndex];
                        aktualis = mezo;
                        aktualisIndex = i; // indexet tároljuk
                    }
                }

                if (aktualis == null) break;
                nyitott.RemoveAt(aktualisIndex);

                // ha elértük a célt megállunk
                if (aktualis == cel)
                    break;

                // végigmegyünk a szomszédos mezőkön
                foreach (var szomszed in Szomszedok(lab, aktualis))
                {
                    int aktualisKoltsegIndex = koltsegMezok.IndexOf(aktualis);
                    int aktualisKoltseg = koltsegErtekek[aktualisKoltsegIndex];
                    int ujKoltseg = aktualisKoltseg + szomszed.Koltseg;

                    // Megnézzük hogy ezt a szomszédot már feldolgoztuk-e
                    int szomszedIndex = koltsegMezok.IndexOf(szomszed);

                    // ha még nem láttuk vagy találtunk rövidebb utat hozzá
                    if (szomszedIndex < 0 || ujKoltseg < koltsegErtekek[szomszedIndex])
                    {
                        // frissítjük vagy hozzáadjuk a költséget
                        if (szomszedIndex < 0)
                        {
                            koltsegMezok.Add(szomszed);
                            koltsegErtekek.Add(ujKoltseg);
                            szomszedIndex = koltsegMezok.Count - 1;
                        }
                        else
                        {
                            koltsegErtekek[szomszedIndex] = ujKoltseg;
                        }

                        // megjegyezzük honnan érkeztünk a szomszédhoz
                        int elozoIndex = elozoMezokIndexei.IndexOf(szomszed);
                        if (elozoIndex < 0)
                        {
                            elozoMezokIndexei.Add(szomszed);
                            elozoMezok.Add(aktualis);
                        }
                        else
                        {
                            elozoMezok[elozoIndex] = aktualis;
                        }

                        // ha még nincs a nyitott listában akkor hozzáadjuk
                        if (!nyitott.Contains(szomszed))
                            nyitott.Add(szomszed);
                    }
                }
            }

            // visszafejtjük az útvonalat a célból a kezdőig
            var ut = new List<Mezo>();
            Mezo jelenlegi = cel;
            while (jelenlegi != kezdo)
            {
                ut.Add(jelenlegi);
                int elozoIndex = elozoMezokIndexei.IndexOf(jelenlegi);
                if (elozoIndex >= 0)
                    jelenlegi = elozoMezok[elozoIndex];
                else
                    break;
            }

            ut.Add(kezdo);
            ut.Reverse(); // fordítva volt akkor megfordítjuk

            int celKoltsegIndex = koltsegMezok.IndexOf(cel);
            int celKoltseg = celKoltsegIndex >= 0 ? koltsegErtekek[celKoltsegIndex] : 0;
            return new Utvonal(ut, celKoltseg);
        }

        // alertanitvv utvonalak
        // a felhasználó ezek közül választhat ha több útvonalat szeretne látni.
        // db hány alternatív útvonalat kérünk 
        // az algoritmus először megtaláljuk a legrövidebb utat majd az egyes lépéseit
        // ideiglenesen kizárva keresünk más utakat is
        public List<Utvonal> AlternativUtvonalak(Labirintus lab, Mezo kezdo, Mezo cel, int db)
        {
            var lista = new List<Utvonal>();

            // először megtaláljuk a legrövidebb utat
            Utvonal legrovidebb = LegrovidebbUtvonal(lab, kezdo, cel);
            if (legrovidebb == null || legrovidebb.Mezok == null || legrovidebb.Mezok.Count <= 1)
            {
                // ha nincs út vagy csak 1 mező van akkor nem tudunk alternatívát keresni
                if (legrovidebb != null)
                    lista.Add(legrovidebb);
                return lista;
            }

            lista.Add(legrovidebb);

            // most keresünk alternatív utakat az első út lépéseinek kizárásával
            // végigmegyünk az első út mezőin hogy
            // több mezőt is kizárhassuk egyszerre
            for (int i = 1; i < legrovidebb.Mezok.Count - 1 && lista.Count < db; i++)
            {
                // Az i-edik mezőt kizárjuk
                Mezo kizarandoMezo = legrovidebb.Mezok[i];
                bool eredetiFal = kizarandoMezo.Fal;
                kizarandoMezo.Fal = true; // falnak jelöljük, hogy ne nezze

                // keresünk egy új utat 
                Utvonal alternativ = LegrovidebbUtvonal(lab, kezdo, cel);

                // visszaállítjuk az eredetit
                kizarandoMezo.Fal = eredetiFal;

                // ha találtunk másik utat és még nincs a listában akkor hozzáadjuk
                // Csak akkor adjuk hozzá ha valódi útvonal
                if (alternativ != null && alternativ.Mezok != null && alternativ.Mezok.Count > 2)
                {
                    // ellenőrizzük hogy ez az út különbözik-e az eddigiektől
                    bool marVanIlyen = false;
                    foreach (var marMeglevoUt in lista)
                    {
                        if (marMeglevoUt.Mezok != null && marMeglevoUt.Mezok.Count > 0 &&
                            alternativ.Mezok != null && alternativ.Mezok.Count > 0)
                        {
                            // Ha ugyanannyi mező van, ellenőrizzük, hogy ugyanazok-e
                            if (marMeglevoUt.Mezok.Count == alternativ.Mezok.Count)
                            {
                                bool ugyanaz = true;
                                for (int j = 0; j < marMeglevoUt.Mezok.Count; j++)
                                {
                                    if (marMeglevoUt.Mezok[j] != alternativ.Mezok[j])
                                    {
                                        ugyanaz = false;
                                        break;
                                    }
                                }
                                if (ugyanaz)
                                {
                                    marVanIlyen = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (!marVanIlyen)
                    {
                        lista.Add(alternativ);
                    }
                }
            }

            // ha még nem találtunk elég alternatív utat próbálkozunk több mező kizárásával
            if (lista.Count < db && legrovidebb.Mezok.Count > 3)
            {
                // Két mezőt zárunk ki egyszerre
                for (int i = 1; i < legrovidebb.Mezok.Count - 2 && lista.Count < db; i++)
                {
                    for (int j = i + 1; j < legrovidebb.Mezok.Count - 1 && lista.Count < db; j++)
                    {
                        // kt mezőt kizárunk
                        Mezo kizarandoMezo1 = legrovidebb.Mezok[i];
                        Mezo kizarandoMezo2 = legrovidebb.Mezok[j];
                        bool eredetiFal1 = kizarandoMezo1.Fal;
                        bool eredetiFal2 = kizarandoMezo2.Fal;
                        kizarandoMezo1.Fal = true;
                        kizarandoMezo2.Fal = true;

                        // keresünk egy új utat
                        Utvonal alternativ = LegrovidebbUtvonal(lab, kezdo, cel);

                        // Visszaállítjuk az eredetit
                        kizarandoMezo1.Fal = eredetiFal1;
                        kizarandoMezo2.Fal = eredetiFal2;

                        // Csak akkor adjuk hozzá  ha valódi útvonal
                        if (alternativ != null && alternativ.Mezok != null && alternativ.Mezok.Count > 2)
                        {
                            // Ellenőrizzük hogy ez az út különbözik-e az eddigiektől
                            bool marVanIlyen = false;
                            foreach (var marMeglevoUt in lista)
                            {
                                if (marMeglevoUt.Mezok != null && marMeglevoUt.Mezok.Count > 0 &&
                                    alternativ.Mezok != null && alternativ.Mezok.Count > 0)
                                {
                                    if (marMeglevoUt.Mezok.Count == alternativ.Mezok.Count)
                                    {
                                        bool ugyanaz = true;
                                        for (int k = 0; k < marMeglevoUt.Mezok.Count; k++)
                                        {
                                            if (marMeglevoUt.Mezok[k] != alternativ.Mezok[k])
                                            {
                                                ugyanaz = false;
                                                break;
                                            }
                                        }
                                        if (ugyanaz)
                                        {
                                            marVanIlyen = true;
                                            break;
                                        }
                                    }
                                }
                            }

                            if (!marVanIlyen)
                            {
                                lista.Add(alternativ);
                            }
                        }
                    }
                }
            }

            return lista;
        }
    }
}
