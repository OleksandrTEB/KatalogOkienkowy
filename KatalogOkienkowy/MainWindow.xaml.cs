using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace KatalogOkienkowy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Produkt> _produkty;

        public MainWindow()
        {
            InitializeComponent();

            //stwórz listę kilku produktów - części komputerowych
            _produkty = new List<Produkt>
            {
                new Produkt("Procesor Intel Core i9", 1500.00, "Procesory", 10),
                new Produkt("Karta graficzna NVIDIA GeForce RTX 3080", 4000.00, "Karty graficzne", 5),
                new Produkt("Płyta główna ASUS ROG Strix Z590-E", 1200.00, "Płyty główne", 8),
                new Produkt("Pamięć RAM Corsair Vengeance LPX 16GB", 400.00, "Pamięci RAM", 20),
                new Produkt("Dysk SSD Samsung 970 EVO Plus 1TB", 600.00, "Dyski SSD", 15)
            };


            AktualizujStatystyki();
            //TextBlock dopisek = new TextBlock();
            //dopisek.Text = "To zostało dodane bezpośrednio w kodzie C#";
            //dopisek.FontSize = 14;
            //stackpanel musi miec x:Name żeby to zadziałało
            //GlownyStackPanel.Children.Add(dopisek);

            PrzyciskDodaj.IsEnabled = false;
        }

        private void ZamknijProgram(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void UsunPrdukt(object sender, RoutedEventArgs e)
        {
            if (_produkty.Count > 0)
            {
                Produkt currentProduct = _produkty[_produkty.Count - 1];

                MessageBoxResult result = MessageBox.Show(
                            "Usuwanie produktu",
                            $"Czy chces usunąć: {currentProduct.Nazwa}",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question
                            );
                if (result == MessageBoxResult.Yes)
                {
                    _produkty.Remove(currentProduct);
                    AktualizujStatystyki();
                }

                if (_produkty.Count <= 0)
                {
                    Button btn = (Button)sender;
                    btn.IsEnabled = false;
                }
            }
            else
            {
                MessageBox.Show(
                    "Niema pruduktuw do usuwania",
                    "BrakProduktuw",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                    );
            }
        }

        private void AktualizujStatystyki()
        {
            EtykietaLiczbaProduktow.Text = _produkty.Count.ToString();
            EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoszMagazynu(_produkty):f2} zł";
        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Zamknacz katalog?",
                "Zamykanie",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
                );

            if (result == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void NovyProdukkZmianaPodladu(object sender, SelectionChangedEventArgs e)
        {
            if (ComboBoxKategoriaProduktu.SelectedItem is ComboBoxItem wybranaPozycja)
            {
                string wybranaKategoria = wybranaPozycja.Content.ToString() ?? "Bez kategirii";

                GenerujPodglad();
            }
        }

        private void ZmianaDostempnosci(object sender, RoutedEventArgs e)
        {
            if(CheckboxDostempnoscProduktu.IsChecked == true)
            {
                CheckboxDostempnoscProduktu.Content = "Produkt Dostępny";
            }
            else
            {
                CheckboxDostempnoscProduktu.Content = "Produkt niedostępny";
            }

            GenerujPodglad();
        }

        private void ZmianaNazwy(object sender, TextChangedEventArgs e)
        {
            TextBox pole = (TextBox)sender;

            if (pole == TextBoxNazwaProduktu)
            {
                bool poprawneDane = !string.IsNullOrWhiteSpace(pole.Text);
                TextBoxNazwaProduktu.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
            }

            if (pole == TextBoxCenaProduktu  || pole == TextBoxIloscProduktu)
            {
                bool poprawneDane = true;
                if (pole.Text == "") poprawneDane = false;
                if (double.TryParse(pole.Text, out double wynik))
                {
                    if (wynik < 0) poprawneDane = false;
                }
                else
                {
                    poprawneDane = false;
                }

                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;
            }

            if (TextBoxNazwaProduktu.Background == Brushes.White
                && TextBoxCenaProduktu.Background == Brushes.White
                && TextBoxIloscProduktu.Background == Brushes.White)
            {
                PrzyciskDodaj.IsEnabled = true;
            }
            else
            {
                PrzyciskDodaj.IsEnabled = false;
            }

            GenerujPodglad();
        }

        public void GenerujPodglad()
        {
            string podgladProduktu = string.Empty;
            podgladProduktu += $"Nazwa: {TextBoxNazwaProduktu.Text}, \n";
            podgladProduktu += $"Cena: {TextBoxCenaProduktu.Text}, \n";
            podgladProduktu += $"Ilosc: {TextBoxIloscProduktu.Text}, \n";
            podgladProduktu += $"Kategoria: {ComboBoxKategoriaProduktu.SelectedItem is ComboBoxItem}, \n";
            podgladProduktu += $"Dostępnosc: {CheckboxDostempnoscProduktu.IsChecked == true} \n";
            EtykietaPodglad.Text = podgladProduktu;
        }
    }
}