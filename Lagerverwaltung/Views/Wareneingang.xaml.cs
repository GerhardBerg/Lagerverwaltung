using Lagerverwaltung.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;

namespace Lagerverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für Wareneingang.xaml
    /// </summary>
    public partial class Wareneingang : Window
    {
        private List<BestellungViewModel> bestellungen;
        private List<BestellungViewModel> wareneingang;
        public Wareneingang()
        {
            InitializeComponent();
            LadeBestellungen();
            LadeWareneingang();
        }

        private void LadeBestellungen()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT * FROM {Lagerverwaltung.SQLBestellung} WHERE Status = 'bestellt'");
            bestellungen = (from System.Data.DataRow row in dt.Rows
                            select new BestellungViewModel
                            {
                                lfd_Nr = Convert.ToInt32(row["lfd_Nr"]),
                                //Bestelldatum = row["Bestelldatum"],
                                Bestelldatum = Convert.ToDateTime(row["Bestelldatum"]),
                                Bestellmenge = Convert.ToInt32(row["Bestellmenge"]),
                                Typ = row["Typ"].ToString(),
                                Wert = row["Wert"].ToString(),
                                Bezeichnung = row["Bezeichnung"].ToString(),
                                Preis = Convert.ToDecimal(row["Preis"]),
                                Lieferant = row["Lieferant"].ToString(),
                                Artikelnummer = row["Artikelnummer"].ToString(),
                                Bestellnummer = row["Bestellnummer"].ToString(),
                                Status = row["Status"].ToString(),
                                IsSelected = false
                            }).ToList();

            dgBestellungen.ItemsSource = bestellungen;
        }
        private void LadeWareneingang()
        {
            DataTable dt2 = DatabaseHelper.ExecuteQuery($"SELECT * FROM {Lagerverwaltung.SQLWareneingang} WHERE Status = 'nicht gebucht'");
            wareneingang = (from System.Data.DataRow row in dt2.Rows
                            select new BestellungViewModel
                            {
                                lfd_Nr = Convert.ToInt32(row["lfd_Nr"]),
                                Bestelldatum = Convert.ToDateTime(row["Bestelldatum"]),
                                Bestellmenge = Convert.ToInt32(row["Bestellmenge"]),
                                Typ = row["Typ"].ToString(),
                                Wert = row["Wert"].ToString(),
                                Bezeichnung = row["Bezeichnung"].ToString(),
                                Preis = Convert.ToDecimal(row["Preis"]),
                                Lieferant = row["Lieferant"].ToString(),
                                Artikelnummer = row["Artikelnummer"].ToString(),
                                Bestellnummer = row["Bestellnummer"].ToString(),
                                Status = row["Status"].ToString(),
                                Lieferdatum = row["Lieferdatum"] as DateTime?,
                                IsSelected = false
                            }).ToList();

            dgWareneingaengeOffen.ItemsSource = wareneingang;
        }
        private void LagerUebernehmen_Click(object sender, RoutedEventArgs e)
        {
            var ausgewählte = wareneingang.Where(x => x.IsSelected).ToList();

            if (ausgewählte.Count == 0)
            {
                MessageBox.Show("Bitte mindestens einen Wareneingang auswählen.");
                return;
            }
            int wertCount = 0;
            // Vor der ersten Buchung prüfen, damit keine Namen abgeschnitten werden.
            if (ausgewählte.Any(x => (x.Lieferant ?? "").Trim().Length > 255))
            {
                MessageBox.Show("Ein Lieferantenname ist länger als 255 Zeichen. Bitte korrigieren.");
                return;
            }

            foreach (var wareneingang in ausgewählte)
            {
                // Ein leerer Lieferant darf bei Nachlieferungen keinen bestehenden Namen löschen.
                string lieferant = (wareneingang.Lieferant ?? "").Trim();
                //als erstes schauen ob es den Typ schon gibt, wenn nicht Eingabefenster von Teiletypnummer (E,010=Widerstand,001=erster Typ wird automatisch vergeben)
                // 1. Prüfen, ob Artikel (Typ+Wert) schon im Lager existiert
                string checkSql = $"SELECT COUNT(*) FROM {Lagerverwaltung.SQLLager} WHERE Typ = @Typ";
                int vorhandene = DatabaseHelper.ExecuteScalar<int>(
                    checkSql,
                    new SqlParameter("@Typ", wareneingang.Typ)
                );
                string teilenummer = null;
                if (vorhandene == 0)
                {
                    // 2. Benutzer nach Teilenummer fragen
                    //var dialog = new TeileNummerDialog(); // eigenes kleines WPF-Fenster

                    var dialog2 = new Teilenummern();
                    dialog2.txtTyp.Text = wareneingang.Typ;
                    if (dialog2.ShowDialog() == true)
                    {
                        teilenummer = dialog2.Teilenummer + "001";
                    }
                    if (teilenummer == null)
                    {
                        this.Close();
                        return;
                    }
                    decimal einzelpreis = wareneingang.Preis / wareneingang.Bestellmenge;

                    string sqlInsert = $@"INSERT INTO {Lagerverwaltung.SQLLager} (Teilenummer,Typ, Wert, Menge, Bezeichnung, Einzelpreis, letzte_Aktualisierung, Lieferant) 
                                     VALUES (@Teilenummer, @Typ, @Wert,  @Menge, @Bezeichnung, @Preis, @Datum, @Lieferant)";
                    DatabaseHelper.ExecuteNonQuery(sqlInsert,
                        new SqlParameter("@Teilenummer", teilenummer),
                        new SqlParameter("@Typ", wareneingang.Typ),
                        new SqlParameter("@Wert", wareneingang.Wert),
                        new SqlParameter("@Bezeichnung", wareneingang.Bezeichnung),
                        new SqlParameter("@Menge", wareneingang.Bestellmenge),
                        new SqlParameter("@Preis", einzelpreis),
                        new SqlParameter("@Lieferant", SqlDbType.NVarChar, 255)
                        { Value = lieferant.Length == 0 ? (object)DBNull.Value : lieferant },
                        new SqlParameter("@Datum", DateTime.Now));
                    string logging = DatabaseHelper.sqlLogging + $@"'Info', 'Lagerbuchung', 'Neuen Typ {wareneingang.Typ} und neue Teilenummer {teilenummer} angelegt')"; ;
                    DatabaseHelper.ExecuteNonQuery(logging);
                }
                else
                {
                    //Typ ist vorhanden
                    string checkSql2 = $"SELECT COUNT(*) FROM {Lagerverwaltung.SQLLager} WHERE Typ = @Typ AND Wert = @Wert";
                    wertCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar<int>(checkSql2,
                        new SqlParameter("@Typ", wareneingang.Typ),
                        new SqlParameter("@Wert", wareneingang.Wert)));

                    if (wertCount > 0)
                    {
                        string checkSql4 = $"Select Teilenummer from {Lagerverwaltung.SQLLager} where Typ = @Typ and Wert = @Wert";
                        string teilenummerAlt = DatabaseHelper.ExecuteScalar<string>(checkSql4,
                        new SqlParameter("@Typ", wareneingang.Typ),
                        new SqlParameter("@Wert", wareneingang.Wert));

                        decimal einzelpreis = wareneingang.Preis / wareneingang.Bestellmenge;
                        string checkSql3 = $"Select Einzelpreis from {Lagerverwaltung.SQLLager} where Typ = @Typ and Wert = @Wert";

                        decimal alterpreis = DatabaseHelper.ExecuteScalar<decimal>(checkSql3,
                        new SqlParameter("@Typ", wareneingang.Typ),
                        new SqlParameter("@Wert", wareneingang.Wert));


                        if (alterpreis > einzelpreis)
                        {
                            // 3a. Wenn Typ + Wert vorhanden → Menge addieren
                            string sqlUpdate = $@"UPDATE {Lagerverwaltung.SQLLager} 
                                        SET Menge = Menge + @Menge, letzte_Aktualisierung = @Datum, Lieferant = COALESCE(@Lieferant, Lieferant) 
                                        WHERE Typ = @Typ AND Wert = @Wert";
                            DatabaseHelper.ExecuteNonQuery(sqlUpdate,
                                new SqlParameter("@Menge", wareneingang.Bestellmenge),
                                new SqlParameter("@Typ", wareneingang.Typ),
                                new SqlParameter("@Wert", wareneingang.Wert),
                                new SqlParameter("@Lieferant", SqlDbType.NVarChar, 255)
                                { Value = lieferant.Length == 0 ? (object)DBNull.Value : lieferant },
                                new SqlParameter("@Datum", DateTime.Now));

                            string logging = DatabaseHelper.sqlLogging + $@"'Info', 'Lagerbuchung', 'Artikel {teilenummerAlt} vorhanden, Menge {wareneingang.Bestellmenge} hinzugefügt')"; ;
                            DatabaseHelper.ExecuteNonQuery(logging);
                        }
                        else
                        {
                            // 3b. Wenn Typ + Wert vorhanden, Neuer Preis höher als alter Preis  → Menge addieren, Preis ändern
                            string sqlUpdate = $@"UPDATE {Lagerverwaltung.SQLLager} 
                                        SET Menge = Menge + @Menge, Einzelpreis = @Einzelpreis, letzte_Aktualisierung = @Datum, Lieferant = COALESCE(@Lieferant, Lieferant)
                                        WHERE Typ = @Typ AND Wert = @Wert";
                            DatabaseHelper.ExecuteNonQuery(sqlUpdate,
                                new SqlParameter("@Menge", wareneingang.Bestellmenge),
                                new SqlParameter("@Typ", wareneingang.Typ),
                                new SqlParameter("@Wert", wareneingang.Wert),
                                new SqlParameter("@Einzelpreis", einzelpreis),
                                new SqlParameter("@Lieferant", SqlDbType.NVarChar, 255)
                                { Value = lieferant.Length == 0 ? (object)DBNull.Value : lieferant },
                                new SqlParameter("@Datum", DateTime.Now));

                            string logging = DatabaseHelper.sqlLogging + $@"'Info', 'Lagerbuchung', 'Artikel {teilenummerAlt} vorhanden, Menge {wareneingang.Bestellmenge}  hinzugefügt, Preis angepasst von {alterpreis} zu {einzelpreis}')"; ;
                            DatabaseHelper.ExecuteNonQuery(logging);
                        }
                    }
                    else
                    {
                        // 3c. Wenn Typ da, aber Wert nicht → neuen Artikel anlegen
                        // 1. Präfix der Teilenummer holen (z.B. "E021")
                        //   Angenommen: Du hast mindestens eine vorhandene Teilenummer in Lager für diesen Typ
                        string prefix = DatabaseHelper.ExecuteScalar<string>(
                            "SELECT TOP 1 LEFT(Teilenummer, LEN(Teilenummer) - 3) " +
                            $"FROM {Lagerverwaltung.SQLLager} WHERE Typ = @Typ ORDER BY Teilenummer DESC",
                            new SqlParameter("@Typ", wareneingang.Typ)
                        );

                        // 2. Höchste Zahl am Ende holen
                        int maxNummer = DatabaseHelper.ExecuteScalar<int>(
                            "SELECT ISNULL(MAX(CAST(RIGHT(Teilenummer, 3) AS INT)), 0) " +
                            $"FROM {Lagerverwaltung.SQLLager} WHERE Typ = @Typ",
                            new SqlParameter("@Typ", wareneingang.Typ)
                        );

                        // 3. Neue Nummer berechnen
                        int neueNummer = maxNummer + 1;

                        // 4. Neue Teilenummer zusammensetzen → Präfix + neueNummer
                        string neueTeilenummer = prefix + neueNummer.ToString("D3");
                        decimal einzelpreis = wareneingang.Preis / wareneingang.Bestellmenge;

                        string sqlInsert = $@"INSERT INTO {Lagerverwaltung.SQLLager} (Teilenummer,Typ, Wert, Menge, Bezeichnung, Einzelpreis, letzte_Aktualisierung, Lieferant) 
                                     VALUES (@Teilenummer, @Typ, @Wert,  @Menge, @Bezeichnung, @Einzelpreis, @Datum, @Lieferant)";
                        DatabaseHelper.ExecuteNonQuery(sqlInsert,
                            new SqlParameter("@Teilenummer", neueTeilenummer),
                            new SqlParameter("@Typ", wareneingang.Typ),
                            new SqlParameter("@Wert", wareneingang.Wert),
                            new SqlParameter("@Bezeichnung", wareneingang.Bezeichnung),
                            new SqlParameter("@Menge", wareneingang.Bestellmenge),
                            new SqlParameter("@Einzelpreis", einzelpreis),
                            new SqlParameter("@Lieferant", SqlDbType.NVarChar, 255)
                            { Value = lieferant.Length == 0 ? (object)DBNull.Value : lieferant },
                            new SqlParameter("@Datum", DateTime.Now));
                        string logging = DatabaseHelper.sqlLogging + $@"'Info', 'Lagerbuchung', 'Typ {wareneingang.Typ} vorhanden neue Teilenummer {neueTeilenummer} angelegt')"; ;
                        DatabaseHelper.ExecuteNonQuery(logging);
                    }

                }


                // Zum Schluss: Status im Wareneingang auf "gebucht" setzen
                string sqlUpdateStatus = $"UPDATE {Lagerverwaltung.SQLWareneingang} SET Status = 'gebucht' WHERE lfd_Nr = @Id";
                DatabaseHelper.ExecuteNonQuery(sqlUpdateStatus,
                    new SqlParameter("@Id", wareneingang.lfd_Nr));
                //string sqlUpdateEingang = "Delete From Bestellung WHERE Bestellnummer = @Bestellnummer AND Bestelldatum = @Bestelldatum AND Bestellmenge = @Bestellmenge AND Typ = @Typ AND Wert = @Wert AND Bezeichnung = @Bezeichnung ";
                //DatabaseHelper.ExecuteNonQuery(sqlUpdateEingang,
                // new SqlParameter("@Bestellnummer", wareneingang.Bestellnummer),
                // new SqlParameter("@Bestelldatum", wareneingang.Bestelldatum),
                // new SqlParameter("@Bestellmenge", wareneingang.Bestellmenge),
                // new SqlParameter("@Typ", wareneingang.Typ),
                // new SqlParameter("@Wert", wareneingang.Wert),
                // new SqlParameter("@Bezeichnung", wareneingang.Bezeichnung));
                //string logging2 = DatabaseHelper.sqlLogging + $@"'Info', 'Position aus Bestellungen gelöscht')"; ;
                //DatabaseHelper.ExecuteNonQuery(logging2);
            }

            LadeWareneingang();
        }
        private void BtnUebernehmen_Click(object sender, RoutedEventArgs e)
        {
            var ausgewaehlte = bestellungen.Where(b => b.IsSelected).ToList();

            if (ausgewaehlte.Count == 0)
            {
                MessageBox.Show("Bitte mindestens eine Bestellung auswählen.");
                return;
            }

            foreach (var bestellung in ausgewaehlte)
            {
                if (bestellung.Lieferdatum == null)
                {
                    MessageBox.Show($"Bitte Lieferdatum für Bestellung {bestellung.lfd_Nr} eingeben.");
                    return;
                }

                string insertSql = $@"
                    INSERT INTO {Lagerverwaltung.SQLWareneingang}
                    (Bestelldatum, Bestellmenge, Typ, Wert, Bezeichnung, Preis, Lieferant, Artikelnummer, Bestellnummer, Status, Lieferdatum)
                    VALUES
                    (@Bestelldatum, @Bestellmenge, @Typ, @Wert, @Bezeichnung, @Preis, @Lieferant, @Artikelnummer, @Bestellnummer, 'nicht gebucht', @Lieferdatum)";

                DatabaseHelper.ExecuteNonQuery(insertSql,
                    new SqlParameter("@Bestelldatum", bestellung.Bestelldatum.Date),
                    new SqlParameter("@Bestellmenge", bestellung.Bestellmenge),
                    new SqlParameter("@Typ", bestellung.Typ),
                    new SqlParameter("@Wert", bestellung.Wert),
                    new SqlParameter("@Bezeichnung", bestellung.Bezeichnung),
                    new SqlParameter("@Preis", bestellung.Preis),
                    new SqlParameter("@Lieferant", bestellung.Lieferant),
                    new SqlParameter("@Artikelnummer", bestellung.Artikelnummer),
                    new SqlParameter("@Bestellnummer", bestellung.Bestellnummer),
                    new SqlParameter("@Lieferdatum", bestellung.Lieferdatum.Value.Date));

                string updateStatusSql = $@"
                    UPDATE {Lagerverwaltung.SQLBestellung} 
                    SET Status = 'geliefert' 
                     WHERE lfd_Nr = {bestellung.lfd_Nr}";

                DatabaseHelper.ExecuteNonQuery(updateStatusSql);

                string checkSql = $"SELECT MAX(lfd_Nr) FROM {Lagerverwaltung.SQLWareneingang} ";
                int letzterEintrag = DatabaseHelper.ExecuteScalar<int>(checkSql);

                string logging = DatabaseHelper.sqlLogging + $@"'Info', 'Wareneingang', 'Ware lfd_Nr. {bestellung.lfd_Nr} ist eingegangen - Wareneingang lfd_Nr. {letzterEintrag} gebucht')"; ;
                DatabaseHelper.ExecuteNonQuery(logging);
            }
            MessageBox.Show("Wareneingang erfolgreich übernommen.");
            LadeBestellungen();
            LadeWareneingang();
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Checkbox für "Alle auswählen"
        private void chkSelectAll_Checked(object sender, RoutedEventArgs e)
        {
            if (bestellungen == null) return;
            foreach (var b in bestellungen)
                b.IsSelected = true;
            dgBestellungen.Items.Refresh();
        }
        private void chkSelectAll_Checked2(object sender, RoutedEventArgs e)
        {
            if (wareneingang == null) return;
            foreach (var b in wareneingang)
                b.IsSelected = true;
            dgWareneingaengeOffen.Items.Refresh();
        }
        private void chkSelectAll_Unchecked(object sender, RoutedEventArgs e)
        {
            if (bestellungen == null) return;
            foreach (var b in bestellungen)
                b.IsSelected = false;
            dgBestellungen.Items.Refresh();
        }
        private void chkSelectAll_Unchecked2(object sender, RoutedEventArgs e)
        {
            if (wareneingang == null) return;
            foreach (var b in wareneingang)
                b.IsSelected = false;
            dgWareneingaengeOffen.Items.Refresh();
        }
    }
    public class BestellungViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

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

        private DateTime? _lieferdatum;
        public DateTime? Lieferdatum
        {
            get => _lieferdatum;
            set
            {
                if (_lieferdatum != value)
                {
                    _lieferdatum = value;
                    OnPropertyChanged(nameof(Lieferdatum));
                }
            }
        }

        public int lfd_Nr { get; set; }
        public DateTime Bestelldatum { get; set; }
        public int Bestellmenge { get; set; }
        public string Typ { get; set; }
        public string Wert { get; set; }
        public string Bezeichnung { get; set; }
        public decimal Preis { get; set; }
        public string Lieferant { get; set; }
        public string Artikelnummer { get; set; }
        public string Bestellnummer { get; set; }
        public string Status { get; set; }

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}
