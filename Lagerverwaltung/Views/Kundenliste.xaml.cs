using Lagerverwaltung.Data; // falls dein DatabaseHelper dort liegt
using System;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static Lagerverwaltung.Views.Kunden;

namespace Lagerverwaltung.Views
{
    public partial class Kundenliste : Window
    {
        private readonly KundenModus _modus;
        public DataRowView SelectedCustomer { get; private set; }

        public Kundenliste(KundenModus modus)
        {
            InitializeComponent();
            _modus = modus;
            SetButtonText();
            LoadKundenListe();
        }
        private void SetButtonText()
        {
            if (_modus == KundenModus.Aendern) { btnAusfuehren.Content = "ändern"; }
            else if (_modus == KundenModus.Löschen) { btnAusfuehren.Content = "löschen"; }
        }
        private void LoadKundenListe()
        {
            // Spaltennamen ggf. anpassen!
            string sql = $"SELECT * FROM {Lagerverwaltung.SQLKunden} ORDER BY Name";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            dgKunden.ItemsSource = dt.DefaultView;
        }
        private void Uebernehmen_Click(object sender, RoutedEventArgs e)
        {
            TakeSelectionAndClose();
        }
        private void Abbrechen_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
        private void DgKunden_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            TakeSelectionAndClose();
        }
        private void TakeSelectionAndClose()
        {
            if (dgKunden.SelectedItem is DataRowView row)
            {
                SelectedCustomer = row;
                DialogResult = true;
                Close();
                DatenKundenListe(row);
            }
            else
            {
                MessageBox.Show("Bitte einen Kunden auswählen.");
            }
        }
        private void DatenKundenListe(DataRowView row)
        {
            if(_modus == KundenModus.Aendern)
            {
                Kunden.KundenÄndern(row);
            }
            else if (_modus == KundenModus.Löschen)
            {
                Kunden.KundenLöschen(row);
            }

        }       
        private void dgKundenliste_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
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
    }
}
