using Lagerverwaltung.Data;
using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace Lagerverwaltung.Views
{
    public partial class Teilenummern : Window
    {
        private ObservableCollection<Lagernummer> _daten;
        public string Teilenummer { get; private set; }
        public Teilenummern()
        {
            InitializeComponent();
            _daten = new ObservableCollection<Lagernummer>();
            LadeBereiche();
            LadeDaten(null);
        }
        private void LadeBereiche()
        {
            cbBereich.Items.Clear();
            cbBereich.Items.Add("Alle");

            DataTable dt = DatabaseHelper.ExecuteQuery(
                $"SELECT DISTINCT Bereich FROM {Lagerverwaltung.SQLLagernummern} ORDER BY Bereich");

            foreach (DataRow row in dt.Rows)
            {
                cbBereich.Items.Add(row["Bereich"].ToString());
            }

            cbBereich.SelectedIndex = 0;
        }
        private void LadeDaten(string bereich)
        {
            _daten.Clear();

            DataTable dt;

            if (string.IsNullOrEmpty(bereich) || bereich == "Alle")
            {
                dt = DatabaseHelper.ExecuteQuery(
                    $"SELECT lfd_Nr, Teilenummer, Typ, Bereich FROM {Lagerverwaltung.SQLLagernummern}");
            }
            else
            {
                dt = DatabaseHelper.ExecuteQuery(
                    $"SELECT lfd_Nr, Teilenummer, Typ, Bereich FROM {Lagerverwaltung.SQLLagernummern} WHERE Bereich = @Bereich",
                    new SqlParameter("@Bereich", bereich));
            }

            foreach (DataRow row in dt.Rows)
            {
                _daten.Add(new Lagernummer
                {
                    lfd_Nr = (int)row["lfd_Nr"],
                    Teilenummer = row["Teilenummer"].ToString(),
                    Typ = row["Typ"].ToString(),
                    Bereich = row["Bereich"].ToString()
                });
            }

            dgLagernummern.ItemsSource = _daten;
        }
        private void cbBereich_SelectionChanged(object sender,
    System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cbBereich.SelectedItem != null)
            {
                LadeDaten(cbBereich.SelectedItem.ToString());
            }
        }
        private void BtnSpeichern_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTeilenummer.Text))
            {
                MessageBox.Show("Bitte eine Teilenummer eingeben.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTyp.Text))
            {
                //Typ aus Wareneingang übernehmen
                MessageBox.Show("Bitte einen Typ für die neue Teilenummer eingeben.");
                return;
            }
            string BuchstabeTeilenummer = txtTeilenummer.Text.Trim().Substring(0, 1).ToUpper();

            //überprüfen ob es schon Teilenummern gibt, die mit dem Buchstaben beginnen, dann den Bereich setzen ansonsten nach dem Bereich fragen und bereich einblenden
            string checkSql3 = $"SELECT TOP 1 Bereich FROM {Lagerverwaltung.SQLLagernummern} WHERE Teilenummer LIKE '{BuchstabeTeilenummer}%'";

            string bereich = DatabaseHelper.ExecuteScalar<string>(checkSql3);
            if (string.IsNullOrWhiteSpace(bereich))
            {

                if (string.IsNullOrWhiteSpace(txtBereich.Text))
                {
                    LblBereich.Visibility = Visibility;
                    txtBereich.Visibility = Visibility;
                    MessageBox.Show("Neuer Buchstabe für Teilenummer definiert - Bitte einen Bereich für die neue Teilenummer eingeben.");
                    return;
                }
            }
            else
            {
                txtBereich.Text = bereich;
            }
            DatabaseHelper.ExecuteNonQuery(
                $"INSERT INTO {Lagerverwaltung.SQLLagernummern} (Teilenummer, Typ, Bereich) " +
                "VALUES (@tn, @typ, @bereich)",
                new SqlParameter("@tn", txtTeilenummer.Text.Trim()),
                new SqlParameter("@typ", txtTyp.Text.Trim()),
                new SqlParameter("@bereich", txtBereich.Text.Trim())
            );

            LadeDaten(cbBereich.SelectedItem.ToString());
            Teilenummer = txtTeilenummer.Text.Trim();
            DialogResult = true;
            txtTeilenummer.Clear();
            txtBereich.Clear();
            txtTyp.Clear();

        }

        private void BtnAbbruch_Click(object sender, RoutedEventArgs e)
        {
            string logging = DatabaseHelper.sqlLogging + $@" 'Fehler','Abbruch'
                     'Eingeben einer neuen Teilenummer wurde Abgebrochen')"; ;
            DatabaseHelper.ExecuteNonQuery(logging);
            DialogResult = false;
        }

    }
    public class Lagernummer
    {
        public int lfd_Nr { get; set; }
        public string Teilenummer { get; set; }
        public string Typ { get; set; }
        public string Bereich { get; set; }
    }

}
