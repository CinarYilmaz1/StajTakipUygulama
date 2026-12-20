using Microsoft.Data.SqlClient;
using StajTakipUygulama.Data;

namespace StajTakipUygulama
{
    public partial class FrmAna : Form
    {
        private Db? _db;
        private bool _yukleniyor;

        public FrmAna()
        {
            InitializeComponent();
        }

        private void FrmAna_Load(object? sender, EventArgs e)
        {
            try
            {
                _db = new Db();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Yapılandırma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MesajGuncelle("Bağlantı yapılandırması yüklenemedi.");
                return;
            }

            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddDays(35);
            cmbDurumFiltre.SelectedIndex = 0; // "Tümü"

            _yukleniyor = true;
            try
            {
                SecimListeleriniYukle();
            }
            finally
            {
                _yukleniyor = false;
            }

            StajlariListele();
            SeciliOgrenciGecmisiniYukle();
            RaporVeLoglariYukle();
        }

        private void SecimListeleriniYukle()
        {
            if (_db == null) return;

            try
            {
                var dtOgrenci = _db.OgrenciListesiGetir();
                cmbOgrenci.DisplayMember = "GorunenMetin";
                cmbOgrenci.ValueMember = "OgrenciID";
                cmbOgrenci.DataSource = dtOgrenci;

                FirmalariYukle();

                var dtDanisman = _db.DanismanListesiGetir();
                cmbDanisman.DisplayMember = "GorunenMetin";
                cmbDanisman.ValueMember = "DanismanID";
                cmbDanisman.DataSource = dtDanisman;
            }
            catch (SqlException ex)
            {
                VeritabaniHatasiGoster(ex, "Seçim listeleri yüklenirken");
            }
            catch (Exception ex)
            {
                BeklenmeyenHataGoster(ex, "Seçim listeleri yüklenirken");
            }
        }

        private void FirmalariYukle()
        {
            if (_db == null) return;

            int? seciliFirmaId = cmbFirma.SelectedValue is int id ? id : null;
            var dtFirma = _db.AktifFirmaListesiGetir();

            cmbFirma.DataSource = null;
            cmbFirma.DisplayMember = "GorunenMetin";
            cmbFirma.ValueMember = "FirmaID";
            cmbFirma.DataSource = dtFirma;

            if (seciliFirmaId.HasValue)
            {
                cmbFirma.SelectedValue = seciliFirmaId.Value;
            }
        }

        private void StajlariListele()
        {
            if (_db == null) return;

            try
            {
                string? durum = cmbDurumFiltre.SelectedItem?.ToString();
                dgvStajlar.DataSource = _db.StajListele(durum);
                MesajGuncelle($"Staj listesi yüklendi ({dgvStajlar.Rows.Count} kayıt, filtre: {durum ?? "Tümü"}).");
            }
            catch (SqlException ex)
            {
                VeritabaniHatasiGoster(ex, "Stajlar listelenirken");
            }
            catch (Exception ex)
            {
                BeklenmeyenHataGoster(ex, "Stajlar listelenirken");
            }
        }

        private void SeciliOgrenciGecmisiniYukle()
        {
            if (_db == null || cmbOgrenci.SelectedValue is not int ogrenciId)
                return;

            try
            {
                dgvGecmis.DataSource = _db.OgrenciStajGecmisiGetir(ogrenciId);
            }
            catch (SqlException ex)
            {
                VeritabaniHatasiGoster(ex, "Öğrenci staj geçmişi yüklenirken");
            }
            catch (Exception ex)
            {
                BeklenmeyenHataGoster(ex, "Öğrenci staj geçmişi yüklenirken");
            }
        }

        private void RaporVeLoglariYukle()
        {
            if (_db == null) return;

            try
            {
                dgvAktif.DataSource = _db.AktifStajlariGetir();
                dgvBolumRapor.DataSource = _db.BolumRaporuGetir();
                dgvLog.DataSource = _db.SonLoglariGetir();
            }
            catch (SqlException ex)
            {
                VeritabaniHatasiGoster(ex, "Rapor ve log verileri yüklenirken");
            }
            catch (Exception ex)
            {
                BeklenmeyenHataGoster(ex, "Rapor ve log verileri yüklenirken");
            }
        }

        private void btnListele_Click(object? sender, EventArgs e)
        {
            StajlariListele();
        }

