using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace StajTakipUygulama.Data
{
    public class Db
    {
        private readonly string _connectionString;

        public Db()
        {
            var connSetting = ConfigurationManager.ConnectionStrings["StajTakipDB"];
            if (connSetting == null || string.IsNullOrWhiteSpace(connSetting.ConnectionString))
            {
                throw new InvalidOperationException("App.config dosyasında 'StajTakipDB' bağlantı dizesi bulunamadı.");
            }

            _connectionString = connSetting.ConnectionString;
        }

        // sp_StajListele: durum null/boş/"Tümü" ise tüm stajları, değilse filtreli getirir
        public DataTable StajListele(string? durum)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_StajListele", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            var pDurum = cmd.Parameters.Add("@Durum", SqlDbType.NVarChar, 20);
            if (string.IsNullOrWhiteSpace(durum) || durum == "Tümü")
                pDurum.Value = DBNull.Value;
            else
                pDurum.Value = durum;

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        // sp_StajDurumGuncelle: seçili stajın durumunu günceller
        public void StajDurumGuncelle(int stajId, string yeniDurum)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_StajDurumGuncelle", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@StajID", SqlDbType.Int).Value = stajId;
            cmd.Parameters.Add("@YeniDurum", SqlDbType.NVarChar, 20).Value = yeniDurum;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // sp_StajBasvurusuOlustur: yeni başvuru oluşturur ve OUTPUT StajID değerini döndürür
        public int StajBasvurusuOlustur(
            int ogrenciId,
            int firmaId,
            int danismanId,
            DateTime baslangicTarihi,
            DateTime bitisTarihi)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_StajBasvurusuOlustur", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;
            cmd.Parameters.Add("@FirmaID", SqlDbType.Int).Value = firmaId;
            cmd.Parameters.Add("@DanismanID", SqlDbType.Int).Value = danismanId;
            cmd.Parameters.Add("@BaslangicTarihi", SqlDbType.Date).Value = baslangicTarihi.Date;
            cmd.Parameters.Add("@BitisTarihi", SqlDbType.Date).Value = bitisTarihi.Date;

            var pYeniStajId = cmd.Parameters.Add("@YeniStajID", SqlDbType.Int);
            pYeniStajId.Direction = ParameterDirection.Output;

            conn.Open();
            cmd.ExecuteNonQuery();

            return Convert.ToInt32(pYeniStajId.Value);
        }

        // ComboBox: Öğrenciler (ad-soyad + numara)
        public DataTable OgrenciListesiGetir()
        {
            const string sql = @"
                SELECT
                    OgrenciID,
                    Ad + N' ' + Soyad + N' (' + OgrenciNo + N')' AS GorunenMetin
                FROM Ogrenciler
                ORDER BY Ad, Soyad;";

            return TabloGetir(sql);
        }

        // ComboBox: Yalnızca aktif firmalar (ad, şehir ve kalan kontenjan)
        public DataTable AktifFirmaListesiGetir()
        {
            const string sql = @"
                SELECT
                    FirmaID,
                    FirmaAdi + N' - ' + Sehir + N' (Kalan: ' + CAST(Kontenjan AS NVARCHAR(10)) + N')' AS GorunenMetin
                FROM Firmalar
                WHERE AktifMi = 1
                ORDER BY FirmaAdi;";

            return TabloGetir(sql);
        }

        // ComboBox: Danışmanlar (ad-soyad + bölüm)
        public DataTable DanismanListesiGetir()
        {
            const string sql = @"
                SELECT
                    d.DanismanID,
                    d.Ad + N' ' + d.Soyad + N' (' + b.BolumAdi + N')' AS GorunenMetin
                FROM Danismanlar d
                INNER JOIN Bolumler b ON d.BolumID = b.BolumID
                ORDER BY d.Ad, d.Soyad;";

            return TabloGetir(sql);
        }

        // fn_OgrenciStajGecmisi: seçili öğrencinin staj geçmişi
        public DataTable OgrenciStajGecmisiGetir(int ogrenciId)
        {
            const string sql = @"
                SELECT
                    StajID,
                    FirmaAdi,
                    BaslangicTarihi,
                    BitisTarihi,
                    Durum
                FROM dbo.fn_OgrenciStajGecmisi(@OgrenciID);";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@OgrenciID", SqlDbType.Int).Value = ogrenciId;

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        // vw_AktifStajlar görünümü
        public DataTable AktifStajlariGetir()
        {
            const string sql = @"SELECT * FROM vw_AktifStajlar;";
            return TabloGetir(sql);
        }

        // Sorgu 3.2: Bölümlere göre toplam ve onaylı staj sayısı
        public DataTable BolumRaporuGetir()
        {
            const string sql = @"
                SELECT
                    b.BolumAdi,
                    COUNT(s.StajID) AS ToplamStaj,
                    COUNT(CASE WHEN s.Durum = N'Onaylandı' THEN 1 END) AS OnayliStaj
                FROM Bolumler b
                LEFT JOIN Ogrenciler o ON b.BolumID = o.BolumID
                LEFT JOIN Stajlar s ON o.OgrenciID = s.OgrenciID
                GROUP BY b.BolumID, b.BolumAdi
                ORDER BY b.BolumAdi;";

            return TabloGetir(sql);
        }

        // StajLog: son 50 kayıt, en yeni üstte
        public DataTable SonLoglariGetir()
        {
            const string sql = @"
                SELECT TOP 50
                    LogID,
                    StajID,
                    EskiDurum,
                    YeniDurum,
                    DegisimZamani,
                    Kullanici
                FROM StajLog
                ORDER BY LogID DESC;";

            return TabloGetir(sql);
        }

        // Parametresiz sabit SELECT sorguları için yardımcı metot
        private DataTable TabloGetir(string sql)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }
    }
}