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
                Lagerverwaltung.SQLBestellung = "Bestellung";
                Lagerverwaltung.SQLLager = "Lager";
                Lagerverwaltung.SQLLogging = "Logging";
                Lagerverwaltung.SQLWarenausgang = "Warenausgang";
                Lagerverwaltung.SQLWareneingang = "Wareneingang";
                Lagerverwaltung.SQLLagernummern = "Lagernummern";


                return "V" + ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
            }
            Lagerverwaltung.SQLBestellung = "Bestellung_Test";
            Lagerverwaltung.SQLLager = "Lager_Test";
            Lagerverwaltung.SQLLogging = "Logging_Test";
            Lagerverwaltung.SQLWarenausgang = "Warenausgang_Test";
            Lagerverwaltung.SQLWareneingang = "Wareneingang_Test";
            Lagerverwaltung.SQLLagernummern = "Lagernummern_Test";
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
    }
}
