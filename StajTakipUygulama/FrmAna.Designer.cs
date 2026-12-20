namespace StajTakipUygulama
{
    partial class FrmAna
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabAna;
        private TabPage tpStajlar;
        private TabPage tpYeniBasvuru;
        private TabPage tpRaporLog;

        // Stajlar sekmesi
        private Label lblFiltre;
        private ComboBox cmbDurumFiltre;
        private Button btnListele;
        private DataGridView dgvStajlar;
        private Button btnOnayla;
        private Button btnReddet;
        private Button btnTamamla;

        // Yeni Başvuru sekmesi
        private Label lblOgrenci;
        private ComboBox cmbOgrenci;
        private Label lblFirma;
        private ComboBox cmbFirma;
        private Label lblDanisman;
        private ComboBox cmbDanisman;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Button btnBasvuruYap;
        private Label lblSonuc;
        private Label lblGecmis;
        private DataGridView dgvGecmis;

        // Rapor ve Log sekmesi
        private Label lblAktif;
        private DataGridView dgvAktif;
        private Label lblBolumRapor;
        private DataGridView dgvBolumRapor;
        private Label lblLog;
        private DataGridView dgvLog;

        // Durum çubuğu
        private StatusStrip stsMesaj;
        private ToolStripStatusLabel lblDurum;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabAna = new TabControl();
            tpStajlar = new TabPage();
            lblFiltre = new Label();
            cmbDurumFiltre = new ComboBox();
            btnListele = new Button();
            dgvStajlar = new DataGridView();
            btnOnayla = new Button();
            btnReddet = new Button();
            btnTamamla = new Button();

            tpYeniBasvuru = new TabPage();
            lblOgrenci = new Label();
            cmbOgrenci = new ComboBox();
            lblFirma = new Label();
            cmbFirma = new ComboBox();
            lblDanisman = new Label();
            cmbDanisman = new ComboBox();
            lblBaslangic = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBitis = new Label();
            dtpBitis = new DateTimePicker();
            btnBasvuruYap = new Button();
            lblSonuc = new Label();
            lblGecmis = new Label();
            dgvGecmis = new DataGridView();

            tpRaporLog = new TabPage();
            lblAktif = new Label();
            dgvAktif = new DataGridView();
            lblBolumRapor = new Label();
            dgvBolumRapor = new DataGridView();
            lblLog = new Label();
            dgvLog = new DataGridView();

            stsMesaj = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();

            tabAna.SuspendLayout();
            tpStajlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).BeginInit();
            tpYeniBasvuru.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).BeginInit();
            tpRaporLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLog).BeginInit();
            stsMesaj.SuspendLayout();
            SuspendLayout();

            // tabAna
            tabAna.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabAna.Controls.Add(tpStajlar);
            tabAna.Controls.Add(tpYeniBasvuru);
            tabAna.Controls.Add(tpRaporLog);
            tabAna.Location = new Point(12, 12);
            tabAna.Name = "tabAna";
            tabAna.SelectedIndex = 0;
            tabAna.Size = new Size(1036, 632);
            tabAna.TabIndex = 0;

            // tpStajlar
            tpStajlar.Controls.Add(lblFiltre);
            tpStajlar.Controls.Add(cmbDurumFiltre);
            tpStajlar.Controls.Add(btnListele);
            tpStajlar.Controls.Add(dgvStajlar);
            tpStajlar.Controls.Add(btnOnayla);
            tpStajlar.Controls.Add(btnReddet);
            tpStajlar.Controls.Add(btnTamamla);
            tpStajlar.Location = new Point(4, 24);
            tpStajlar.Name = "tpStajlar";
            tpStajlar.Padding = new Padding(8);
            tpStajlar.Size = new Size(1028, 604);
            tpStajlar.TabIndex = 0;
            tpStajlar.Text = "Stajlar";
            tpStajlar.UseVisualStyleBackColor = true;

            lblFiltre.AutoSize = true;
            lblFiltre.Location = new Point(16, 21);
            lblFiltre.Name = "lblFiltre";
            lblFiltre.Size = new Size(76, 15);
            lblFiltre.TabIndex = 0;
            lblFiltre.Text = "Durum Filtre:";

            cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurumFiltre.FormattingEnabled = true;
            cmbDurumFiltre.Items.AddRange(new object[] { "Tümü", "Başvuruldu", "Onaylandı", "Reddedildi", "Tamamlandı" });
            cmbDurumFiltre.Location = new Point(100, 17);
            cmbDurumFiltre.Name = "cmbDurumFiltre";
            cmbDurumFiltre.Size = new Size(175, 23);
            cmbDurumFiltre.TabIndex = 1;

            btnListele.Location = new Point(290, 15);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(110, 28);
            btnListele.TabIndex = 2;
            btnListele.Text = "Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;

            dgvStajlar.AllowUserToAddRows = false;
            dgvStajlar.AllowUserToDeleteRows = false;
            dgvStajlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStajlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStajlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStajlar.Location = new Point(16, 56);
            dgvStajlar.MultiSelect = false;
            dgvStajlar.Name = "dgvStajlar";
            dgvStajlar.ReadOnly = true;
            dgvStajlar.RowHeadersVisible = false;
            dgvStajlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStajlar.Size = new Size(996, 480);
            dgvStajlar.TabIndex = 3;

            btnOnayla.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnOnayla.Location = new Point(16, 552);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(130, 36);
            btnOnayla.TabIndex = 4;
            btnOnayla.Text = "Onayla";
            btnOnayla.UseVisualStyleBackColor = true;
            btnOnayla.Click += btnOnayla_Click;

            btnReddet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnReddet.Location = new Point(158, 552);
            btnReddet.Name = "btnReddet";
            btnReddet.Size = new Size(130, 36);
            btnReddet.TabIndex = 5;
            btnReddet.Text = "Reddet";
            btnReddet.UseVisualStyleBackColor = true;
            btnReddet.Click += btnReddet_Click;

            btnTamamla.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnTamamla.Location = new Point(300, 552);
            btnTamamla.Name = "btnTamamla";
            btnTamamla.Size = new Size(130, 36);
            btnTamamla.TabIndex = 6;
            btnTamamla.Text = "Tamamla";
            btnTamamla.UseVisualStyleBackColor = true;
            btnTamamla.Click += btnTamamla_Click;

            // tpYeniBasvuru
            tpYeniBasvuru.Controls.Add(lblOgrenci);
            tpYeniBasvuru.Controls.Add(cmbOgrenci);
            tpYeniBasvuru.Controls.Add(lblFirma);
            tpYeniBasvuru.Controls.Add(cmbFirma);
            tpYeniBasvuru.Controls.Add(lblDanisman);
            tpYeniBasvuru.Controls.Add(cmbDanisman);
            tpYeniBasvuru.Controls.Add(lblBaslangic);
            tpYeniBasvuru.Controls.Add(dtpBaslangic);
            tpYeniBasvuru.Controls.Add(lblBitis);
            tpYeniBasvuru.Controls.Add(dtpBitis);
            tpYeniBasvuru.Controls.Add(btnBasvuruYap);
            tpYeniBasvuru.Controls.Add(lblSonuc);
            tpYeniBasvuru.Controls.Add(lblGecmis);
            tpYeniBasvuru.Controls.Add(dgvGecmis);
            tpYeniBasvuru.Location = new Point(4, 24);
            tpYeniBasvuru.Name = "tpYeniBasvuru";
            tpYeniBasvuru.Padding = new Padding(8);
            tpYeniBasvuru.Size = new Size(1028, 604);
            tpYeniBasvuru.TabIndex = 1;
            tpYeniBasvuru.Text = "Yeni Başvuru";
            tpYeniBasvuru.UseVisualStyleBackColor = true;

            lblOgrenci.AutoSize = true;
            lblOgrenci.Location = new Point(20, 26);
            lblOgrenci.Name = "lblOgrenci";
            lblOgrenci.Size = new Size(51, 15);
            lblOgrenci.TabIndex = 0;
            lblOgrenci.Text = "Öğrenci:";

            cmbOgrenci.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOgrenci.FormattingEnabled = true;
            cmbOgrenci.Location = new Point(110, 22);
            cmbOgrenci.Name = "cmbOgrenci";
            cmbOgrenci.Size = new Size(370, 23);
            cmbOgrenci.TabIndex = 1;
            cmbOgrenci.SelectedIndexChanged += cmbOgrenci_SelectedIndexChanged;

            lblFirma.AutoSize = true;
            lblFirma.Location = new Point(20, 64);
            lblFirma.Name = "lblFirma";
            lblFirma.Size = new Size(40, 15);
            lblFirma.TabIndex = 2;
            lblFirma.Text = "Firma:";

            cmbFirma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFirma.FormattingEnabled = true;
            cmbFirma.Location = new Point(110, 60);
            cmbFirma.Name = "cmbFirma";
            cmbFirma.Size = new Size(370, 23);
            cmbFirma.TabIndex = 3;

            lblDanisman.AutoSize = true;
            lblDanisman.Location = new Point(20, 102);
            lblDanisman.Name = "lblDanisman";
            lblDanisman.Size = new Size(63, 15);
            lblDanisman.TabIndex = 4;
            lblDanisman.Text = "Danışman:";

            cmbDanisman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDanisman.FormattingEnabled = true;
            cmbDanisman.Location = new Point(110, 98);
            cmbDanisman.Name = "cmbDanisman";
            cmbDanisman.Size = new Size(370, 23);
            cmbDanisman.TabIndex = 5;

            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(525, 26);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(92, 15);
            lblBaslangic.TabIndex = 6;
            lblBaslangic.Text = "Başlangıç Tarihi:";

            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(635, 22);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(200, 23);
            dtpBaslangic.TabIndex = 7;

            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(525, 64);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(63, 15);
            lblBitis.TabIndex = 8;
            lblBitis.Text = "Bitiş Tarihi:";

            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(635, 60);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(200, 23);
            dtpBitis.TabIndex = 9;

            btnBasvuruYap.Location = new Point(635, 96);
            btnBasvuruYap.Name = "btnBasvuruYap";
            btnBasvuruYap.Size = new Size(200, 34);
            btnBasvuruYap.TabIndex = 10;
            btnBasvuruYap.Text = "Başvuru Yap";
            btnBasvuruYap.UseVisualStyleBackColor = true;
            btnBasvuruYap.Click += btnBasvuruYap_Click;

            lblSonuc.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblSonuc.ForeColor = Color.DarkGreen;
            lblSonuc.Location = new Point(20, 145);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(990, 25);
            lblSonuc.TabIndex = 11;
            lblSonuc.Text = "";

            lblGecmis.AutoSize = true;
            lblGecmis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGecmis.Location = new Point(20, 184);
            lblGecmis.Name = "lblGecmis";
            lblGecmis.Size = new Size(192, 15);
            lblGecmis.TabIndex = 12;
            lblGecmis.Text = "Seçili Öğrencinin Staj Geçmişi:";

            dgvGecmis.AllowUserToAddRows = false;
            dgvGecmis.AllowUserToDeleteRows = false;
            dgvGecmis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGecmis.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecmis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGecmis.Location = new Point(20, 206);
            dgvGecmis.MultiSelect = false;
            dgvGecmis.Name = "dgvGecmis";
            dgvGecmis.ReadOnly = true;
            dgvGecmis.RowHeadersVisible = false;
            dgvGecmis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecmis.Size = new Size(990, 380);
            dgvGecmis.TabIndex = 13;

            // tpRaporLog
            tpRaporLog.Controls.Add(lblAktif);
            tpRaporLog.Controls.Add(dgvAktif);
            tpRaporLog.Controls.Add(lblBolumRapor);
            tpRaporLog.Controls.Add(dgvBolumRapor);
            tpRaporLog.Controls.Add(lblLog);
            tpRaporLog.Controls.Add(dgvLog);
            tpRaporLog.Location = new Point(4, 24);
            tpRaporLog.Name = "tpRaporLog";
            tpRaporLog.Padding = new Padding(8);
            tpRaporLog.Size = new Size(1028, 604);
            tpRaporLog.TabIndex = 2;
            tpRaporLog.Text = "Rapor ve Log";
            tpRaporLog.UseVisualStyleBackColor = true;

            lblAktif.AutoSize = true;
            lblAktif.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAktif.Location = new Point(16, 12);
            lblAktif.Name = "lblAktif";
            lblAktif.Size = new Size(192, 15);
            lblAktif.TabIndex = 0;
            lblAktif.Text = "Aktif Stajlar (vw_AktifStajlar):";

            dgvAktif.AllowUserToAddRows = false;
            dgvAktif.AllowUserToDeleteRows = false;
            dgvAktif.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvAktif.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAktif.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAktif.Location = new Point(16, 32);
            dgvAktif.MultiSelect = false;
            dgvAktif.Name = "dgvAktif";
            dgvAktif.ReadOnly = true;
            dgvAktif.RowHeadersVisible = false;
            dgvAktif.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAktif.Size = new Size(996, 165);
            dgvAktif.TabIndex = 1;

            lblBolumRapor.AutoSize = true;
            lblBolumRapor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBolumRapor.Location = new Point(16, 208);
            lblBolumRapor.Name = "lblBolumRapor";
            lblBolumRapor.Size = new Size(256, 15);
            lblBolumRapor.TabIndex = 2;
            lblBolumRapor.Text = "Bölüm Raporu (Sorgu 3.2):";

            dgvBolumRapor.AllowUserToAddRows = false;
            dgvBolumRapor.AllowUserToDeleteRows = false;
            dgvBolumRapor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvBolumRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBolumRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBolumRapor.Location = new Point(16, 228);
            dgvBolumRapor.MultiSelect = false;
            dgvBolumRapor.Name = "dgvBolumRapor";
            dgvBolumRapor.ReadOnly = true;
            dgvBolumRapor.RowHeadersVisible = false;
            dgvBolumRapor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBolumRapor.Size = new Size(996, 130);
            dgvBolumRapor.TabIndex = 3;

            lblLog.AutoSize = true;
            lblLog.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLog.Location = new Point(16, 369);
            lblLog.Name = "lblLog";
            lblLog.Size = new Size(220, 15);
            lblLog.TabIndex = 4;
            lblLog.Text = "Staj Durum Logları (Son 50 Kayıt):";

            dgvLog.AllowUserToAddRows = false;
            dgvLog.AllowUserToDeleteRows = false;
            dgvLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLog.Location = new Point(16, 389);
            dgvLog.MultiSelect = false;
            dgvLog.Name = "dgvLog";
            dgvLog.ReadOnly = true;
            dgvLog.RowHeadersVisible = false;
            dgvLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLog.Size = new Size(996, 198);
            dgvLog.TabIndex = 5;

            // stsMesaj
            stsMesaj.Items.AddRange(new ToolStripItem[] { lblDurum });
            stsMesaj.Location = new Point(0, 658);
            stsMesaj.Name = "stsMesaj";
            stsMesaj.Size = new Size(1060, 22);
            stsMesaj.TabIndex = 1;
            stsMesaj.Text = "stsMesaj";

            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(36, 17);
            lblDurum.Text = "Hazır.";

            // FrmAna
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 680);
            Controls.Add(tabAna);
            Controls.Add(stsMesaj);
            MinimumSize = new Size(960, 660);
            Name = "FrmAna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staj Takip Uygulaması";
            Load += FrmAna_Load;

            tabAna.ResumeLayout(false);
            tpStajlar.ResumeLayout(false);
            tpStajlar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStajlar).EndInit();
            tpYeniBasvuru.ResumeLayout(false);
            tpYeniBasvuru.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecmis).EndInit();
            tpRaporLog.ResumeLayout(false);
            tpRaporLog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAktif).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBolumRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLog).EndInit();
            stsMesaj.ResumeLayout(false);
            stsMesaj.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}