using LabirintusViki;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Labirintus_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // WPF felület - csak UI kezelés, meghívja az osztályok metódusait
        private Labirintus labirintus = null;
        private Mezo kivalasztottKijarat = null;
        private UtvonalKereso utvonalKereso = new UtvonalKereso();
        private List<Utvonal> megjelenitettUtak = new List<Utvonal>();
        private bool akadalyElhelyezesMod = false;
        private Akadaly kivalasztottAkadaly = null;
        private const int MEZO_MERET = 30; // Pixelekben egy mező mérete

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnUjLabirintus_Click(object sender, RoutedEventArgs e)
        {
            gridUjLabirintusDialog.Visibility = Visibility.Visible;
            txtMagassag.Focus();
            txtMagassag.SelectAll();
        }

        private void BtnLabirintusLetrehozas_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int magassag = int.Parse(txtMagassag.Text);
                int szelesseg = int.Parse(txtSzelesseg.Text);

                // A Labirintus osztály konstruktorát használjuk
                labirintus = new Labirintus(magassag, szelesseg);
                kivalasztottKijarat = null;
                megjelenitettUtak.Clear();
                akadalyElhelyezesMod = false;

                gridUjLabirintusDialog.Visibility = Visibility.Collapsed;
                btnKijaratValasztas.IsEnabled = true;
                btnAkadaly.IsEnabled = true;
                btnUtvonal.IsEnabled = false;
                btnAlternativUtak.IsEnabled = false;

                LabirintusMegjelenit();
                lblStatus.Text = $"Labirintus létrehozva: {magassag}x{szelesseg} | Kijáratok: {labirintus.Kijaratok.Count}";
                lblKijaratInfo.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnMegse_Click(object sender, RoutedEventArgs e)
        {
            gridUjLabirintusDialog.Visibility = Visibility.Collapsed;
        }

        private void GridUjLabirintusDialog_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            gridUjLabirintusDialog.Visibility = Visibility.Collapsed;
        }

        private void Border_DialogClick(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true; // Ne zárjuk be a dialógust, ha a border-re kattintunk
        }

        private void BtnKijaratValasztas_Click(object sender, RoutedEventArgs e)
        {
            if (labirintus == null) return;

            listBoxKijaratok.Items.Clear();
            for (int i = 0; i < labirintus.Kijaratok.Count; i++)
            {
                Mezo kijarat = labirintus.Kijaratok[i];
                listBoxKijaratok.Items.Add($"Kijárat {i + 1}: Sor {kijarat.Sor}, Oszlop {kijarat.Oszlop}");
            }

            gridKijaratDialog.Visibility = Visibility.Visible;
        }

        private void ListBoxKijaratok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnKijaratValasztasOk.IsEnabled = listBoxKijaratok.SelectedIndex >= 0;
        }

        private void BtnKijaratValasztasOk_Click(object sender, RoutedEventArgs e)
        {
            int index = listBoxKijaratok.SelectedIndex;
            // A Labirintus osztály Kijaratok listáját használjuk
            if (index >= 0 && index < labirintus.Kijaratok.Count)
            {
                kivalasztottKijarat = labirintus.Kijaratok[index];
                megjelenitettUtak.Clear();
                akadalyElhelyezesMod = false;

                btnUtvonal.IsEnabled = true;
                btnAlternativUtak.IsEnabled = true;
                gridKijaratDialog.Visibility = Visibility.Collapsed;

                LabirintusMegjelenit();
                lblKijaratInfo.Text = $"Kiválasztott kijárat: Sor {kivalasztottKijarat.Sor}, Oszlop {kivalasztottKijarat.Oszlop}";
            }
        }

        private void BtnKijaratMegse_Click(object sender, RoutedEventArgs e)
        {
            gridKijaratDialog.Visibility = Visibility.Collapsed;
        }

        private void GridKijaratDialog_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            gridKijaratDialog.Visibility = Visibility.Collapsed;
        }

        private void BtnAkadaly_Click(object sender, RoutedEventArgs e)
        {
            if (labirintus == null) return;

            akadalyElhelyezesMod = true;
            kivalasztottAkadaly = null;
            gridAkadalyDialog.Visibility = Visibility.Visible;
            // Alapértelmezett érték beállítása
            if (comboBoxAkadalyTipus.SelectedItem == null)
            {
                comboBoxAkadalyTipus.SelectedIndex = 0;
            }
        }

        private void ComboBoxAkadalyTipus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (comboBoxAkadalyTipus.SelectedItem is ComboBoxItem item)
            {
                string tag = item.Tag.ToString();
                switch (tag)
                {
                    case "1": // Összeomlott fal
                        txtAkadalyKoltseg.Text = "3";
                        break;
                    case "2": // Mély gödör
                        txtAkadalyKoltseg.Text = "5";
                        break;
                    case "3": // Csapdaajtó
                        txtAkadalyKoltseg.Text = "4";
                        break;
                }
            }
        }

        private void BtnAkadalyMegse_Click(object sender, RoutedEventArgs e)
        {
            akadalyElhelyezesMod = false;
            kivalasztottAkadaly = null;
            gridAkadalyDialog.Visibility = Visibility.Collapsed;
        }

        private void BtnAkadalyKivalasztas_Click(object sender, RoutedEventArgs e)
        {
            // Ellenőrizzük, hogy van-e kiválasztott típus
            ComboBoxItem item = comboBoxAkadalyTipus.SelectedItem as ComboBoxItem;
            if (item == null)
            {
                MessageBox.Show("Válassz ki egy akadály típust!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Ellenőrizzük, hogy érvényes-e a költség
            try
            {
                int koltseg = Convert.ToInt32(txtAkadalyKoltseg.Text);
                if (koltseg <= 0)
                {
                    MessageBox.Show("A költségnek pozitív számnak kell lennie!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Érvénytelen költség érték!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Bezárjuk a dialógust, de az akadály elhelyezés mód aktív marad
            gridAkadalyDialog.Visibility = Visibility.Collapsed;
            // Az akadalyElhelyezesMod marad true, hogy a következő kattintásnál elhelyezze az akadályt
        }

        private void GridAkadalyDialog_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Csak akkor zárjuk be, ha a Grid-re kattintottak (háttér), ne a Border-re vagy más elemre
            if (e.Source == sender)
            {
                gridAkadalyDialog.Visibility = Visibility.Collapsed;
                akadalyElhelyezesMod = false;
            }
        }

        private void BtnUtvonal_Click(object sender, RoutedEventArgs e)
        {
            if (labirintus == null || kivalasztottKijarat == null) return;

            // Az UtvonalKereso osztály LegrovidebbUtvonal metódusát használjuk
            Utvonal utvonal = utvonalKereso.LegrovidebbUtvonal(labirintus, labirintus.Bejarat, kivalasztottKijarat);

            if (utvonal == null || utvonal.Mezok == null || utvonal.Mezok.Count == 0)
            {
                MessageBox.Show("Nem található út a bejárattól a kiválasztott kijáratig!", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            megjelenitettUtak.Clear();
            megjelenitettUtak.Add(utvonal);

            LabirintusMegjelenit();
            lblStatus.Text = $"Legrövidebb út találva! Költség: {utvonal.Koltseg}, Lépések: {utvonal.Mezok.Count}";
        }

        private void BtnAlternativUtak_Click(object sender, RoutedEventArgs e)
        {
            gridAlternativUtakDialog.Visibility = Visibility.Visible;
            txtAlternativUtakSzama.Focus();
            txtAlternativUtakSzama.SelectAll();
        }

        private void BtnAlternativKereses_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int db = int.Parse(txtAlternativUtakSzama.Text);
                if (db < 2) db = 2;
                if (db > 5) db = 5;

                // Az UtvonalKereso osztály AlternativUtvonalak metódusát használjuk
                List<Utvonal> utak = utvonalKereso.AlternativUtvonalak(labirintus, labirintus.Bejarat, kivalasztottKijarat, db);

                if (utak == null || utak.Count == 0)
                {
                    MessageBox.Show("Nem található alternatív út!", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                megjelenitettUtak = utak;
                gridAlternativUtakDialog.Visibility = Visibility.Collapsed;

                LabirintusMegjelenit();
                lblStatus.Text = $"Talált alternatív útvonalak száma: {utak.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAlternativMegse_Click(object sender, RoutedEventArgs e)
        {
            gridAlternativUtakDialog.Visibility = Visibility.Collapsed;
        }

        private void GridAlternativUtakDialog_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            gridAlternativUtakDialog.Visibility = Visibility.Collapsed;
        }

        private void CanvasLabirintus_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (labirintus == null) return;

            Point pozicio = e.GetPosition(canvasLabirintus);
            int oszlop = (int)(pozicio.X / MEZO_MERET);
            int sor = (int)(pozicio.Y / MEZO_MERET);

            if (sor < 0 || sor >= labirintus.Magassag || oszlop < 0 || oszlop >= labirintus.Szelesseg)
                return;

            Mezo mezo = labirintus.Racs[sor, oszlop];

            if (akadalyElhelyezesMod)
            {
                if (mezo.Fal)
                {
                    MessageBox.Show("Nem lehet akadályt elhelyezni falra!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (mezo == labirintus.Bejarat || labirintus.Kijaratok.Contains(mezo))
                {
                    MessageBox.Show("Nem lehet akadályt elhelyezni a bejáratra vagy kijáratra!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                try
                {
                    int koltseg = Convert.ToInt32(txtAkadalyKoltseg.Text);

                    ComboBoxItem item = comboBoxAkadalyTipus.SelectedItem as ComboBoxItem;
                    if (item == null)
                    {
                        MessageBox.Show("Válassz ki egy akadály típust!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    int tipus = Convert.ToInt32(item.Tag.ToString());

                    // Az Akadaly osztályok konstruktorát és Elhelyez metódusát használjuk
                    switch (tipus)
                    {
                        case 1:
                            kivalasztottAkadaly = new Omles(koltseg);
                            break;
                        case 2:
                            kivalasztottAkadaly = new Godor(koltseg);
                            break;
                        case 3:
                            kivalasztottAkadaly = new Csapdaajto(koltseg);
                            break;
                        default:
                            return;
                    }

                    kivalasztottAkadaly.Elhelyez(mezo);
                    akadalyElhelyezesMod = false;
                    gridAkadalyDialog.Visibility = Visibility.Collapsed;
                    megjelenitettUtak.Clear();

                    LabirintusMegjelenit();
                    lblStatus.Text = $"{kivalasztottAkadaly.Nev} elhelyezve ({sor}, {oszlop}) pozícióban, költség: {kivalasztottAkadaly.Koltseg}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hiba: {ex.Message}", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LabirintusMegjelenit()
        {
            if (labirintus == null) return;

            canvasLabirintus.Children.Clear();

            double canvasWidth = labirintus.Szelesseg * MEZO_MERET;
            double canvasHeight = labirintus.Magassag * MEZO_MERET;
            canvasLabirintus.Width = canvasWidth;
            canvasLabirintus.Height = canvasHeight;

            // Labirintus mezőinek rajzolása
            for (int sor = 0; sor < labirintus.Magassag; sor++)
            {
                for (int oszlop = 0; oszlop < labirintus.Szelesseg; oszlop++)
                {
                    Mezo mezo = labirintus.Racs[sor, oszlop];
                    Rectangle rect = new Rectangle
                    {
                        Width = MEZO_MERET,
                        Height = MEZO_MERET,
                        Stroke = Brushes.Gray,
                        StrokeThickness = 0.5
                    };

                    // Színezés a mező típusa szerint
                    if (mezo == labirintus.Bejarat)
                        rect.Fill = new SolidColorBrush(Color.FromRgb(0, 150, 0)); // Zöld
                    else if (mezo == kivalasztottKijarat)
                        rect.Fill = new SolidColorBrush(Color.FromRgb(255, 0, 0)); // Piros
                    else if (labirintus.Kijaratok.Contains(mezo))
                        rect.Fill = new SolidColorBrush(Color.FromRgb(255, 100, 100)); // Világos piros
                    else if (mezo.Fal)
                        rect.Fill = new SolidColorBrush(Color.FromRgb(50, 50, 50)); // Sötétszürke
                    else if (mezo.Koltseg > 1)
                    {
                        // Akadály - szín a költségtől függően (világosból sötétebbre)
                        int intenzitas = Math.Min(255, 150 + mezo.Koltseg * 20);
                        rect.Fill = new SolidColorBrush(Color.FromRgb(255, (byte)intenzitas, 0)); // Narancs árnyalatok
                    }
                    else
                        rect.Fill = Brushes.White;

                    Canvas.SetLeft(rect, oszlop * MEZO_MERET);
                    Canvas.SetTop(rect, sor * MEZO_MERET);

                    canvasLabirintus.Children.Add(rect);
                }
            }

            // Útvonalak rajzolása
            if (megjelenitettUtak.Count > 0)
            {
                SolidColorBrush[] utSzinei = new SolidColorBrush[]
                {
                    new SolidColorBrush(Color.FromRgb(0, 0, 255)), // Kék
                    new SolidColorBrush(Color.FromRgb(255, 0, 255)), // Lila
                    new SolidColorBrush(Color.FromRgb(0, 255, 255)), // Cián
                    new SolidColorBrush(Color.FromRgb(255, 255, 0)), // Sárga
                    new SolidColorBrush(Color.FromRgb(128, 0, 128)) // Bíbor
                };

                for (int utIndex = 0; utIndex < megjelenitettUtak.Count; utIndex++)
                {
                    Utvonal utvonal = megjelenitettUtak[utIndex];
                    if (utvonal == null || utvonal.Mezok == null) continue;

                    SolidColorBrush utSzin = utSzinei[utIndex % utSzinei.Length];

                    // Útvonal mezőinek jelölése
                    foreach (Mezo mezo in utvonal.Mezok)
                    {
                        if (mezo != labirintus.Bejarat && mezo != kivalasztottKijarat)
                        {
                            Ellipse ellipse = new Ellipse
                            {
                                Width = MEZO_MERET * 0.6,
                                Height = MEZO_MERET * 0.6,
                                Fill = utSzin,
                                Opacity = 0.7
                            };

                            Canvas.SetLeft(ellipse, mezo.Oszlop * MEZO_MERET + MEZO_MERET * 0.2);
                            Canvas.SetTop(ellipse, mezo.Sor * MEZO_MERET + MEZO_MERET * 0.2);

                            canvasLabirintus.Children.Add(ellipse);
                        }
                    }

                    // Útvonal vonalakkal való összekötése (opcionális, szebb megjelenés)
                    for (int i = 0; i < utvonal.Mezok.Count - 1; i++)
                    {
                        Mezo elozo = utvonal.Mezok[i];
                        Mezo kovetkezo = utvonal.Mezok[i + 1];

                        Line line = new Line
                        {
                            X1 = elozo.Oszlop * MEZO_MERET + MEZO_MERET / 2,
                            Y1 = elozo.Sor * MEZO_MERET + MEZO_MERET / 2,
                            X2 = kovetkezo.Oszlop * MEZO_MERET + MEZO_MERET / 2,
                            Y2 = kovetkezo.Sor * MEZO_MERET + MEZO_MERET / 2,
                            Stroke = utSzin,
                            StrokeThickness = 3,
                            Opacity = 0.6
                        };

                        canvasLabirintus.Children.Add(line);
                    }
                }
            }
        }
    }
}
