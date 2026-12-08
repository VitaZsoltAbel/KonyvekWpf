using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;

namespace KonyvekWpf;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<Konyv> konyvek = new();
    private readonly string jsonFajl = Path.Combine(AppContext.BaseDirectory, "konyvek.json");
    private static readonly JsonSerializerOptions jsonBeallitasok = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public MainWindow()
    {
        InitializeComponent();
        konyvekGrid.ItemsSource = konyvek;
        Betoltes();
    }

    private void Betoltes_Click(object sender, RoutedEventArgs e) => Betoltes();

    private void Betoltes()
    {
        try
        {
            if (!File.Exists(jsonFajl))
            {
                File.WriteAllText(jsonFajl, "{\"konyvtar\": []}");
            }

            string tartalom = File.ReadAllText(jsonFajl);
            KonyvtarAdat adat = JsonSerializer.Deserialize<KonyvtarAdat>(tartalom, jsonBeallitasok)
                ?? new KonyvtarAdat();

            konyvek.Clear();
            foreach (Konyv konyv in adat.Konyvtar)
            {
                konyvek.Add(konyv);
            }

            Urites();
        }
        catch (Exception ex)
        {
            Uzenet("Nem sikerült betölteni a konyvek.json fájlt.\n\n" + ex.Message, "Betöltési hiba");
        }
    }

    private void Hozzaadas_Click(object sender, RoutedEventArgs e)
    {
        if (!MezokbolKonyv(out Konyv konyv)) return;

        konyvek.Add(konyv);
        Mentes();
        Urites();
    }

    private void Modositas_Click(object sender, RoutedEventArgs e)
    {
        if (konyvekGrid.SelectedItem is not Konyv kijelolt)
        {
            Uzenet("Előbb válassz ki egy könyvet a listából.");
            return;
        }

        if (!MezokbolKonyv(out Konyv ujKonyv)) return;

        int index = konyvek.IndexOf(kijelolt);
        konyvek[index] = ujKonyv;
        Mentes();
        Urites();
    }

    private void Torles_Click(object sender, RoutedEventArgs e)
    {
        if (konyvekGrid.SelectedItem is not Konyv kijelolt)
        {
            Uzenet("Előbb válassz ki egy könyvet a listából.");
            return;
        }

        MessageBoxResult valasz = MessageBox.Show(
            $"Biztosan törlöd ezt a könyvet?\n{kijelolt.Cim}",
            "Törlés megerősítése", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (valasz != MessageBoxResult.Yes) return;

        konyvek.Remove(kijelolt);
        Mentes();
        Urites();
    }

    private void KonyvekGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (konyvekGrid.SelectedItem is not Konyv konyv) return;

        cimBox.Text = konyv.Cim;
        szerzokBox.Text = string.Join("; ", konyv.Szerzok);
        kiadoBox.Text = konyv.Kiado.Nev;
        kiadasEvBox.Text = konyv.Kiado.KiadasEv.ToString(CultureInfo.CurrentCulture);
        orszagBox.Text = konyv.Kiado.Orszag;
        oldalszamBox.Text = konyv.Oldalszam.ToString(CultureInfo.CurrentCulture);
        kategoriakBox.Text = string.Join("; ", konyv.Kategoriak);
        arBox.Text = konyv.Ar.ToString(CultureInfo.CurrentCulture);
        elkeszultCheckBox.IsChecked = konyv.Elkeszult;
    }

    private bool MezokbolKonyv(out Konyv konyv)
    {
        konyv = null!;

        if (string.IsNullOrWhiteSpace(cimBox.Text))
        {
            Uzenet("A cím megadása kötelező.");
            cimBox.Focus();
            return false;
        }

        if (!int.TryParse(kiadasEvBox.Text, out int kiadasEv) || kiadasEv < 0)
        {
            Uzenet("A kiadás éve legyen érvényes, nem negatív egész szám.");
            kiadasEvBox.Focus();
            return false;
        }

        if (!int.TryParse(oldalszamBox.Text, out int oldalszam) || oldalszam < 1)
        {
            Uzenet("Az oldalszám legyen pozitív egész szám.");
            oldalszamBox.Focus();
            return false;
        }

        if (!decimal.TryParse(arBox.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal ar)
            && !decimal.TryParse(arBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out ar))
        {
            Uzenet("Az ár legyen érvényes szám.");
            arBox.Focus();
            return false;
        }

        konyv = new Konyv
        {
            Cim = cimBox.Text.Trim(),
            Szerzok = SzovegLista(szerzokBox.Text),
            Kiado = new Kiado
            {
                Nev = kiadoBox.Text.Trim(),
                KiadasEv = kiadasEv,
                Orszag = orszagBox.Text.Trim()
            },
            Oldalszam = oldalszam,
            Kategoriak = SzovegLista(kategoriakBox.Text),
            Ar = ar,
            Elkeszult = elkeszultCheckBox.IsChecked == true
        };
        return true;
    }

    private static List<string> SzovegLista(string szoveg) => szoveg
        .Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
        .ToList();

    private void Mentes()
    {
        try
        {
            var adat = new KonyvtarAdat { Konyvtar = konyvek.ToList() };
            string json = JsonSerializer.Serialize(adat, jsonBeallitasok);
            File.WriteAllText(jsonFajl, json);
        }
        catch (Exception ex)
        {
            Uzenet("Nem sikerült elmenteni a JSON fájlt.\n\n" + ex.Message, "Mentési hiba");
        }
    }

    private void Urites_Click(object sender, RoutedEventArgs e) => Urites();

    private void Urites()
    {
        cimBox.Clear();
        szerzokBox.Clear();
        kiadoBox.Clear();
        kiadasEvBox.Clear();
        orszagBox.Clear();
        oldalszamBox.Clear();
        kategoriakBox.Clear();
        arBox.Clear();
        elkeszultCheckBox.IsChecked = false;
        konyvekGrid.SelectedItem = null;
    }

    private static void Uzenet(string szoveg, string cim = "Könyvtár") =>
        MessageBox.Show(szoveg, cim, MessageBoxButton.OK, MessageBoxImage.Information);
}

public sealed class KonyvtarAdat
{
    [JsonPropertyName("konyvtar")]
    public List<Konyv> Konyvtar { get; set; } = new();
}

public sealed class Konyv
{
    [JsonPropertyName("cim")]
    public string Cim { get; set; } = "";

    [JsonPropertyName("szerzok")]
    public List<string> Szerzok { get; set; } = new();

    [JsonPropertyName("kiado")]
    public Kiado Kiado { get; set; } = new();

    [JsonPropertyName("oldalszam")]
    public int Oldalszam { get; set; }

    [JsonPropertyName("kategoriak")]
    public List<string> Kategoriak { get; set; } = new();

    [JsonPropertyName("ar")]
    public decimal Ar { get; set; }

    [JsonPropertyName("elkeszult")]
    public bool Elkeszult { get; set; }

    [JsonIgnore]
    public string SzerzokSzoveg => string.Join(", ", Szerzok);

    [JsonIgnore]
    public string KategoriakSzoveg => string.Join(", ", Kategoriak);
}

public sealed class Kiado
{
    [JsonPropertyName("nev")]
    public string Nev { get; set; } = "";

    [JsonPropertyName("kiadas_ev")]
    public int KiadasEv { get; set; }

    [JsonPropertyName("orszag")]
    public string Orszag { get; set; } = "";
}
