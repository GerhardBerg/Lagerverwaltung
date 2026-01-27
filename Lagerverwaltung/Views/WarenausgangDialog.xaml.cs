using Lagerverwaltung.Data;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace Lagerverwaltung.Views
{
    /// <summary>
    /// Interaktionslogik für WarenausgangDialog.xaml
    /// </summary>
    public partial class WarenausgangDialog : Window
    {
        public int Menge { get; private set; }
        public string Projekt { get; private set; }
        public string Kunde { get; private set; }
        public WarenausgangDialog(string teilenummer, string typ, string wert, string bezeichnung, int maxMenge)
        {
            InitializeComponent();
            LoadFilters();

            txtPositionInfo.Text = $"Teilenummer: {teilenummer}, Typ: {typ}, Wert: {wert}, Bezeichnung: {bezeichnung}";
            txtMenge.Text = maxMenge.ToString();
        }
        private void LoadFilters()
        {
            // Projekt-Liste
            var dtProjekt = DatabaseHelper.ExecuteQuery($"SELECT DISTINCT Projektname FROM {Lagerverwaltung.SQLProjekte}");
            cbProjekt.Items.Clear();
            cbProjekt.Items.Add("");
            cbProjekt.Items.Add("[Neues Projekt]");
            foreach (DataRow r in dtProjekt.Rows)
                cbProjekt.Items.Add(r["Projektname"].ToString());
            cbProjekt.SelectedIndex = 0;

            // Kunde-Liste
            var dtKunde = DatabaseHelper.ExecuteQuery($"SELECT DISTINCT Name FROM {Lagerverwaltung.SQLKunden}");
            cbKunden.Items.Clear();
            cbKunden.Items.Add("");
            cbKunden.Items.Add("[Neuer Kunde]");
            foreach (DataRow r in dtKunde.Rows)
                cbKunden.Items.Add(r["Name"].ToString());
            cbKunden.SelectedIndex = 0;
        }

        private void BtnBuchen_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtMenge.Text, out int menge) || menge <= 0)
            {
                MessageBox.Show("Bitte eine gültige Menge eingeben.");
                return;
            }

            Menge = menge;
            Projekt = cbProjekt.SelectedItem.ToString().Trim();
            Kunde = cbKunden.SelectedItem.ToString().Trim();
            this.DialogResult = true;
            this.Close();
        }

        private void cbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string comboBoxName = "";
            string comboBoxAuswahl = "";
            if (sender is ComboBox comboBox)
            {
                comboBoxName = comboBox.Name;
                if (comboBox.SelectedItem != null)
                {
                    comboBoxAuswahl = comboBox.SelectedItem.ToString();
                }
            }
            if (comboBoxName == "cbProjekt" && comboBoxAuswahl == "[Neues Projekt]")
            {
                new Projekte(Projekte.ProjektModus.Neu).ShowDialog();
                LoadFilters();
            }
            else if (comboBoxName == "cbKunden" && comboBoxAuswahl == "[Neuer Kunde]")
            {
                new Kunden(Kunden.KundenModus.Neu).ShowDialog();
                LoadFilters();
            }

        }
    }
}
