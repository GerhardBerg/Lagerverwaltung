using Lagerverwaltung.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Lagerverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für Projekte.xaml
    /// </summary>
    public partial class Projekte : Window
    {
        private readonly ProjektModus _modus;
        private int? _selectedProjektId = null;
        public Projekte(ProjektModus modus)
        {
            InitializeComponent();
            _modus = modus;

            SetButtonVisible();
            SetupMode();
        }
        private void SetupMode()
        {
            if (_modus != ProjektModus.Abbruch)
            {
                LoadProjektListe();
            }
            if (_modus == ProjektModus.Löschen)
            {
                // Alle Eingabefelder deaktivieren
                txtProjektNr.IsEnabled = false;
                txtProjektName.IsEnabled = false;
                txtProjektBeschreibung.IsEnabled = false;
                txtProjektStart.IsEnabled = false;
                txtProjektEnde.IsEnabled = false;
                txtProjektKunde.IsEnabled = false;
            }
            if (_modus == ProjektModus.Neu)
            {

            }
        }
        private void SetButtonVisible()
        {
            if (_modus == ProjektModus.Neu) { 
                btnProjektNeu.Visibility = Visibility.Visible;
                txtProjektNr.Visibility = Visibility.Hidden;
                lbProjektNr.Visibility = Visibility.Hidden;
            }
            else if (_modus == ProjektModus.Aendern) { btnProjektÄndern.Visibility = Visibility.Visible; }
            else if (_modus == ProjektModus.Löschen) { btnProjektLöschen.Visibility = Visibility.Visible; }
        }

        private void LoadProjektListe()
        {
            // Spaltennamen bitte an deine Tabelle anpassen!
            // Minimal sinnvoll: ID + Name + Ort (oder was du hast)
            string sql = $"SELECT Projektnummer, Projektname, Beschreibung, Startdatum, Enddatum, Kunde FROM {Lagerverwaltung.SQLProjekte} ORDER BY Projektnummer";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql);

            dgProjekt.ItemsSource = dt.DefaultView;
        }
        private void dgProjekt_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgProjekt.SelectedItem is DataRowView row && _modus != ProjektModus.Neu)
            {
                _selectedProjektId = Convert.ToInt32(row["Projektnummer"]);
                txtProjektNr.Text = row["Projektnummer"]?.ToString();
                txtProjektName.Text = row["Projektname"]?.ToString();
                txtProjektStart.Text =
                    row["Startdatum"] == DBNull.Value
                    ? ""
                    : ((DateTime)row["Startdatum"]).ToString("dd.MM.yyyy");
                txtProjektEnde.Text =
                    row["Enddatum"] == DBNull.Value
                    ? ""
                    : ((DateTime)row["Enddatum"]).ToString("dd.MM.yyyy");
                txtProjektKunde.Text = row["Kunde"]?.ToString();
                txtProjektBeschreibung.Text = row["Beschreibung"]?.ToString();
            }
        }
        private void dgProjektliste_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            // Prüfen ob Spalte ein DateTime ist
            if (e.PropertyType == typeof(DateTime) || e.PropertyType == typeof(DateTime?))
            {
                if (e.Column is DataGridTextColumn textColumn)
                {
                    textColumn.Binding = new System.Windows.Data.Binding(e.PropertyName)
                    {
                        StringFormat = "dd.MM.yyyy",
                        ConverterCulture = CultureInfo.GetCultureInfo("de-DE")
                    };
                }
            }
        }
        private void btnAendern_Click(object sender, RoutedEventArgs e)
        {
            // Mini-Pflichtfeldcheck (du kannst das später schöner machen)
            if (string.IsNullOrWhiteSpace(txtProjektNr.Text) ||
                string.IsNullOrWhiteSpace(txtProjektName.Text) ||
                string.IsNullOrWhiteSpace(txtProjektBeschreibung.Text) ||
                string.IsNullOrWhiteSpace(txtProjektStart.Text))
            {
                MessageBox.Show("Bitte alle Pflichtfelder (*) ausfüllen.");
                return;
            }

            string sqlAendern = $@"UPDATE {Lagerverwaltung.SQLProjekte} SET 
            Projektname = @Projektname,
            Beschreibung = @Beschreibung,
            Startdatum = @Startdatum,
            Enddatum = @Enddatum,
            Kunde = @Kunde 
            WHERE Projektnummer = @Projektnummer";
            DatabaseHelper.ExecuteNonQuery(sqlAendern,
                new SqlParameter("@Projektnummer", txtProjektNr.Text),
                new SqlParameter("@Projektname", txtProjektName.Text),
                new SqlParameter("@Beschreibung", txtProjektBeschreibung.Text),
                new SqlParameter("@Startdatum", txtProjektStart.Text),
                new SqlParameter("@Enddatum", ToDbNull(txtProjektEnde.Text)),
                new SqlParameter("@Kunde", ToDbNull(txtProjektKunde.Text)));

            MessageBox.Show("Projekt wurde erfolgreich geändert.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);

        }
        private static object ToDbNull(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return DBNull.Value;
            return text.Trim();
        }
        private void btnNeu_Click(object sender, RoutedEventArgs e)
        {
            // Mini-Pflichtfeldcheck (du kannst das später schöner machen)
            if (string.IsNullOrWhiteSpace(txtProjektName.Text) ||
                string.IsNullOrWhiteSpace(txtProjektBeschreibung.Text) ||
                string.IsNullOrWhiteSpace(txtProjektStart.Text))
            {
                MessageBox.Show("Bitte alle Pflichtfelder (*) ausfüllen.");
                return;
            }
            string status = "";
            if (string.IsNullOrWhiteSpace(txtProjektEnde.Text))
            {
                status = "In Arbeit";
            }
            else
            {
                status = "Beendet";
            }


            string sql = $@"INSERT INTO {Lagerverwaltung.SQLProjekte} 
                            (Projektname, Beschreibung, Status, Startdatum, Enddatum, Kunde) 
                        VALUES 
                            (@Projektname, @Beschreibung, @Status, @Startdatum, @Enddatum, @Kunde)";
            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Projektnummer", txtProjektNr.Text),
                new SqlParameter("@Projektname", txtProjektName.Text),
                new SqlParameter("@Beschreibung", txtProjektBeschreibung.Text),
                new SqlParameter("@Status", status),
                new SqlParameter("@Startdatum", txtProjektStart.Text),
                new SqlParameter("@Enddatum", ToDbNull(txtProjektEnde.Text)),
                new SqlParameter("@Kunde", ToDbNull(txtProjektKunde.Text)));
           
            MessageBox.Show("Neues Projekt wurde hinzugefügt.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();

        }
        private void btnLöschen_Click(object sender, RoutedEventArgs e)
        {
            string sql = $@"DELETE FROM {Lagerverwaltung.SQLProjekte} 
                        WHERE Projektnummer = @Projektnummer";
            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Projektnummer", txtProjektNr.Text));

            MessageBox.Show("Projekt wurde erfolgreich gelöscht.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();

        }
        private void btnAbbruch_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        public enum ProjektModus
        {
            Neu,
            Aendern,
            Löschen,
            Abbruch,
            Undeffiniert
        }
    }
}