        private void btnOnayla_Click(object? sender, EventArgs e)
        {
            SeciliStajDurumDegistir("Onaylandı");
        }

        private void btnReddet_Click(object? sender, EventArgs e)
        {
            SeciliStajDurumDegistir("Reddedildi");
        }

        private void btnTamamla_Click(object? sender, EventArgs e)
        {
            SeciliStajDurumDegistir("Tamamlandı");
        }

        private void SeciliStajDurumDegistir(string yeniDurum)
        {
            if (_db == null) return;

            if (dgvStajlar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir staj kaydı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MesajGuncelle("Durum güncelleme için önce bir staj seçilmelidir.");
                return;
            }

            try
            {
                int stajId = Convert.ToInt32(dgvStajlar.SelectedRows[0].Cells["StajID"].Value);
                _db.StajDurumGuncelle(stajId, yeniDurum);

                FirmalariYukle();
                StajlariListele();
                SeciliOgrenciGecmisiniYukle();
                RaporVeLoglariYukle();

                MesajGuncelle($"Staj #{stajId} durumu '{yeniDurum}' olarak güncellendi.");
            }
            catch (SqlException ex)
            {
                VeritabaniHatasiGoster(ex, "Staj durumu güncellenirken");
            }
            catch (Exception ex)
            {
                BeklenmeyenHataGoster(ex, "Staj durumu güncellenirken");
            }
        }

        private void cmbOgrenci_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_yukleniyor) return;
            SeciliOgrenciGecmisiniYukle();
        }

        private void btnBasvuruYap_Click(object? sender, EventArgs e)
        {
            if (_db == null) return;

            if (cmbOgrenci.SelectedValue is not int ogrenciId ||
                cmbFirma.SelectedValue is not int firmaId ||
                cmbDanisman.SelectedValue is not int danismanId)
            {
                MessageBox.Show("Lütfen öğrenci, firma ve danışman seçimlerini tamamlayınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MesajGuncelle("Başvuru için gerekli seçimler eksik.");
                return;
            }

            try
            {
                int yeniStajId = _db.StajBasvurusuOlustur(
                    ogrenciId,
                    firmaId,
                    danismanId,
                    dtpBaslangic.Value.Date,
                    dtpBitis.Value.Date);

                lblSonuc.ForeColor = Color.DarkGreen;
                lblSonuc.Text = $"Başvuru oluşturuldu. Yeni Staj ID: {yeniStajId}";

                FirmalariYukle();
                StajlariListele();
                SeciliOgrenciGecmisiniYukle();
                RaporVeLoglariYukle();

                MesajGuncelle($"Yeni staj başvurusu kaydedildi (StajID: {yeniStajId}).");
            }
            catch (SqlException ex)
            {
                lblSonuc.ForeColor = Color.Firebrick;
                lblSonuc.Text = ex.Number >= 50000 ? ex.Message : "Başvuru oluşturulamadı.";
                VeritabaniHatasiGoster(ex, "Staj başvurusu oluşturulurken");
            }
            catch (Exception ex)
            {
                lblSonuc.ForeColor = Color.Firebrick;
                lblSonuc.Text = "Başvuru oluşturulamadı.";
                BeklenmeyenHataGoster(ex, "Staj başvurusu oluşturulurken");
            }
        }

        private void VeritabaniHatasiGoster(SqlException ex, string islemAdi)
        {
            if (ex.Number >= 50000)
            {
                // Prosedürlerden THROW ile gelen iş kuralı hataları
                MessageBox.Show(ex.Message, "İş Kuralı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MesajGuncelle($"{islemAdi} hata: {ex.Message}");
            }
            else
            {
                // Beklenmeyen veritabanı / sunucu hataları
                MessageBox.Show(
                    $"Beklenmeyen bir veritabanı hatası oluştu (Hata No: {ex.Number}).\nSunucunun açık olduğundan ve bağlantı ayarlarının doğru olduğundan emin olunuz.\n\nDetay: {ex.Message}",
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                MesajGuncelle($"Veritabanı hatası ({ex.Number}): {islemAdi} başarısız.");
            }
        }

        private void BeklenmeyenHataGoster(Exception ex, string islemAdi)
        {
            MessageBox.Show($"Beklenmeyen bir hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            MesajGuncelle($"Hata: {islemAdi} başarısız.");
        }

        private void MesajGuncelle(string mesaj)
        {
            lblDurum.Text = mesaj;
        }
    }
}