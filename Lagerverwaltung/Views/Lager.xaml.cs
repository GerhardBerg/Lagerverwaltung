using Lagerverwaltung.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Lagerverwaltung.Views
{
    public partial class Lager : Window
    {
        bool aktualisiert = false;
        bool zurücksetzen = false;
        private void LagerZelle_PreviewMouseLeftButtonDown(
            object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 &&
                sender is DataGridCell cell &&
                cell.Column is DataGridTextColumn &&
                cell.DataContext is LagerItem item)
            {
                dgLager.SelectedItem = item;
                e.Handled = true;

                BtnPositionAendern_Click(sender, e);
            }
        }

        private List<LagerItem> lagerListe = new List<LagerItem>();
        // Keine Bilddaten in die Übersicht laden, sondern nur die Information,
        // ob ein Foto vorhanden ist.
        private const string LagerSpalten = "Teilenummer, Typ, Wert, Menge, Bezeichnung, Lieferant, Einzelpreis, " +
            "Lagermenge_min, Lagermenge_max, Lagerplatz, letzte_Aktualisierung, DatenblattLink, BestellLink, " +
            "CAST(CASE WHEN Foto IS NULL THEN 0 ELSE 1 END AS bit) AS HatFoto";
        private void LoadDependentFilter(string selectedTyp)
        {
            if (string.IsNullOrEmpty(selectedTyp) || selectedTyp == "Bitte wählen")
            {
                cmbWertFilter.ItemsSource = null;
                cmbBezeichnungFilter.ItemsSource = null;
                return;
            }

            // Werte laden
            var dtWert = DatabaseHelper.ExecuteQuery(
                $"SELECT DISTINCT Wert FROM {Lagerverwaltung.SQLLager} WHERE Typ = @Typ",
                new SqlParameter("@Typ", selectedTyp));

            var wertList = dtWert.AsEnumerable()
                                 .Select(r => r["Wert"].ToString())
                                 .ToList();

            wertList.Insert(0, "Bitte wählen");

            cmbWertFilter.ItemsSource = wertList;
            cmbWertFilter.SelectedIndex = 0;

            // Bezeichnungen auch zurücksetzen
            cmbBezeichnungFilter.ItemsSource = null;
        }
        private void LoadDependentFilter2(string selectedTyp)
        {
            if (string.IsNullOrEmpty(selectedTyp) || selectedTyp == "Bitte wählen")
            {
                cmbBezeichnungFilter.ItemsSource = null;
                return;
            }

            // Werte laden
            var dtWert = DatabaseHelper.ExecuteQuery(
                $"SELECT DISTINCT Bezeichnung FROM {Lagerverwaltung.SQLLager} WHERE Typ = @Typ and Wert = @Wert",
                new SqlParameter("@Wert", selectedTyp),
                new SqlParameter("@Typ", cmbTypFilter.SelectedItem));

            var wertList = dtWert.AsEnumerable()
                                 .Select(r => r["Bezeichnung"].ToString())
                                 .ToList();

            cmbBezeichnungFilter.ItemsSource = wertList;

        }
        private void LoadLager()
        {
            string query = $"SELECT {LagerSpalten} FROM {Lagerverwaltung.SQLLager} WHERE 1=1";
            var parameters = new List<SqlParameter>();

            if (cmbTypFilter.SelectedItem != null && cmbTypFilter.SelectedItem.ToString() != "Alle" && cmbTypFilter.SelectedItem.ToString() != "Bitte wählen")
            {
                query += " AND Typ = @Typ";
                parameters.Add(new SqlParameter("@Typ", cmbTypFilter.SelectedItem.ToString()));
            }
            if (cmbWertFilter.SelectedItem != null && cmbWertFilter.SelectedItem.ToString() != "Alle" && cmbWertFilter.SelectedItem.ToString() != "Bitte wählen")
            {
                query += " AND Wert = @Wert";
                parameters.Add(new SqlParameter("@Wert", cmbWertFilter.SelectedItem.ToString()));
            }
            if (cmbBezeichnungFilter.SelectedItem != null && cmbBezeichnungFilter.SelectedItem.ToString() != "Alle")
            {
                query += " AND Bezeichnung = @Bezeichnung";
                parameters.Add(new SqlParameter("@Bezeichnung", cmbBezeichnungFilter.SelectedItem.ToString()));
            }
            // Daten abholen
            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());

            // In Liste von LagerItem umwandeln
            var lagerListe = dt.AsEnumerable().Select(r => new LagerItem
            {
                IsSelected = false,
                HatFoto = Convert.ToBoolean(r["HatFoto"]),
                DatenblattLink = r["DatenblattLink"].ToString(),
                BestellLink = r["BestellLink"].ToString(),
                Teilenummer = r["Teilenummer"].ToString(),
                Typ = r["Typ"].ToString(),
                Wert = r["Wert"].ToString(),
                Bezeichnung = r["Bezeichnung"].ToString(),
                Lieferant = r["Lieferant"].ToString(),
                Menge = Convert.ToInt32(r["Menge"]),
                Einzelpreis = Convert.ToDecimal(r["Einzelpreis"]),
                Lagermenge_min = r["Lagermenge_min"] != DBNull.Value ? Convert.ToInt32(r["Lagermenge_min"]) : 0,
                Lagermenge_max = r["Lagermenge_max"] != DBNull.Value ? Convert.ToInt32(r["Lagermenge_max"]) : 0,
                Lagerplatz = r["Lagerplatz"].ToString(),
                Letzte_Aktualisierung = r["letzte_Aktualisierung"] != DBNull.Value
                                              ? Convert.ToDateTime(r["letzte_Aktualisierung"])
                                              : DateTime.MinValue

            }).ToList();
            // Liste als ItemsSource setzen
            dgLager.ItemsSource = lagerListe;

            //dgLager.ItemsSource = DatabaseHelper.ExecuteQuery(query, parameters.ToArray()).DefaultView;
        }
        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string comboBoxName = "";
            if (sender is ComboBox comboBox)
            {
                comboBoxName = comboBox.Name;
            }
            if (comboBoxName == "cmbTypFilter" && !aktualisiert && !zurücksetzen)
            {
                aktualisiert = true;
                string selectedTyp = cmbTypFilter.SelectedItem?.ToString();
                LoadDependentFilter(selectedTyp);
            }
            else if (comboBoxName == "cmbWertFilter" && !aktualisiert && !zurücksetzen)
            {
                aktualisiert = true;
                string selectedTyp = cmbWertFilter.SelectedItem?.ToString();
                LoadDependentFilter2(selectedTyp);
            }
            else if (comboBoxName == "cmbBezeichnungFilter" && !aktualisiert && !zurücksetzen)
            {

            }
            LoadLager();
            aktualisiert = false;
        }
        public Lager()
        {
            InitializeComponent();
            LoadLagerGrid();
            LoadFilterLists();
        }
        private void LoadLagerGrid()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT {LagerSpalten} FROM {Lagerverwaltung.SQLLager}");
            lagerListe = dt.AsEnumerable().Select(r => new LagerItem
            {
                IsSelected = false,
                HatFoto = Convert.ToBoolean(r["HatFoto"]),
                DatenblattLink = r["DatenblattLink"].ToString(),
                BestellLink = r["BestellLink"].ToString(),
                Teilenummer = r["Teilenummer"].ToString(),
                Typ = r["Typ"].ToString(),
                Wert = r["Wert"].ToString(),
                Menge = Convert.ToInt32(r["Menge"]),
                Bezeichnung = r["Bezeichnung"].ToString(),
                Lieferant = r["Lieferant"].ToString(),
                Einzelpreis = Convert.ToDecimal(r["Einzelpreis"]),
                Lagermenge_min = r["Lagermenge_min"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(r["Lagermenge_min"]),
                Lagermenge_max = r["Lagermenge_max"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(r["Lagermenge_max"]),
                //Maximum = Convert.ToInt32(r["Lagermenge_max"]),
                Lagerplatz = r["Lagerplatz"].ToString(),
                Letzte_Aktualisierung = r["letzte_Aktualisierung"] == DBNull.Value
                    ? DateTime.MinValue : Convert.ToDateTime(r["letzte_Aktualisierung"])
            }).ToList();

            dgLager.ItemsSource = lagerListe;
        }
        private void LoadFilterLists()
        {
            var typen = lagerListe.Select(x => x.Typ).Distinct().OrderBy(x => x).ToList();
            cmbTypFilter.ItemsSource = typen;

            var werte = lagerListe.Select(x => x.Wert).Distinct().OrderBy(x => x).ToList();
            cmbWertFilter.ItemsSource = werte;

            var bezeichnungen = lagerListe.Select(x => x.Bezeichnung).Distinct().OrderBy(x => x).ToList();
            cmbBezeichnungFilter.ItemsSource = bezeichnungen;
        }
        private void BtnAusbuchen_Click(object sender, RoutedEventArgs e)
        {
            if (dgLager.SelectedItem is LagerItem selectedItem)
            {
                WarenausgangDialog dialog = new WarenausgangDialog(
                    selectedItem.Teilenummer, selectedItem.Typ, selectedItem.Wert, selectedItem.Bezeichnung, 1);
                if (dialog.ShowDialog() == true)
                {
                    int ausbuchMenge = dialog.Menge;
                    if (ausbuchMenge > selectedItem.Menge) ausbuchMenge = selectedItem.Menge;

                    string projekt = dialog.Projekt;
                    string kunde = dialog.Kunde;

                    // Lager aktualisieren
                    int neueMenge = selectedItem.Menge - ausbuchMenge;
                    string sqlLager = $@"UPDATE {Lagerverwaltung.SQLLager} 
                                    SET Menge = " + neueMenge + @", letzte_Aktualisierung = '" + DateTime.Now.ToString("yyyy-MM-dd") + @"'
                                    WHERE Teilenummer = '" + selectedItem.Teilenummer.Replace("'", "''") + "'";
                    DatabaseHelper.ExecuteQuery(sqlLager);

                    // Warenausgang eintragen
                    string sqlAusgang = $@"INSERT INTO {Lagerverwaltung.SQLWarenausgang} (Buchungsdatum, Teilenummer, Menge, Typ, Wert, Bezeichnung, Projekt, Kunde, Einzelpreis, Status)
                                      VALUES ('" + DateTime.Now.ToString("yyyy-MM-dd") + @"',
                                              '" + selectedItem.Teilenummer.Replace("'", "''") + @"',
                                              " + ausbuchMenge + @",
                                                '" + selectedItem.Typ.Replace("'", "''") + @"',
                                                '" + selectedItem.Wert.Replace("'", "''") + @"',
                                                '" + selectedItem.Bezeichnung.Replace("'", "''") + @"',
                                              '" + projekt.Replace("'", "''") + @"',
                                              '" + kunde.Replace("'", "''") + @"',
                                                " + selectedItem.Einzelpreis.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + @",
                                              'gebucht')";
                    DatabaseHelper.ExecuteQuery(sqlAusgang);
                    string logging = DatabaseHelper.sqlLogging + $@"'Info', 'Warenausgang','Artikel {selectedItem.Teilenummer.Replace("'", "''")} wurden {ausbuchMenge} Stck. ausgebucht')"; ;
                    DatabaseHelper.ExecuteNonQuery(logging);
                    MessageBox.Show("Ausgewählte Positionen wurden ausgebucht.");
                }
                Filter_SelectionChanged(null, null);
            }
        }
        private void BtnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            zurücksetzen = true;
            // Auswahl der Filter zurücksetzen
            cmbTypFilter.SelectedIndex = -1;
            cmbWertFilter.SelectedIndex = -1;
            cmbBezeichnungFilter.SelectedIndex = -1;

            // Grid wieder vollständig laden
            LoadLager();
            zurücksetzen = false;
        }
        private void BtnPositionAendern_Click(object sender, RoutedEventArgs e)
        {
            if (!(dgLager.SelectedItem is LagerItem selectedItem))
                return;

            try
            {
                var editWindow = new LagerEditWindow(selectedItem) { Owner = this };
                if (editWindow.ShowDialog() == true)
                {
                    LoadLager();
                    dgLager.SelectedItem = dgLager.Items.OfType<LagerItem>()
                        .FirstOrDefault(x => x.Teilenummer == selectedItem.Teilenummer);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Die Position konnte nicht geladen oder aktualisiert werden:\n" + ex.Message,
                    "Lagerverwaltung", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnFoto_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is LagerItem item)
            {
                try
                {
                    byte[] foto = LagerEditWindow.LadeFoto(item.Teilenummer);
                    if (foto == null)
                    {
                        MessageBox.Show(this, "Für dieses Teil ist kein Foto vorhanden.");
                        LoadLager();
                        return;
                    }
                    LagerEditWindow.ZeigeFoto(this, foto, item.Teilenummer);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Das Foto konnte nicht geöffnet werden:\n" + ex.Message);
                }
            }
        }

        private void BtnDatenblatt_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is LagerItem item)
                LagerEditWindow.OeffneLink(this, item.DatenblattLink);
        }

        private void BtnBestellung_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is LagerItem item)
                LagerEditWindow.OeffneLink(this, item.BestellLink);
        }

        private void BtnSchliessen_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
    public class LagerItem : INotifyPropertyChanged
    {
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }
        public string Teilenummer { get; set; }
        public string Typ { get; set; }
        public string Wert { get; set; }
        public int Menge { get; set; }
        public string Bezeichnung { get; set; }
        public string Lieferant { get; set; }
        public decimal Einzelpreis { get; set; }
        public int Lagermenge_min { get; set; }
        public int Lagermenge_max { get; set; }
        public string Lagerplatz { get; set; }
        public string DatenblattLink { get; set; }
        public string BestellLink { get; set; }
        public bool HatFoto { get; set; }
        public bool HatDatenblatt => !string.IsNullOrWhiteSpace(DatenblattLink);
        public bool HatBestellLink => !string.IsNullOrWhiteSpace(BestellLink);

        public LagerItem Kopie() => (LagerItem)MemberwiseClone();
        public DateTime Letzte_Aktualisierung { get; set; }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
