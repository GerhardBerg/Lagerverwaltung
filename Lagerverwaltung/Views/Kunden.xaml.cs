using Lagerverwaltung.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace Lagerverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für Kunden.xaml
    /// </summary>
    public partial class Kunden : Window
    {
        public string kundennr = "";
        private readonly KundenModus _modus;
        public Kunden(KundenModus modus)
        {
            InitializeComponent();
            _modus = modus;
            SetButtonText();
        }
        private void SetButtonText()
        {
            if (_modus == KundenModus.Neu) { btnSpeichern.Content = "speichern"; }
            else if (_modus == KundenModus.Aendern) { btnSpeichern.Content = "ändern"; }
            else if (_modus == KundenModus.Löschen) { btnSpeichern.Content = "löschen"; }
        }
        private void btnSpeichern_Click(object sender, RoutedEventArgs e)
        {
            string test = btnSpeichern.Content.ToString();
            // Mini-Pflichtfeldcheck (du kannst das später schöner machen)
            if (cbAnrede.SelectedItem == null ||
                string.IsNullOrWhiteSpace(tbName.Text) ||
                string.IsNullOrWhiteSpace(tbVornameFirma.Text) ||
                string.IsNullOrWhiteSpace(tbStrasse.Text) ||
                string.IsNullOrWhiteSpace(tbHausnr.Text) ||
                string.IsNullOrWhiteSpace(tbPlz.Text) ||
                string.IsNullOrWhiteSpace(tbOrt.Text))
            {
                MessageBox.Show("Bitte alle Pflichtfelder (*) ausfüllen.");
                return;
            }

            string anrede = (cbAnrede.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString()
                            ?? cbAnrede.Text;

            string titel = (cbTitel.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString()
                           ?? cbTitel.Text;

            // GebDatum optional parsen
            object gebDatumDb = DBNull.Value;
            if (DateTime.TryParse(tbGebDatum.Text, out DateTime geb))
                gebDatumDb = geb.Date;
            string sql = "";
            if (_modus == KundenModus.Neu)
            {
                sql = $@"
                INSERT INTO {Lagerverwaltung.SQLKunden}
                (Anrede,Titel,Name,Vorname,Straße,Hausnummer,PLZ,Ort,Adresszusatz,Land,Bundesland,Landkreis,Telefon,Mobil,[E-Mail],Geburtsdatum, [Ust-ID], Info1, Info2, Info3, Info4)
                VALUES
                (@Anrede, @Titel, @Name, @VornameFirma, @Strasse, @Nr, @PLZ, @Ort, @Adresszusatz, @Land, @Bundesland, @Landkreis,
                @Tel, @Mobil, @Email, @GebDatum, @UstId, @Info1, @Info2, @Info3, @Info4);";
            }
            else if (_modus == KundenModus.Aendern)
            {
                sql = $@"
                Update {Lagerverwaltung.SQLKunden} set Anrede=@Anrede ,Titel=@Titel, Name=@Name, Vorname=@VornameFirma, Straße=@Strasse, Hausnummer=@Nr, PLZ=@PLZ, Ort=@Ort, Adresszusatz=@Adresszusatz, Land=@Land, Bundesland=@Bundesland, Landkreis=@Landkreis, Telefon=@Tel, Mobil=@Mobil, [E-Mail]=@Email, Geburtsdatum=@GebDatum, [Ust-ID]=@UstId, Info1=@Info1, Info2=@Info2, Info3=@Info3, Info4=@Info4  
                where Kundennummer = @Kundennummer";
            }

            SqlParameter[] p =
   {
        new SqlParameter("@Kundennummer", tbKundennummer.Text.Trim()),

        new SqlParameter("@Anrede", anrede),
        new SqlParameter("@Titel", (object)titel ?? DBNull.Value),

        new SqlParameter("@Name", tbName.Text.Trim()),
        new SqlParameter("@VornameFirma", tbVornameFirma.Text.Trim()),

        new SqlParameter("@Strasse", tbStrasse.Text.Trim()),
        new SqlParameter("@Nr", tbHausnr.Text.Trim()),

        new SqlParameter("@PLZ", tbPlz.Text.Trim()),
        new SqlParameter("@Ort", tbOrt.Text.Trim()),

        new SqlParameter("@Adresszusatz", ToDbNull(tbAdresszusatz.Text)),
        new SqlParameter("@Land", ToDbNull(tbLand.Text)),
        new SqlParameter("@Bundesland", ToDbNull(tbBundesland.Text)),
        new SqlParameter("@Landkreis", ToDbNull(tbLandkreis.Text)),

        new SqlParameter("@Tel", ToDbNull(tbTel.Text)),
        new SqlParameter("@Mobil", ToDbNull(tbMobil.Text)),
        new SqlParameter("@Email", ToDbNull(tbEmail.Text)),

        new SqlParameter("@GebDatum", gebDatumDb),
        new SqlParameter("@UstId", ToDbNull(tbUstId.Text)),

        new SqlParameter("@Info1", ToDbNull(tbInfo1.Text)),
        new SqlParameter("@Info2", ToDbNull(tbInfo2.Text)),
        new SqlParameter("@Info3", ToDbNull(tbInfo3.Text)),
        new SqlParameter("@Info4", ToDbNull(tbInfo4.Text))
    };

            try
            {
                int rows = DatabaseHelper.ExecuteNonQuery(sql, p);
                MessageBox.Show(rows == 1 ? "Kunde gespeichert." : "Speichern: keine Zeile geändert?");

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Speichern:\n" + ex.Message);
            }
        }
        private void btnAbbruch_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private static object ToDbNull(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return DBNull.Value;
            return text.Trim();
        }
        public static void KundenLöschen(DataRowView row)
        {
            if (MessageBox.Show("Wirklich löschen?", "Bestätigung", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                string kundennr = row["Kundennummer"]?.ToString();
                string sqlLöschen = $"Delete from {Lagerverwaltung.SQLKunden} where Kundennummer = @Kundennummer";

                DatabaseHelper.ExecuteNonQuery(sqlLöschen,
                    new SqlParameter("@Kundennummer", kundennr));

                MessageBox.Show("Kunde wurde erfolgreich gelöscht", "Ergebniss", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        public static void KundenÄndern(DataRowView row)
        {
            var Kunde = new Kunden(Kunden.KundenModus.Aendern);
            Kunde.Ueberschrift.Text = "Kundendaten ändern - Kundennummer: " + row["Kundennummer"]?.ToString();
            Kunde.tbKundennummer.Text = row["Kundennummer"]?.ToString();
            Kunde.tbName.Text = row["Name"]?.ToString();
            Kunde.tbVornameFirma.Text = row["Vorname"]?.ToString();
            Kunde.cbAnrede.Text = row["Anrede"]?.ToString();
            Kunde.cbTitel.Text = row["Titel"]?.ToString();
            Kunde.tbStrasse.Text = row["Straße"]?.ToString();
            Kunde.tbHausnr.Text = row["Hausnummer"]?.ToString();
            Kunde.tbPlz.Text = row["PLZ"]?.ToString();
            Kunde.tbOrt.Text = row["Ort"]?.ToString();
            Kunde.tbAdresszusatz.Text = row["Adresszusatz"]?.ToString();
            Kunde.tbLand.Text = row["Land"]?.ToString();
            Kunde.tbBundesland.Text = row["Bundesland"]?.ToString();
            Kunde.tbLandkreis.Text = row["Landkreis"]?.ToString();
            Kunde.tbTel.Text = row["Telefon"]?.ToString();
            Kunde.tbMobil.Text = row["Mobil"]?.ToString();
            Kunde.tbEmail.Text = row["E-mail"]?.ToString();
            if (row["Geburtsdatum"] != DBNull.Value)
            {
                Kunde.tbGebDatum.Text = ((DateTime)row["Geburtsdatum"]).ToString("dd.MM.yyyy");
            }
            else
            {
                Kunde.tbGebDatum.Text = "";
            }
            Kunde.tbUstId.Text = row["Ust-Id"]?.ToString();
            Kunde.tbInfo1.Text = row["Info1"]?.ToString();
            Kunde.tbInfo2.Text = row["Info2"]?.ToString();
            Kunde.tbInfo3.Text = row["Info3"]?.ToString();
            Kunde.tbInfo4.Text = row["Info4"]?.ToString();

            Kunde.ShowDialog();
        }
        public enum KundenModus
        {
            Undefiniert,
            Neu,
            Aendern,
            Löschen,
            Abbruch
        }
    }
}

