using Lagerverwaltung.Data;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;


namespace Lagerverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für Logging.xaml
    /// </summary>
    public partial class Logging : Window
    {
        ObservableCollection<LogEintrag> LogListe = new ObservableCollection<LogEintrag>(); ICollectionView view;
        public Logging()
        {
            InitializeComponent();
            LoadFilters();
            LadeLogs();

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LadeLogs();
            view = CollectionViewSource.GetDefaultView(LogListe); DataGridLogs.ItemsSource = view;
            // Typen in ComboBox füllen
            var typen = LogListe
                .Select(x => x.Typ)
                .Distinct().OrderBy(x => x)
                .ToList(); FilterTyp.ItemsSource = typen;
        }
        private void LadeLogs(string bedingung = "")
        {
            DataTable dt;
            string query = $"SELECT Logzeit, Typ, Vorgang, Bemerkung FROM {Lagerverwaltung.SQLLogging} order by Logzeit";
            if (bedingung != "Alle" && bedingung != "")
            {
                query += $" where Typ='{bedingung}'";
            }



            dt = DatabaseHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                LogListe.Add(new LogEintrag
                {
                    Logzeit = Convert.ToDateTime(row["Logzeit"]),
                    Typ = row["Typ"].ToString(),
                    Vorgang = row["Vorgang"].ToString()
                });
            }

            DataGridLogs.ItemsSource = dt.DefaultView;

        }
        private void LoadFilters()
        {
            // Projekt-Liste
            var dtProjekt = DatabaseHelper.ExecuteQuery($"SELECT DISTINCT Typ FROM {Lagerverwaltung.SQLLogging}");
            FilterTyp.Items.Clear();
            FilterTyp.Items.Add("Alle");
            foreach (DataRow r in dtProjekt.Rows)
                FilterTyp.Items.Add(r["Typ"].ToString());
            FilterTyp.SelectedIndex = 0;
        }

        private void FilterTyp_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            string selectedTyp = FilterTyp.SelectedItem.ToString();
            LadeLogs(selectedTyp);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close(); // Fenster schließen
        }
        // Placeholder Verhalten
        private void FilterTyp_GotFocus(object sender, RoutedEventArgs e)
        {
            if (FilterTyp.Text == "Typ auswählen...")
            {
                FilterTyp.Text = "";
                FilterTyp.Foreground = Brushes.Black;
            }
        }
        private void FilterTyp_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FilterTyp.Text))
            {
                FilterTyp.Text = "Typ auswählen...";
                FilterTyp.Foreground = Brushes.Gray;
            }
        }
        private void dgLogging_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            // Prüfen ob Spalte ein DateTime ist
            if (e.PropertyType == typeof(DateTime) || e.PropertyType == typeof(DateTime?))
            {
                if (e.Column is DataGridTextColumn textColumn)
                {
                    textColumn.Binding = new System.Windows.Data.Binding(e.PropertyName)
                    {
                        StringFormat = "dd.MM.yyyy hh:mm",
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
    public class LogEintrag
    {
        public DateTime Logzeit { get; set; }
        public string Typ { get; set; }
        public string Vorgang { get; set; }
    }
}
