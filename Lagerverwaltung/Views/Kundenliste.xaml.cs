using Lagerverwaltung.Data; // falls dein DatabaseHelper dort liegt
using System;
using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Lagerverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für Kundenliste.xaml
    /// </summary>
    public partial class Kundenliste : Window
    {

        public DataRowView SelectedCustomer { get; private set; }

        public Kundenliste()
        {
            InitializeComponent();
            LoadKundenListe();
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
            Lagerverwaltung.Modus = KundenModus.Abbruch;

            Close();
        }

        private void dgKunden_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            TakeSelectionAndClose();
        }

        private void TakeSelectionAndClose()
        {
            if (dgKunden.SelectedItem is DataRowView row)
            {
                SelectedCustomer = row;
                DialogResult = true;
                Lagerverwaltung.Modus = KundenModus.Aendern;
                Close();
            }
            else
            {
                MessageBox.Show("Bitte einen Kunden auswählen.");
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
    public enum KundenModus
    {
        Undefiniert,
        Neu,
        Aendern,
        Abbruch
    }
}
