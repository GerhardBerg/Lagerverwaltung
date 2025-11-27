using Lagerverwaltung.Views;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Deployment.Application;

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
            if (ApplicationDeployment.IsNetworkDeployed)
            {
                return "V" + ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
            }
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
    }
}
