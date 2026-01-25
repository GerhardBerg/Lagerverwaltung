using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Lagerverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für Kunden.xaml
    /// </summary>
    public partial class Kunden : Window
    {
        public Kunden()
        {
            InitializeComponent();
        }
        private void btnSpeichern_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Validierung / Speichern in DB
            MessageBox.Show("Speichern geklickt.");
        }
    }
}
