using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private readonly NotDeposuServisi _depoServisi;
        private List<Not> _tumNotlar = new List<Not>();
        private Not _seciliNot;

        public Form1()
        {
            InitializeComponent();
            _depoServisi = new NotDeposuServisi();
            NotlariYukleVeListele();
        }

        private void NotlariYukleVeListele()
        {
            _tumNotlar = _depoServisi.NotlariYukle(out string mesaj);
            ListeyiGuncelle();
            DurumGuncelle(mesaj, Color.DarkSlateBlue);
        }

        private void ListeyiGuncelle()
        {
            string arama = txtArama.Text.Trim();
            string kategoriFiltre = cmbKategoriFiltre.SelectedItem?.ToString() ?? "Tümü";

            IEnumerable<Not> filtrelenmis = _tumNotlar
                .OrderByDescending(n => n.GuncellemeTarihi);

            if (kategoriFiltre != "Tümü")
            {
                filtrelenmis = filtrelenmis.Where(n => n.Kategori == kategoriFiltre);
            }

            if (!string.IsNullOrEmpty(arama))
            {
                filtrelenmis = filtrelenmis.Where(n =>
                    n.Baslik.Contains(arama, StringComparison.OrdinalIgnoreCase) ||
                    n.Icerik.Contains(arama, StringComparison.OrdinalIgnoreCase));
            }

            lstNotlar.Items.Clear();
            foreach (var not in filtrelenmis)
            {
                lstNotlar.Items.Add(not);
            }
        }

        private void btnYeniNot_Click(object sender, EventArgs e)
        {
            _seciliNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            cmbKategori.SelectedIndex = 0;
            rtbIcerik.Clear();
            lblTarihBilgi.Text = "Oluşturma: Yeni Kayıt | Son Güncelleme: -";
            txtBaslik.Focus();
            DurumGuncelle("Yeni not girişi modu aktif.", Color.SeaGreen);
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            if (string.IsNullOrEmpty(baslik))
            {
                MessageBox.Show("Lütfen not için bir başlık girin.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            try
            {
                if (_seciliNot == null)
                {
                    var yeniNot = new Not
                    {
                        Baslik = baslik,
                        Kategori = cmbKategori.SelectedItem?.ToString() ?? "Genel",
                        Icerik = rtbIcerik.Text,
                        OlusturmaTarihi = DateTime.Now,
                        GuncellemeTarihi = DateTime.Now
                    };
                    _tumNotlar.Add(yeniNot);
                    _seciliNot = yeniNot;
                }
                else
                {
                    _seciliNot.Baslik = baslik;
                    _seciliNot.Kategori = cmbKategori.SelectedItem?.ToString() ?? "Genel";
                    _seciliNot.Icerik = rtbIcerik.Text;
                    _seciliNot.GuncellemeTarihi = DateTime.Now;
                }

                // Her işlemden sonra otomatik JSON serileştirme
                _depoServisi.NotlariKaydet(_tumNotlar);
                ListeyiGuncelle();
                lstNotlar.SelectedItem = _seciliNot;
                TarihEtiketiniGuncelle(_seciliNot);
                DurumGuncelle($"'{_seciliNot.Baslik}' kaydedildi ve JSON dosyasına serileştirildi.", Color.RoyalBlue);
            }
            catch (Exception ex)
            {
                DurumGuncelle("Kaydetme hatası!", Color.Crimson);
                MessageBox.Show($"Not kaydedilirken dosya hatası oluştu:\n{ex.Message}", "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNotSil_Click(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not silinecek)
            {
                MessageBox.Show("Lütfen listeden silmek istediğiniz notu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show($"'{silinecek.Baslik}' başlıklı not kalıcı olarak silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                _tumNotlar.Remove(silinecek);
                _depoServisi.NotlariKaydet(_tumNotlar);
                btnYeniNot_Click(sender, e);
                ListeyiGuncelle();
                DurumGuncelle($"'{silinecek.Baslik}' silindi ve JSON dosyası güncellendi.", Color.IndianRed);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Silme sırasında dosya hatası oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTxtAktar_Click(object sender, EventArgs e)
        {
            Not aktarilacak = _seciliNot;
            if (aktarilacak == null)
            {
                if (string.IsNullOrWhiteSpace(txtBaslik.Text))
                {
                    MessageBox.Show("Dışa aktarmak için listeden bir not seçin veya başlık girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                aktarilacak = new Not
                {
                    Baslik = txtBaslik.Text.Trim(),
                    Kategori = cmbKategori.SelectedItem?.ToString() ?? "Genel",
                    Icerik = rtbIcerik.Text
                };
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Title = "Notu Metin Dosyası (.txt) Olarak Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"{aktarilacak.Baslik}.txt"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _depoServisi.TxtOlarakDisaAktar(aktarilacak, sfd.FileName);
                DurumGuncelle($"Not düz metin olarak dışa aktarıldı: {sfd.FileName}", Color.Teal);
                MessageBox.Show("Not başarıyla .txt dosyası olarak kaydedildi.", "Dışa Aktarma Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya dışa aktarılırken hata oluştu:\n{ex.Message}", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnJsonYenile_Click(object sender, EventArgs e)
        {
            NotlariYukleVeListele();
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is not Not secilen) return;

            _seciliNot = secilen;
            txtBaslik.Text = secilen.Baslik;
            cmbKategori.SelectedItem = cmbKategori.Items.Contains(secilen.Kategori) ? secilen.Kategori : "Genel";
            rtbIcerik.Text = secilen.Icerik;
            TarihEtiketiniGuncelle(secilen);
            DurumGuncelle($"Seçili not: '{secilen.Baslik}'", Color.DarkSlateBlue);
        }

        private void FiltreDegisti(object sender, EventArgs e)
        {
            ListeyiGuncelle();
        }

        private void btnKalin_Click(object sender, EventArgs e) => YaziStiliDegistir(FontStyle.Bold);
        private void btnItalik_Click(object sender, EventArgs e) => YaziStiliDegistir(FontStyle.Italic);
        private void btnAltiCizili_Click(object sender, EventArgs e) => YaziStiliDegistir(FontStyle.Underline);

        private void YaziStiliDegistir(FontStyle stil)
        {
            Font mevcut = rtbIcerik.SelectionFont ?? rtbIcerik.Font;
            FontStyle yeniStil = mevcut.Style ^ stil;
            rtbIcerik.SelectionFont = new Font(mevcut.FontFamily, mevcut.Size, yeniStil);
            rtbIcerik.Focus();
        }

        private void TarihEtiketiniGuncelle(Not not)
        {
            lblTarihBilgi.Text = $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Son Güncelleme: {not.GuncellemeTarihi:dd.MM.yyyy HH:mm}";
        }

        private void DurumGuncelle(string mesaj, Color renk)
        {
            lblDurum.Text = $"● Durum: {mesaj}";
            lblDurum.ForeColor = renk;
        }
    }
}