using Lagerverwaltung.Data;
using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Lagerverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für Bestellungen.xaml
    /// </summary>

    public partial class Bestellungen : Window
    {
        bool aktualisiert = false;
        bool zurücksetzen = false;
        public Bestellungen()
        {
            InitializeComponent();
            LoadFilterLists();
            LadeBestellungen();
        }
        private void LoadFilterLists()
        {
            var dt1 = DatabaseHelper.ExecuteQuery($"SELECT DISTINCT Typ FROM {Lagerverwaltung.SQLLager} WHERE Typ IS NOT NULL");
            cbTyp.Items.Clear();

            foreach (System.Data.DataRow row in dt1.Rows)
            {
                cbTyp.Items.Add(row["Typ"].ToString());
            }

            var dt2 = DatabaseHelper.ExecuteQuery($"SELECT DISTINCT Wert FROM {Lagerverwaltung.SQLLager} WHERE Wert IS NOT NULL");
            foreach (System.Data.DataRow row in dt2.Rows)
            {
                cbWert.Items.Add(row["Wert"].ToString());
            }
        }
        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var combo = sender as ComboBox;
            string comboBoxName = "";
            if (sender is ComboBox comboBox)
            {
                comboBoxName = comboBox.Name;
            }
            if (comboBoxName == "cbTyp" && !aktualisiert && !zurücksetzen)
            {
                aktualisiert = true;
                string selectedTyp = cbTyp.SelectedItem.ToString();
                LadeWerte(selectedTyp);
            }
            else if (comboBoxName == "cbWert" && !aktualisiert && !zurücksetzen)
            {
                if (cbTyp.SelectedIndex == -1)
                {
                    aktualisiert = true;
                    string selectedTyp = cbWert.SelectedItem.ToString();
                    LadeTypen(selectedTyp);
                }
            }
            aktualisiert = false;
        }
        private void LadeTypen(string selectedTyp)
        {
            var dt = DatabaseHelper.ExecuteQuery($"SELECT DISTINCT Typ FROM {Lagerverwaltung.SQLLager} WHERE Wert = @Wert AND Typ IS NOT NULL",
                new SqlParameter("@Wert", selectedTyp));
            cbTyp.Items.Clear();

            foreach (System.Data.DataRow row in dt.Rows)
            {
                cbTyp.Items.Add(row["Typ"].ToString());
            }

            if (cbTyp.Items.Count == 1)
            {
                cbTyp.SelectedIndex = 0;
            }
        }
        private void LadeWerte(string selectedTyp)
        {
            var dt = DatabaseHelper.ExecuteQuery($"SELECT DISTINCT Wert FROM {Lagerverwaltung.SQLLager} WHERE Typ = @Typ AND Wert IS NOT NULL",
                new SqlParameter("@Typ", selectedTyp));
            //var dt = DatabaseHelper.ExecuteQuery("SELECT DISTINCT Wert FROM Lager WHERE Wert IS NOT NULL");
            cbWert.Items.Clear();

            foreach (System.Data.DataRow row in dt.Rows)
            {
                cbWert.Items.Add(row["Wert"].ToString());
            }
            var dt2 = DatabaseHelper.ExecuteQuery($"SELECT DISTINCT Wert FROM {Lagerverwaltung.SQLBestellung} WHERE Typ = @Typ AND Wert IS NOT NULL and Status = 'bestellt'",
            new SqlParameter("@Typ", selectedTyp));
            foreach (System.Data.DataRow row in dt2.Rows)
            {
                cbWert.Items.Add(row["Wert"].ToString());
            }
        }
        private void LadeBestellungen()
        {
            dgBestellungen.ItemsSource = DatabaseHelper.ExecuteQuery($"SELECT * FROM {Lagerverwaltung.SQLBestellung} where Status='bestellt'").DefaultView;
        }
        private void dgBestellungen_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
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

            // OPTIONAL: Spaltenüberschrift schöner machen
            if (e.PropertyName == "Bestelldatum")
                e.Column.Header = "Datum";

            if (e.PropertyName == "ErstelltAm")
                e.Column.Header = "Erstellt";
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void Speichern_Click(object sender, RoutedEventArgs e)
        {
            string typ = "";
            string wert = "";
            try
            {
                string preisText = txtPreis.Text.Replace(',', '.');

                string sql = $@"
                    INSERT INTO {Lagerverwaltung.SQLBestellung} 
                    (Bestelldatum, Bestellmenge, Typ, Wert, Bezeichnung, Preis, Lieferant, Artikelnummer,Bestellnummer,status)
                    VALUES
                    ('{dpBestelldatum.SelectedDate:yyyy-MM-dd}',
                     {int.Parse(txtBestellmenge.Text)},
                     '{typ = cbTyp.SelectedItem?.ToString() ?? cbTyp.Text}',
                     '{wert = cbWert.SelectedItem?.ToString() ?? cbWert.Text}',
                     '{txtBezeichnung.Text}',
                     '{preisText}',
                     '{txtLieferant.Text}',
                     '{txtArtikelnummer.Text}',
                     '{txtBestellnummer.Text}',
                     'bestellt')";

                DatabaseHelper.ExecuteNonQuery(sql);
                LadeBestellungen();
                string logging = DatabaseHelper.sqlLogging + $@" 'Info', 'Bestellung',
                     'Bestellungen gespeichert {dpBestelldatum.SelectedDate:yyyy-MM-dd} , {txtBestellmenge.Text}, {typ}, {wert}, {txtBezeichnung.Text}, {preisText}, {txtLieferant.Text},{txtArtikelnummer.Text}, {txtBestellnummer.Text}')"; ;
                DatabaseHelper.ExecuteNonQuery(logging);
                MessageBox.Show("Bestellung gespeichert.");
                EingabeLeeren();
                cbWert.Items.Add(wert);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Speichern: " + ex.Message);
                //'{decimal.Parse(txtPreis.Text)}',
            }
        }
        private void EingabeLeeren()
        {
            zurücksetzen = true;
            txtBestellmenge.Text = "";
            cbWert.SelectedItem = null;
            cbWert.Text = "";
            txtBezeichnung.Text = "";
            txtPreis.Text = "";
            txtLieferant.Text = "";
            txtArtikelnummer.Text = "";
            txtBestellnummer.Text = "";
            dpBestelldatum.SelectedDate = null;
            cbTyp.SelectedIndex = -1;
            dgBestellungen.SelectedItem = null;
            cbTyp.SelectedItem = null;
            cbTyp.Text = "";
            dpBestelldatum.Focus();
            zurücksetzen = false;
        }
    }
}
