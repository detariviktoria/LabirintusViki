using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabirintusViki
{
    
    public class Program
        {

            static Labirintus labirintus = null;
            static Mezo kivalasztottKijarat = null;
            static UtvonalKereso utvonalKereso = new UtvonalKereso();

        
        static void Main(string[] args)
        {
            // konzolos menu, itt kezdodik a program
            Console.WriteLine("=== LABIRINTUS ÚTVONAL KERESŐ ===");
            Console.WriteLine();

            // ciklus amig nem lep ki a felhasznalo
            bool kilepes = false;
            while (!kilepes)
            {
                // menu opciok kiirasa
                Console.WriteLine("Menü:");
                Console.WriteLine("1. Új labirintus generálása");
                Console.WriteLine("2. Labirintus megjelenítése");
                Console.WriteLine("3. Kijárat kiválasztása");
                Console.WriteLine("4. Akadály elhelyezése");
                Console.WriteLine("5. Legrövidebb út keresése");
                Console.WriteLine("6. Alternatív útvonalak keresése (2-5)");
                Console.WriteLine("0. Kilépés");
                Console.Write("Választás: ");

                // beolvassuk a felhasznalo valasztasat
                string valasztas = Console.ReadLine();
                Console.WriteLine();

                // switch a kulonbozo opciokhoz
                switch (valasztas)
                {
                    case "1":
                        UjLabirintus();
                        break;
                    case "2":
                        LabirintusMegjelenit();
                        break;
                    case "3":
                        KijaratValasztas();
                        break;
                    case "4":
                        AkadalyElhelyezes();
                        break;
                    case "5":
                        LegrovidebbUt();
                        break;
                    case "6":
                        AlternativUtak();
                        break;
                    case "0":
                        kilepes = true;
                        break;
                    default:
                        Console.WriteLine("Érvénytelen választás!");
                        break;
                }
                Console.WriteLine();
            }
        }
        

        // uj labirintus letrehozasa, beolvassa a mereteket
        static void UjLabirintus()
            {
                // beolvassuk a magassagot es szelesseget
                Console.Write("Labirintus magassága: ");
                int magassag = Convert.ToInt32(Console.ReadLine());
                Console.Write("Labirintus szélessége: ");
                int szelesseg = Convert.ToInt32(Console.ReadLine());

                // letrehozzuk az uj labirintust
                labirintus = new Labirintus(magassag, szelesseg);
                // nullazuk a kivalasztott kijaratot
                kivalasztottKijarat = null;

                // kiirjuk az informaciokat
                Console.WriteLine($"Labirintus létrehozva! Bejárat: ({labirintus.Bejarat.Sor}, {labirintus.Bejarat.Oszlop})");
                Console.WriteLine($"Kijáratok száma: {labirintus.Kijaratok.Count}");
                // vegigmegyunk a kijaratokon es kiirjuk oket
                for (int i = 0; i < labirintus.Kijaratok.Count; i++)
                {
                    Console.WriteLine($"  {i + 1}. Kijárat: ({labirintus.Kijaratok[i].Sor}, {labirintus.Kijaratok[i].Oszlop})");
                }
            }

            // labirintus kirajzolasa konzolra
            static void LabirintusMegjelenit()
            {
                // ellenorizzuk hogy van-e labirintus 
                if (labirintus == null)
                {
                    Console.WriteLine("Előbb hozz létre egy labirintust!");
                    return;
                }

                // jelmagyarazat
                Console.WriteLine("Labirintus (F=fal, .=átjárható, B=bejárat, K=kijárat, A=akadály, X=kiválasztott kijárat):");
                Console.WriteLine();

                // vegigmegyunk minden mezoon es kiirjuk a megfelelo jelet
                for (int sor = 0; sor < labirintus.Magassag; sor++)
                {
                    for (int oszlop = 0; oszlop < labirintus.Szelesseg; oszlop++)
                    {
                        Mezo mezo = labirintus.Racs[sor, oszlop];
                        // bejarat jelolese
                        if (mezo == labirintus.Bejarat)
                            Console.Write("B");
                        // kivalasztott kijarat jelolese
                        else if (mezo == kivalasztottKijarat)
                            Console.Write("X");
                        // tobbi kijarat jelolese
                        else if (labirintus.Kijaratok.Contains(mezo))
                            Console.Write("K");
                        // fal jelolese
                        else if (mezo.Fal)
                            Console.Write("F");
                        // akadaly jelolese 
                        else if (mezo.Koltseg > 1)
                            Console.Write("A");
                        // atjarhato mezo
                        else
                            Console.Write(".");
                    }
                    Console.WriteLine(); 
                }
            }

            // kijarat kivalasztasa, listazza a kijaratokat es beolvassa a felhasznalo valasztasat
            static void KijaratValasztas()
            {
                // ellenorizzuk hogy van-e labirintus
                if (labirintus == null)
                {
                    Console.WriteLine("Előbb hozz létre egy labirintust!");
                    return;
                }

                // ha nincs kijarat, nem lehet valasztani
                if (labirintus.Kijaratok.Count == 0)
                {
                    Console.WriteLine("Nincs elérhető kijárat!");
                    return;
                }

                // listazza a kijaratokat
                Console.WriteLine("Válassz kijáratot:");
                for (int i = 0; i < labirintus.Kijaratok.Count; i++)
                {
                    Mezo kijarat = labirintus.Kijaratok[i];
                    Console.WriteLine($"{i + 1}. Kijárat: ({kijarat.Sor}, {kijarat.Oszlop})");
                }

                // beolvassuk a felhasznalo valasztasat
                Console.Write("Kijárat száma: ");
                int index = Convert.ToInt32(Console.ReadLine()) - 1;

                // ellenorizzuk hogy ervenyes-e az index
                if (index >= 0 && index < labirintus.Kijaratok.Count)
                {
                    kivalasztottKijarat = labirintus.Kijaratok[index];
                    Console.WriteLine($"Kijárat kiválasztva: ({kivalasztottKijarat.Sor}, {kivalasztottKijarat.Oszlop})");
                }
                else
                {
                    Console.WriteLine("Érvénytelen kijárat!");
                }
            }

            // akadaly elhelyezese, beolvassa a tipust es poziciot
            static void AkadalyElhelyezes()
            {
                if (labirintus == null)
                {
                    Console.WriteLine("Előbb hozz létre egy labirintust!");
                    return;
                }

                // akadaly tipusok listazasa
                Console.WriteLine("Akadály típusok:");
                Console.WriteLine("1. Összeomlott fal (költség: 3)");
                Console.WriteLine("2. Mély gödör (költség: 5)");
                Console.WriteLine("3. Csapdaajtó (költség: 4)");
                Console.Write("Választás: ");
                int tipus = Convert.ToInt32(Console.ReadLine());

                // pozicio beolvasasa
                Console.Write("Sor: ");
                int sor = Convert.ToInt32(Console.ReadLine());
                Console.Write("Oszlop: ");
                int oszlop = Convert.ToInt32(Console.ReadLine());

                // ellenorizzuk hogy ervenyes-e a pozicio
                if (sor < 0 || sor >= labirintus.Magassag || oszlop < 0 || oszlop >= labirintus.Szelesseg)
                {
                    Console.WriteLine("Érvénytelen pozíció!");
                    return;
                }

                // megnezzuk a mezot
                Mezo mezo = labirintus.Racs[sor, oszlop];
                // nem lehet falra tenni akadalyt
                if (mezo.Fal)
                {
                    Console.WriteLine("Nem lehet akadályt elhelyezni falra!");
                    return;
                }

                // alap koltseg meghatarozasa a tipus alapjan
                Akadaly akadaly = null;
                int alapKoltseg = tipus == 1 ? 3 : (tipus == 2 ? 5 : 4);
                Console.Write($"Költség beállítása (alapértelmezett: {alapKoltseg}): ");
                string koltsegInput = Console.ReadLine();
                // ha ures akkor alapkoltseg, kulonben a beirt ertek
                int koltseg = string.IsNullOrEmpty(koltsegInput) ? alapKoltseg : Convert.ToInt32(koltsegInput);

                // akadaly letrehozasa a tipus alapjan
                switch (tipus)
                {
                    case 1:
                        akadaly = new Omles(koltseg);
                        break;
                    case 2:
                        akadaly = new Godor(koltseg);
                        break;
                    case 3:
                        akadaly = new Csapdaajto(koltseg);
                        break;
                    default:
                        Console.WriteLine("Érvénytelen típus!");
                        return;
                }

                // akadaly elhelyezese a mezore
                akadaly.Elhelyez(mezo);
                Console.WriteLine($"{akadaly.Nev} elhelyezve ({sor}, {oszlop}) pozícióban, költség: {akadaly.Koltseg}");
            }

            // legrovidebb ut keresese, meghivja az utvonalkereso osztalyt
            static void LegrovidebbUt()
            {
                // ellenorizzuk hogy van-e labirintus 
                if (labirintus == null)
                {
                    Console.WriteLine("Előbb hozz létre egy labirintust!");
                    return;
                }

                // ellenorizzuk hogy van-e kivalasztott kijarat
                if (kivalasztottKijarat == null)
                {
                    Console.WriteLine("Előbb válassz ki egy kijáratot!");
                    return;
                }

                // meghivjuk az utvonalkereso metodusat
                Utvonal utvonal = utvonalKereso.LegrovidebbUtvonal(labirintus, labirintus.Bejarat, kivalasztottKijarat);

                // ha nincs ut vagy ures az utvonal
                if (utvonal == null || utvonal.Mezok == null || utvonal.Mezok.Count == 0)
                {
                    Console.WriteLine("Nem található út a bejárattól a kiválasztott kijáratig!");
                    return;
                }

                // kiirjuk az eredmenyt
                Console.WriteLine($"Legrövidebb út találva! Költség: {utvonal.Koltseg}, Lépések: {utvonal.Mezok.Count}");
                Console.WriteLine("Útvonal:");
                UtvonalMegjelenit(utvonal);
            }

            // alternativ utak keresese, tobb utvonalat keres
            static void AlternativUtak()
            {
                if (labirintus == null)
                {
                    Console.WriteLine("Előbb hozz létre egy labirintust!");
                    return;
                }

                if (kivalasztottKijarat == null)
                {
                    Console.WriteLine("Előbb válassz ki egy kijáratot!");
                    return;
                }

                // beolvassuk hany utvonalat akarunk
                Console.Write("Hány alternatív útvonalat keresünk? (2-5): ");
                int db = Convert.ToInt32(Console.ReadLine());
                // korlatozzuk 2-5 kozott
                if (db < 2) db = 2;
                if (db > 5) db = 5;

                // meghivjuk az alternativ utvonalak keresest
                List<Utvonal> utak = utvonalKereso.AlternativUtvonalak(labirintus, labirintus.Bejarat, kivalasztottKijarat, db);

                // ha nincs ut
                if (utak == null || utak.Count == 0)
                {
                    Console.WriteLine("Nem található alternatív út!");
                    return;
                }

                // kiirjuk az eredmenyt
                Console.WriteLine($"Talált alternatív útvonalak száma: {utak.Count}");
                Console.WriteLine();

                // vegigmegyunk az utakon es kiirjuk oket
                for (int i = 0; i < utak.Count; i++)
                {
                    Console.WriteLine($"=== {i + 1}. ÚTVONAL (Költség: {utak[i].Koltseg}, Lépések: {utak[i].Mezok.Count}) ===");
                    UtvonalMegjelenit(utak[i]);
                    Console.WriteLine();
                }
            }

            // utvonal kirajzolasa csillagokkal jelolve
            static void UtvonalMegjelenit(Utvonal utvonal)
            {
                // ellenorzesek
                if (labirintus == null || utvonal == null || utvonal.Mezok == null)
                {
                    Console.WriteLine("Hiba: Az útvonal nem elérhető!");
                    return;
                }

                if (utvonal.Mezok.Count == 0)
                {
                    Console.WriteLine("Hiba: Az útvonal üres!");
                    return;
                }

                // ketdimenzios tomb a megjeleniteshez
                char[,] megjelenites = new char[labirintus.Magassag, labirintus.Szelesseg];

                // eloszor feltoltjuk a labirintus alapjainak jeleit
                for (int sor = 0; sor < labirintus.Magassag; sor++)
                {
                    for (int oszlop = 0; oszlop < labirintus.Szelesseg; oszlop++)
                    {
                        Mezo mezo = labirintus.Racs[sor, oszlop];
                        if (mezo == labirintus.Bejarat)
                            megjelenites[sor, oszlop] = 'B';
                        else if (mezo == kivalasztottKijarat)
                            megjelenites[sor, oszlop] = 'X';
                        else if (labirintus.Kijaratok.Contains(mezo))
                            megjelenites[sor, oszlop] = 'K';
                        else if (mezo.Fal)
                            megjelenites[sor, oszlop] = 'F';
                        else if (mezo.Koltseg > 1)
                            megjelenites[sor, oszlop] = 'A';
                        else
                            megjelenites[sor, oszlop] = '.';
                    }
                }

                // most jeloljuk meg az utvonalat csillagokkal
                foreach (Mezo mezo in utvonal.Mezok)
                {
                    if (mezo != null)
                    {
                        // bejarat es kijarat mar jelolve van, azokat nem csillagozzuk
                        if (mezo != labirintus.Bejarat && mezo != kivalasztottKijarat)
                        {
                            // ellenorizzuk hogy ervenyes koordinatak-e
                            if (mezo.Sor >= 0 && mezo.Sor < labirintus.Magassag &&
                                mezo.Oszlop >= 0 && mezo.Oszlop < labirintus.Szelesseg)
                            {
                                megjelenites[mezo.Sor, mezo.Oszlop] = '*';
                            }
                        }
                    }
                }

                // vegul kiirjuk a teljes labirintust
                for (int sor = 0; sor < labirintus.Magassag; sor++)
                {
                    for (int oszlop = 0; oszlop < labirintus.Szelesseg; oszlop++)
                    {
                        Console.Write(megjelenites[sor, oszlop]);
                    }
                    Console.WriteLine(); 
                }
            }
        }
    
}
