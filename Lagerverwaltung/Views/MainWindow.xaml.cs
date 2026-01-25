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
        private void Kunden_Click(object sender, RoutedEventArgs e)
        {
            new Kunden().ShowDialog();
        }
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
    }
}
