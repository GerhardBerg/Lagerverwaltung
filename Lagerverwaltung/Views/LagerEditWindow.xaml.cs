using Lagerverwaltung.Data;
using Microsoft.Win32;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Globalization;
using System.Windows.Markup;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Lagerverwaltung.Views
{
    public partial class LagerEditWindow : Window
    {
        private const int MaxFotoBytes = 5 * 1024 * 1024;
        private readonly LagerItem _item;
        private readonly string _urspruenglicherLieferant;
        private byte[] _foto;
        private bool _fotoGeaendert;

        public LagerEditWindow(LagerItem item)
        {
            InitializeComponent();
            Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
            // Abbrechen darf keine Änderungen im DataGrid hinterlassen.
            _item = item.Kopie();
            _urspruenglicherLieferant = (item.Lieferant ?? "").Trim();
            DataContext = _item;
            _foto = LadeFoto(_item.Teilenummer);
            AktualisiereFoto();
        }

        internal static byte[] LadeFoto(string teilenummer)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(
                $"SELECT Foto FROM {Lagerverwaltung.SQLLager} WHERE Teilenummer = @Teilenummer",
                new SqlParameter("@Teilenummer", teilenummer));
            if (dt.Rows.Count == 0)
                throw new InvalidOperationException("Die Teilenummer existiert nicht mehr im Lager.");
            return dt.Rows[0]["Foto"] as byte[];
        }

        private static BitmapImage ErzeugeBild(byte[] foto, int breite)
        {
            using (var stream = new MemoryStream(foto))
            {
                var bild = new BitmapImage();
                bild.BeginInit();
                bild.CacheOption = BitmapCacheOption.OnLoad;
                bild.DecodePixelWidth = breite;
                bild.StreamSource = stream;
                bild.EndInit();
                bild.Freeze();
                return bild;
            }
        }

        private void AktualisiereFoto()
        {
            imgFoto.Source = null;
            txtFotoStatus.Text = "Kein Foto";
            btnFotoEntfernen.IsEnabled = _foto != null;
            btnFotoAnzeigen.IsEnabled = false;
            if (_foto == null) return;

            try
            {
                imgFoto.Source = ErzeugeBild(_foto, 360);
                txtFotoStatus.Text = "";
                btnFotoAnzeigen.IsEnabled = true;
            }
            catch (Exception)
            {
                txtFotoStatus.Text = "Foto kann nicht angezeigt werden";
            }
        }

        private void BtnFotoAuswaehlen_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Foto für das Lagerteil auswählen",
                Filter = "Bilddateien (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                CheckFileExists = true,
                Multiselect = false
            };
            if (dialog.ShowDialog(this) != true) return;

            try
            {
                byte[] foto;
                using (var stream = new FileStream(dialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (stream.Length == 0 || stream.Length > MaxFotoBytes)
                    {
                        MessageBox.Show(this, "Bitte ein Bild mit maximal 5 MB auswählen.");
                        return;
                    }
                    using (var memory = new MemoryStream())
                    {
                        stream.CopyTo(memory);
                        foto = memory.ToArray();
                    }
                }
                // Ein ungültiges Bild soll das bisherige Foto nicht ersetzen.
                ErzeugeBild(foto, 360);
                _foto = foto;
                _fotoGeaendert = true;
                AktualisiereFoto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Das Bild konnte nicht geladen werden:\n" + ex.Message);
            }
        }

        private void BtnFotoAnzeigen_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_foto != null) ZeigeFoto(this, _foto, _item.Teilenummer);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Das Bild konnte nicht angezeigt werden:\n" + ex.Message);
            }
        }

        private void BtnFotoEntfernen_Click(object sender, RoutedEventArgs e)
        {
            _foto = null;
            _fotoGeaendert = true;
            AktualisiereFoto();
        }

        internal static void ZeigeFoto(Window owner, byte[] foto, string teilenummer)
        {
            var bild = new Image { Source = ErzeugeBild(foto, 1600), Stretch = Stretch.Uniform, Margin = new Thickness(12) };
            var fenster = new Window
            {
                Owner = owner,
                Title = "Foto – " + teilenummer,
                Width = Math.Min(900, SystemParameters.WorkArea.Width),
                Height = Math.Min(700, SystemParameters.WorkArea.Height),
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = bild
            };
            fenster.ShowDialog();
        }

        private static bool IstGueltigerLink(string link)
        {
            return Uri.TryCreate(link, UriKind.Absolute, out Uri uri) &&
                   (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp) &&
                   !string.IsNullOrWhiteSpace(uri.Host);
        }

        internal static void OeffneLink(Window owner, string link)
        {
            link = (link ?? "").Trim();
            if (!IstGueltigerLink(link))
            {
                MessageBox.Show(owner, "Bitte einen gültigen Link mit http:// oder https:// eingeben.");
                return;
            }
            try
            {
                Process.Start(new ProcessStartInfo(link) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, "Der Link konnte nicht geöffnet werden:\n" + ex.Message);
            }
        }

        private void BtnDatenblatt_Click(object sender, RoutedEventArgs e) => OeffneLink(this, tbDatenblatt.Text);
        private void BtnBestellung_Click(object sender, RoutedEventArgs e) => OeffneLink(this, tbBestellung.Text);

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            foreach (var feld in new[] { tbMenge, tbEinzelpreis, tbMinimum, tbMaximum })
            {
                if (Validation.GetHasError(feld))
                {
                    MessageBox.Show(this, "Bitte die markierten Zahlenfelder prüfen.");
                    feld.Focus();
                    return;
                }
            }

            string lieferant = tbLieferant.Text.Trim();
            bool lieferantGeaendert = !string.Equals(lieferant, _urspruenglicherLieferant, StringComparison.Ordinal);
            string datenblatt = tbDatenblatt.Text.Trim();
            string bestellung = tbBestellung.Text.Trim();
            if ((datenblatt.Length != 0 && !IstGueltigerLink(datenblatt)) ||
                (bestellung.Length != 0 && !IstGueltigerLink(bestellung)))
            {
                MessageBox.Show(this, "Datenblatt- und Bestell-Link müssen mit http:// oder https:// beginnen.");
                return;
            }

            try
            {
                string query = $@"UPDATE {Lagerverwaltung.SQLLager} SET
                    Typ = @Typ, Wert = @Wert, Menge = @Menge, Bezeichnung = @Bezeichnung,
                    Einzelpreis = @Einzelpreis, Lagermenge_min = @Minimum, Lagermenge_max = @Maximum,
                    Lagerplatz = @Lagerplatz, Letzte_Aktualisierung = @Datum,
                    DatenblattLink = @Datenblatt, BestellLink = @Bestellung"
                    + (lieferantGeaendert ? ", Lieferant = @Lieferant" : "")
                    + (_fotoGeaendert ? ", Foto = @Foto" : "")
                    + " WHERE Teilenummer = @Teilenummer";

                var parameter = new System.Collections.Generic.List<SqlParameter>
                {
                    new SqlParameter("@Teilenummer", _item.Teilenummer),
                    new SqlParameter("@Typ", _item.Typ),
                    new SqlParameter("@Wert", _item.Wert),
                    new SqlParameter("@Menge", _item.Menge),
                    new SqlParameter("@Bezeichnung", _item.Bezeichnung),
                    new SqlParameter("@Einzelpreis", _item.Einzelpreis),
                    new SqlParameter("@Minimum", _item.Lagermenge_min),
                    new SqlParameter("@Maximum", _item.Lagermenge_max),
                    new SqlParameter("@Lagerplatz", _item.Lagerplatz),
                    new SqlParameter("@Datum", DateTime.Now),
                    new SqlParameter("@Datenblatt", SqlDbType.NVarChar, 2048) { Value = datenblatt.Length == 0 ? (object)DBNull.Value : datenblatt },
                    new SqlParameter("@Bestellung", SqlDbType.NVarChar, 2048) { Value = bestellung.Length == 0 ? (object)DBNull.Value : bestellung }
                };
                if (lieferantGeaendert)
                    parameter.Add(new SqlParameter("@Lieferant", SqlDbType.NVarChar, 255)
                    { Value = lieferant.Length == 0 ? (object)DBNull.Value : lieferant });
                if (_fotoGeaendert)
                    parameter.Add(new SqlParameter("@Foto", SqlDbType.VarBinary, -1) { Value = (object)_foto ?? DBNull.Value });

                int anzahl = DatabaseHelper.ExecuteNonQuery(query, parameter.ToArray());
                if (anzahl == 0)
                {
                    MessageBox.Show(this, "Die Teilenummer wurde in der Datenbank nicht mehr gefunden.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Die Änderungen konnten nicht gespeichert werden:\n" + ex.Message);
                return;
            }

            // Ein Fehler beim Logging darf nicht als fehlgeschlagene Speicherung erscheinen.
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    $"INSERT INTO {Lagerverwaltung.SQLLogging} (Logzeit, Typ, Vorgang, Bemerkung) VALUES (@Zeit, @Typ, @Vorgang, @Bemerkung)",
                    new SqlParameter("@Zeit", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")),
                    new SqlParameter("@Typ", "Info"),
                    new SqlParameter("@Vorgang", "Änderung"),
                    new SqlParameter("@Bemerkung", "Artikel " + _item.Teilenummer + " wurde geändert"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Die Änderungen wurden gespeichert. Das Logging ist fehlgeschlagen:\n" + ex.Message);
            }

            DialogResult = true;
        }
    }
}
