using Lagerverwaltung.Data;
using System;
using System.Data.SqlClient;
using System.Deployment.Application;
using System.Reflection;
using System.Windows;

namespace Lagerverwaltung.Views
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            var txtVersion = GetPublishVersion();
            this.Title = $"Lagerverwaltung {txtVersion}";
        }
        public static string GetPublishVersion()
        {
            Lagerverwaltung lagerverwaltung = new Lagerverwaltung();
            if (ApplicationDeployment.IsNetworkDeployed)
            {
                Lagerverwaltung.SQLBestellung = "Prod_Bestellung";
                Lagerverwaltung.SQLLager = "Prod_Lager";
                Lagerverwaltung.SQLLogging = "Prod_Logging";
                Lagerverwaltung.SQLWarenausgang = "Prod_Warenausgang";
                Lagerverwaltung.SQLWareneingang = "Prod_Wareneingang";
                Lagerverwaltung.SQLLagernummern = "Prod_Lagernummern";
                Lagerverwaltung.SQLKunden = "Prod_Kunden";
                Lagerverwaltung.SQLProjekte = "Prod_Projekte";


                return "V" + ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
            }
            Lagerverwaltung.SQLBestellung = "Test_Bestellung";
            Lagerverwaltung.SQLLager = "Test_Lager";
            Lagerverwaltung.SQLLogging = "Test_Logging";
            Lagerverwaltung.SQLWarenausgang = "Test_Warenausgang";
            Lagerverwaltung.SQLWareneingang = "Test_Wareneingang";
            Lagerverwaltung.SQLLagernummern = "Test_Lagernummern";
            Lagerverwaltung.SQLKunden = "Test_Kunden";
            Lagerverwaltung.SQLProjekte = "Test_Projekte";
            return "Testmodus";
        }

        private void Bestellungen_Click(object sender, RoutedEventArgs e)
        {
            new Bestellungen().ShowDialog();
        }

        private void Wareneingang_Click(object sender, RoutedEventArgs e)
        {
            new Wareneingang().ShowDialog();
        }

        private void Lager_Click(object sender, RoutedEventArgs e)
        {
            new Lager().ShowDialog();
        }

        private void Warenausgang_Click(object sender, RoutedEventArgs e)
        {
            new Warenausgang().ShowDialog();
        }
        private void Logging_Click(object sender, RoutedEventArgs e)
        {
            new Logging().ShowDialog();
        }
        //private void Kunden_Click(object sender, RoutedEventArgs e)
        //{
        //    new Kunden().ShowDialog();
        //}
        private void Rechnungen_Click(object sender, RoutedEventArgs e)
        {
        }
        private void Artikelnummern_Click(object sender, RoutedEventArgs e)
        {
        }
        private void Beenden_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void KundenNeu_Click(object sender, RoutedEventArgs e)
        {
            Lagerverwaltung.Modus = KundenModus.Neu;
            var Kunden = new Kunden();
            Kunden.btnSpeichern.Content = "speichern";
            Lagerverwaltung.Modus = KundenModus.Neu;
            Kunden.ShowDialog();
        }

        private void KundenAendern_Click(object sender, RoutedEventArgs e)
        {
            Lagerverwaltung.Modus = KundenModus.Aendern;
            var Kunden = new Kunden();
            //new Kundenliste().ShowDialog();
            if (Lagerverwaltung.Modus == KundenModus.Abbruch)
            {
                Kunden.Close();
                Lagerverwaltung.Modus = KundenModus.Undefiniert;
            }
            else
            {
                Kunden.btnSpeichern.Content = "ändern";
                OpenKundenlisteAndFill(Kunden);
                if (Lagerverwaltung.Modus != KundenModus.Abbruch)
                {
                    Kunden.ShowDialog();
                }
                else
                {
                    Lagerverwaltung.Modus = KundenModus.Undefiniert;
                }
            }
        }
        string kundennr = "";
        public void OpenKundenlisteAndFill(Kunden Kunde)
        {
            var dlg = new Kundenliste();
            if (Lagerverwaltung.Modus == KundenModus.Löschen)
            {
                dlg.btnAusfuehren.Content = "löschen";
                if (dlg.ShowDialog() == true && dlg.SelectedCustomer != null)
                {
                    var row = dlg.SelectedCustomer;
                    kundennr = row["Kundennummer"]?.ToString();
                }
            }
            else if (Lagerverwaltung.Modus != KundenModus.Abbruch)
            {
                if (dlg.ShowDialog() == true && dlg.SelectedCustomer != null)
                {
                    var row = dlg.SelectedCustomer;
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
                }
            }
        }
        private void KundenLoeschen_Click(object sender, RoutedEventArgs e)
        {
            Lagerverwaltung.Modus = KundenModus.Löschen;
            var Kunde = new Kunden();
            var Kundenlist = new Kundenliste();
            Kundenlist.btnAusfuehren.Content = "löschen";
            //new Kundenliste().ShowDialog();
            if (Lagerverwaltung.Modus == KundenModus.Abbruch)
            {
                Kundenlist.Close();
                Lagerverwaltung.Modus = KundenModus.Undefiniert;
            }
            else
            {
                OpenKundenlisteAndFill(Kunde);
                if (Lagerverwaltung.Modus != KundenModus.Abbruch)
                {
                    // Beispiel: Rückfrage
                    if (MessageBox.Show("Wirklich löschen?", "Bestätigung",
                         MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        string sqlLöschen = $"Delete from {Lagerverwaltung.SQLKunden} where Kundennummer = @Kundennummer";

                        DatabaseHelper.ExecuteNonQuery(sqlLöschen,
                            new SqlParameter("@Kundennummer", kundennr));

                        MessageBox.Show("Kunde wurde erfolgreich gelöscht", "Ergebniss",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    Lagerverwaltung.Modus = KundenModus.Undefiniert;
                }
            }
        }

        private void ProjektNeu_Click(object sender, RoutedEventArgs e)
        {

            new Projekte(Projekte.ProjektModus.Neu).ShowDialog();
        }
        private void ProjektAendern_Click(object sender, RoutedEventArgs e)
        {
            new Projekte(Projekte.ProjektModus.Aendern).ShowDialog();
        }
        private void ProjektLoeschen_Click(object sender, RoutedEventArgs e)
        {
            new Projekte(Projekte.ProjektModus.Löschen).ShowDialog();
        }

        private void Info_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Lagerverwaltung\nVersion 1.0", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
    public class Lagerverwaltung
    {
        public static string SQLBestellung { get; set; }
        public static string SQLLager { get; set; }
        public static string SQLLogging { get; set; }
        public static string SQLWarenausgang { get; set; }
        public static string SQLWareneingang { get; set; }
        public static string SQLLagernummern { get; set; }
        public static string SQLKunden { get; set; }
        public static string SQLProjekte { get; set; }
        public static KundenModus Modus { get; set; }
    }
}
