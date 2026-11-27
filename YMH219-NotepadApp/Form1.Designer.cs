namespace YMH219_NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblDurum = new Label();
            grpListe = new GroupBox();
            txtArama = new TextBox();
            lblArama = new Label();
            cmbKategoriFiltre = new ComboBox();
            lstNotlar = new ListBox();
            btnYeniNot = new Button();
            btnNotSil = new Button();
            grpDuzenle = new GroupBox();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            lblTarihBilgi = new Label();
            btnKalin = new Button();
            btnItalik = new Button();
            btnAltiCizili = new Button();
            rtbIcerik = new RichTextBox();
            btnKaydet = new Button();
            btnTxtAktar = new Button();
            btnJsonYenile = new Button();
            grpListe.SuspendLayout();
            grpDuzenle.SuspendLayout();
            SuspendLayout();

            // lblDurum
            lblDurum.BackColor = Color.FromArgb(232, 242, 252);
            lblDurum.BorderStyle = BorderStyle.FixedSingle;
            lblDurum.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDurum.ForeColor = Color.DarkSlateBlue;
            lblDurum.Location = new Point(15, 12);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(920, 30);
            lblDurum.Text = "● Durum: Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;

            // grpListe
            grpListe.Controls.Add(btnNotSil);
            grpListe.Controls.Add(btnYeniNot);
            grpListe.Controls.Add(lstNotlar);
            grpListe.Controls.Add(cmbKategoriFiltre);
            grpListe.Controls.Add(txtArama);
            grpListe.Controls.Add(lblArama);
            grpListe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpListe.Location = new Point(15, 50);
            grpListe.Name = "grpListe";
            grpListe.Size = new Size(340, 465);
            grpListe.TabStop = false;
            grpListe.Text = "Kayıtlı Notlar";

            // lblArama
            lblArama.AutoSize = true;
            lblArama.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblArama.Location = new Point(12, 26);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(44, 15);
            lblArama.Text = "Ara:";

            // txtArama
            txtArama.Font = new Font("Segoe UI", 9F);
            txtArama.Location = new Point(55, 22);
            txtArama.Name = "txtArama";
            txtArama.PlaceholderText = "Başlık veya içerikte ara...";
            txtArama.Size = new Size(165, 23);
            txtArama.TextChanged += FiltreDegisti;

            // cmbKategoriFiltre
            cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategoriFiltre.Font = new Font("Segoe UI", 9F);
            cmbKategoriFiltre.FormattingEnabled = true;
            cmbKategoriFiltre.Items.AddRange(new object[] { "Tümü", "Genel", "Ders", "Ödev", "Kişisel", "İş" });
            cmbKategoriFiltre.Location = new Point(226, 22);
            cmbKategoriFiltre.Name = "cmbKategoriFiltre";
            cmbKategoriFiltre.SelectedIndex = 0;
            cmbKategoriFiltre.Size = new Size(102, 23);
            cmbKategoriFiltre.SelectedIndexChanged += FiltreDegisti;

            // lstNotlar
            lstNotlar.Font = new Font("Segoe UI", 9.5F);
            lstNotlar.FormattingEnabled = true;
            lstNotlar.ItemHeight = 17;
            lstNotlar.Location = new Point(12, 54);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(316, 361);
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

            // btnYeniNot
            btnYeniNot.BackColor = Color.SeaGreen;
            btnYeniNot.FlatStyle = FlatStyle.Flat;
            btnYeniNot.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnYeniNot.ForeColor = Color.White;
            btnYeniNot.Location = new Point(12, 422);
            btnYeniNot.Name = "btnYeniNot";
            btnYeniNot.Size = new Size(154, 32);
            btnYeniNot.Text = "+ Yeni Not";
            btnYeniNot.UseVisualStyleBackColor = false;
            btnYeniNot.Click += btnYeniNot_Click;

            // btnNotSil
            btnNotSil.BackColor = Color.IndianRed;
            btnNotSil.FlatStyle = FlatStyle.Flat;
            btnNotSil.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNotSil.ForeColor = Color.White;
            btnNotSil.Location = new Point(174, 422);
            btnNotSil.Name = "btnNotSil";
            btnNotSil.Size = new Size(154, 32);
            btnNotSil.Text = "Seçili Notu Sil";
            btnNotSil.UseVisualStyleBackColor = false;
            btnNotSil.Click += btnNotSil_Click;

            // grpDuzenle
            grpDuzenle.Controls.Add(btnJsonYenile);
            grpDuzenle.Controls.Add(btnTxtAktar);
            grpDuzenle.Controls.Add(btnKaydet);
            grpDuzenle.Controls.Add(rtbIcerik);
            grpDuzenle.Controls.Add(btnAltiCizili);
            grpDuzenle.Controls.Add(btnItalik);
            grpDuzenle.Controls.Add(btnKalin);
            grpDuzenle.Controls.Add(lblTarihBilgi);
            grpDuzenle.Controls.Add(cmbKategori);
            grpDuzenle.Controls.Add(lblKategori);
            grpDuzenle.Controls.Add(txtBaslik);
            grpDuzenle.Controls.Add(lblBaslik);
            grpDuzenle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpDuzenle.Location = new Point(368, 50);
            grpDuzenle.Name = "grpDuzenle";
            grpDuzenle.Size = new Size(567, 465);
            grpDuzenle.TabStop = false;
            grpDuzenle.Text = "Not İçeriği ve Düzenleme";

            // lblBaslik
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBaslik.Location = new Point(14, 28);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(46, 15);
            lblBaslik.Text = "Başlık:";

            // txtBaslik
            txtBaslik.Font = new Font("Segoe UI", 9.5F);
            txtBaslik.Location = new Point(70, 24);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.PlaceholderText = "Not başlığını girin...";
            txtBaslik.Size = new Size(275, 24);

            // lblKategori
            lblKategori.AutoSize = true;
            lblKategori.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKategori.Location = new Point(358, 28);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(59, 15);
            lblKategori.Text = "Kategori:";

            // cmbKategori
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Font = new Font("Segoe UI", 9.5F);
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Genel", "Ders", "Ödev", "Kişisel", "İş" });
            cmbKategori.Location = new Point(423, 24);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.SelectedIndex = 0;
            cmbKategori.Size = new Size(130, 24);

            // lblTarihBilgi
            lblTarihBilgi.AutoSize = true;
            lblTarihBilgi.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblTarihBilgi.ForeColor = Color.DimGray;
            lblTarihBilgi.Location = new Point(14, 57);
            lblTarihBilgi.Name = "lblTarihBilgi";
            lblTarihBilgi.Size = new Size(218, 15);
            lblTarihBilgi.Text = "Oluşturma: - | Son Güncelleme: -";

            // btnKalin
            btnKalin.BackColor = Color.Gainsboro;
            btnKalin.FlatStyle = FlatStyle.Flat;
            btnKalin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKalin.Location = new Point(445, 53);
            btnKalin.Name = "btnKalin";
            btnKalin.Size = new Size(34, 25);
            btnKalin.Text = "K";
            btnKalin.UseVisualStyleBackColor = false;
            btnKalin.Click += btnKalin_Click;

            // btnItalik
            btnItalik.BackColor = Color.Gainsboro;
            btnItalik.FlatStyle = FlatStyle.Flat;
            btnItalik.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            btnItalik.Location = new Point(483, 53);
            btnItalik.Name = "btnItalik";
            btnItalik.Size = new Size(34, 25);
            btnItalik.Text = "İ";
            btnItalik.UseVisualStyleBackColor = false;
            btnItalik.Click += btnItalik_Click;

            // btnAltiCizili
            btnAltiCizili.BackColor = Color.Gainsboro;
            btnAltiCizili.FlatStyle = FlatStyle.Flat;
            btnAltiCizili.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            btnAltiCizili.Location = new Point(521, 53);
            btnAltiCizili.Name = "btnAltiCizili";
            btnAltiCizili.Size = new Size(32, 25);
            btnAltiCizili.Text = "A";
            btnAltiCizili.UseVisualStyleBackColor = false;
            btnAltiCizili.Click += btnAltiCizili_Click;

            // rtbIcerik
            rtbIcerik.Font = new Font("Segoe UI", 10F);
            rtbIcerik.Location = new Point(14, 84);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(539, 330);
            rtbIcerik.Text = "";

            // btnKaydet
            btnKaydet.BackColor = Color.RoyalBlue;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(14, 422);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(185, 32);
            btnKaydet.Text = "Kaydet / Güncelle (JSON)";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;

            // btnTxtAktar
            btnTxtAktar.BackColor = Color.Teal;
            btnTxtAktar.FlatStyle = FlatStyle.Flat;
            btnTxtAktar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTxtAktar.ForeColor = Color.White;
            btnTxtAktar.Location = new Point(207, 422);
            btnTxtAktar.Name = "btnTxtAktar";
            btnTxtAktar.Size = new Size(175, 32);
            btnTxtAktar.Text = ".txt Olarak Dışa Aktar";
            btnTxtAktar.UseVisualStyleBackColor = false;
            btnTxtAktar.Click += btnTxtAktar_Click;

            // btnJsonYenile
            btnJsonYenile.BackColor = Color.DarkSlateGray;
            btnJsonYenile.FlatStyle = FlatStyle.Flat;
            btnJsonYenile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnJsonYenile.ForeColor = Color.White;
            btnJsonYenile.Location = new Point(390, 422);
            btnJsonYenile.Name = "btnJsonYenile";
            btnJsonYenile.Size = new Size(163, 32);
            btnJsonYenile.Text = "Dosyadan Yeniden Yükle";
            btnJsonYenile.UseVisualStyleBackColor = false;
            btnJsonYenile.Click += btnJsonYenile_Click;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(950, 530);
            Controls.Add(grpDuzenle);
            Controls.Add(grpListe);
            Controls.Add(lblDurum);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "YMH 219 - Not Defteri Uygulaması (File I/O & JSON Serileştirme)";
            grpListe.ResumeLayout(false);
            grpListe.PerformLayout();
            grpDuzenle.ResumeLayout(false);
            grpDuzenle.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblDurum;
        private GroupBox grpListe;
        private TextBox txtArama;
        private Label lblArama;
        private ComboBox cmbKategoriFiltre;
        private ListBox lstNotlar;
        private Button btnYeniNot;
        private Button btnNotSil;
        private GroupBox grpDuzenle;
        private Label lblBaslik;
        private TextBox txtBaslik;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Label lblTarihBilgi;
        private Button btnKalin;
        private Button btnItalik;
        private Button btnAltiCizili;
        private RichTextBox rtbIcerik;
        private Button btnKaydet;
        private Button btnTxtAktar;
        private Button btnJsonYenile;
    }
}