-- Veritabanı II - Staj Takip Sistemi
-- StajTakipDB Kurulum Dosyası (Görev 1 - Görev 6)

USE master;
GO

IF DB_ID(N'StajTakipDB') IS NOT NULL
BEGIN
    ALTER DATABASE StajTakipDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE StajTakipDB;
END
GO

-- Görev 1: Veritabanı ve Tablo Tasarımı

CREATE DATABASE StajTakipDB;
GO

USE StajTakipDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE Bolumler (
    BolumID INT IDENTITY(1,1) CONSTRAINT PK_Bolumler PRIMARY KEY,
    BolumAdi NVARCHAR(100) NOT NULL CONSTRAINT UQ_Bolumler_BolumAdi UNIQUE
);
GO

CREATE TABLE Danismanlar (
    DanismanID INT IDENTITY(1,1) CONSTRAINT PK_Danismanlar PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    BolumID INT NOT NULL CONSTRAINT FK_Danismanlar_Bolumler FOREIGN KEY REFERENCES Bolumler(BolumID),
    Eposta NVARCHAR(100) NOT NULL CONSTRAINT UQ_Danismanlar_Eposta UNIQUE
);
GO

CREATE TABLE Ogrenciler (
    OgrenciID INT IDENTITY(1,1) CONSTRAINT PK_Ogrenciler PRIMARY KEY,
    OgrenciNo CHAR(10) NOT NULL CONSTRAINT UQ_Ogrenciler_OgrenciNo UNIQUE,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    BolumID INT NOT NULL CONSTRAINT FK_Ogrenciler_Bolumler FOREIGN KEY REFERENCES Bolumler(BolumID),
    KayitTarihi DATE NOT NULL CONSTRAINT DF_Ogrenciler_KayitTarihi DEFAULT GETDATE()
);
GO

CREATE TABLE Firmalar (
    FirmaID INT IDENTITY(1,1) CONSTRAINT PK_Firmalar PRIMARY KEY,
    FirmaAdi NVARCHAR(100) NOT NULL,
    Sehir NVARCHAR(50) NOT NULL,
    Kontenjan INT NOT NULL CONSTRAINT DF_Firmalar_Kontenjan DEFAULT 0
                           CONSTRAINT CK_Firmalar_Kontenjan CHECK (Kontenjan >= 0),
    AktifMi BIT NOT NULL CONSTRAINT DF_Firmalar_AktifMi DEFAULT 1
);
GO

CREATE TABLE Stajlar (
    StajID INT IDENTITY(1,1) CONSTRAINT PK_Stajlar PRIMARY KEY,
    OgrenciID INT NOT NULL CONSTRAINT FK_Stajlar_Ogrenciler FOREIGN KEY REFERENCES Ogrenciler(OgrenciID),
    FirmaID INT NOT NULL CONSTRAINT FK_Stajlar_Firmalar FOREIGN KEY REFERENCES Firmalar(FirmaID),
    DanismanID INT NOT NULL CONSTRAINT FK_Stajlar_Danismanlar FOREIGN KEY REFERENCES Danismanlar(DanismanID),
    BaslangicTarihi DATE NOT NULL,
    BitisTarihi DATE NOT NULL,
    Durum NVARCHAR(20) NOT NULL CONSTRAINT DF_Stajlar_Durum DEFAULT N'Başvuruldu',
    BasvuruTarihi DATETIME NOT NULL CONSTRAINT DF_Stajlar_BasvuruTarihi DEFAULT GETDATE(),

    CONSTRAINT CK_Stajlar_Sure CHECK (DATEDIFF(DAY, BaslangicTarihi, BitisTarihi) >= 28),
    CONSTRAINT CK_Stajlar_Durum CHECK (Durum IN (N'Başvuruldu', N'Onaylandı', N'Reddedildi', N'Tamamlandı'))
);
GO

-- Aynı öğrencinin birden fazla aktif stajı olmasını engelleyen indeks
CREATE UNIQUE NONCLUSTERED INDEX UX_Stajlar_TekAktifStaj
ON Stajlar (OgrenciID)
WHERE Durum IN (N'Başvuruldu', N'Onaylandı');
GO

CREATE TABLE StajGunlukleri (
    GunlukID INT IDENTITY(1,1) CONSTRAINT PK_StajGunlukleri PRIMARY KEY,
    StajID INT NOT NULL CONSTRAINT FK_StajGunlukleri_Stajlar FOREIGN KEY REFERENCES Stajlar(StajID),
    Tarih DATE NOT NULL,
    Aciklama NVARCHAR(500) NOT NULL,
    DanismanOnayi BIT NOT NULL CONSTRAINT DF_StajGunlukleri_DanismanOnayi DEFAULT 0,

    CONSTRAINT UQ_StajGunlukleri_StajTarih UNIQUE (StajID, Tarih)
);
GO

-- Görev 2: Örnek Veri Girişi

INSERT INTO Bolumler (BolumAdi) VALUES
(N'Bilgisayar Programcılığı'),
(N'Elektrik'),
(N'Makine'),
(N'Grafik Tasarım');
GO

INSERT INTO Danismanlar (Ad, Soyad, BolumID, Eposta) VALUES
(N'Ahmet', N'Kaya', 1, N'ahmet.kaya@okul.edu.tr'),
(N'Selin', N'Demir', 1, N'selin.demir@okul.edu.tr'),
(N'Murat', N'Yıldız', 2, N'murat.yildiz@okul.edu.tr'),
(N'Fatma', N'Şahin', 3, N'fatma.sahin@okul.edu.tr');
GO

INSERT INTO Ogrenciler (OgrenciNo, Ad, Soyad, BolumID) VALUES
('2025101001', N'Emre', N'Aydın', 1),
('2025101002', N'Zeynep', N'Çelik', 1),
('2025101003', N'Kerem', N'Arslan', 1),
('2025102001', N'Elif', N'Koç', 2),
('2025103001', N'Burak', N'Öztürk', 3),
('2025101004', N'Deniz', N'Yılmaz', 1),
('2025104001', N'Can', N'Aksoy', 4);
GO

INSERT INTO Firmalar (FirmaAdi, Sehir, Kontenjan, AktifMi) VALUES
(N'TeknoSoft Yazılım', N'Mersin', 4, 1),
(N'Çukurova Enerji A.Ş.', N'Adana', 1, 1),
(N'Akdeniz Makine Sanayi', N'Mersin', 3, 1),
(N'Anadolu Bilişim Ltd.', N'Ankara', 2, 1),
(N'Toros Otomasyon', N'Gaziantep', 2, 0);
GO

INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum) VALUES
(1, 1, 1, '2026-12-01', '2027-01-15', N'Onaylandı'),
(2, 1, 2, '2026-12-15', '2027-01-30', N'Başvuruldu'),
(4, 2, 3, '2026-12-05', '2027-01-20', N'Onaylandı'),
(3, 4, 1, '2026-10-01', '2026-11-05', N'Reddedildi'),
(5, 3, 4, '2026-07-01', '2026-08-15', N'Tamamlandı'),
(1, 4, 1, '2026-07-01', '2026-08-10', N'Tamamlandı');
GO

-- Aktif staj kayıtları için firma kontenjan güncellemesi
UPDATE Firmalar SET Kontenjan = Kontenjan - 2 WHERE FirmaID = 1;
UPDATE Firmalar SET Kontenjan = Kontenjan - 1 WHERE FirmaID = 2;
GO

INSERT INTO StajGunlukleri (StajID, Tarih, Aciklama, DanismanOnayi) VALUES
(1, '2026-12-02', N'Veritabanı tabloları incelendi ve geliştirme ortamı kuruldu.', 1),
(1, '2026-12-03', N'Müşteri takip ekranı için SQL sorguları yazıldı.', 0),
(5, '2026-07-02', N'CNC tezgahı güvenlik eğitimi tamamlandı.', 1),
(5, '2026-07-03', N'Teknik çizim ölçümleri kontrol edildi.', 0);
GO

/*
-- Görev 2 kısıtlama testleri
INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
VALUES (6, 1, 1, '2026-12-20', '2026-12-30', N'Başvuruldu');

INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
VALUES (6, 1, 1, '2026-12-20', '2027-01-25', N'Beklemede');

INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
VALUES (1, 3, 1, '2026-12-20', '2027-01-25', N'Başvuruldu');
*/

-- Görev 3: T-SQL Sorgulama İşlemleri

-- 3.1 Tüm stajların ayrıntısı (başlangıç tarihine göre sıralı)
SELECT
    o.OgrenciNo,
    o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
    f.FirmaAdi,
    d.Ad + N' ' + d.Soyad AS DanismanAdSoyad,
    s.BaslangicTarihi,
    s.BitisTarihi,
    DATEDIFF(DAY, s.BaslangicTarihi, s.BitisTarihi) AS SureGun,
    s.Durum
FROM Stajlar s
INNER JOIN Ogrenciler o ON s.OgrenciID = o.OgrenciID
INNER JOIN Firmalar f ON s.FirmaID = f.FirmaID
INNER JOIN Danismanlar d ON s.DanismanID = d.DanismanID
ORDER BY s.BaslangicTarihi ASC;
GO

-- 3.2 Bölümlere göre toplam staj sayısı ve onaylı staj sayısı
SELECT
    b.BolumAdi,
    COUNT(s.StajID) AS ToplamStaj,
    COUNT(CASE WHEN s.Durum = N'Onaylandı' THEN 1 END) AS OnayliStaj
FROM Bolumler b
LEFT JOIN Ogrenciler o ON b.BolumID = o.BolumID
LEFT JOIN Stajlar s ON o.OgrenciID = s.OgrenciID
GROUP BY b.BolumID, b.BolumAdi
ORDER BY b.BolumAdi;
GO

-- 3.3 En az 2 aktif stajyeri olan firmalar
SELECT
    f.FirmaAdi,
    f.Sehir,
    f.Kontenjan AS KalanKontenjan,
    COUNT(s.StajID) AS AktifStajyer
FROM Firmalar f
INNER JOIN Stajlar s ON f.FirmaID = s.FirmaID
WHERE s.Durum IN (N'Başvuruldu', N'Onaylandı')
GROUP BY f.FirmaID, f.FirmaAdi, f.Sehir, f.Kontenjan
HAVING COUNT(s.StajID) >= 2;
GO

-- 3.4 Hiç staj kaydı olmayan öğrenciler
SELECT
    o.OgrenciNo,
    o.Ad,
    o.Soyad
FROM Ogrenciler o
WHERE NOT EXISTS (
    SELECT 1
    FROM Stajlar s
    WHERE s.OgrenciID = o.OgrenciID
);
GO

-- 3.5 Durumu Onaylandı olan stajlar için bitişine kalan gün sayısı
SELECT
    o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
    s.BitisTarihi,
    DATEDIFF(DAY, CAST(GETDATE() AS DATE), s.BitisTarihi) AS KalanGun
FROM Stajlar s
INNER JOIN Ogrenciler o ON s.OgrenciID = o.OgrenciID
WHERE s.Durum = N'Onaylandı';
GO

-- Görev 4: View ve Fonksiyon

-- 4.1 Aktif stajlar görünümü
CREATE VIEW vw_AktifStajlar
AS
SELECT
    s.StajID,
    o.OgrenciNo,
    o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
    b.BolumAdi,
    f.FirmaAdi,
    f.Sehir,
    d.Ad + N' ' + d.Soyad AS DanismanAdSoyad,
    s.BaslangicTarihi,
    s.BitisTarihi,
    s.Durum
FROM Stajlar s
INNER JOIN Ogrenciler o ON s.OgrenciID = o.OgrenciID
INNER JOIN Bolumler b ON o.BolumID = b.BolumID
INNER JOIN Firmalar f ON s.FirmaID = f.FirmaID
INNER JOIN Danismanlar d ON s.DanismanID = d.DanismanID
WHERE s.Durum IN (N'Başvuruldu', N'Onaylandı');
GO

-- 4.2 Öğrenci staj geçmişi fonksiyonu
CREATE FUNCTION fn_OgrenciStajGecmisi (@OgrenciID INT)
RETURNS TABLE
AS
RETURN
(
    SELECT
        s.StajID,
        f.FirmaAdi,
        s.BaslangicTarihi,
        s.BitisTarihi,
        s.Durum
    FROM Stajlar s
    INNER JOIN Firmalar f ON s.FirmaID = f.FirmaID
    WHERE s.OgrenciID = @OgrenciID
);
GO

-- Görev 5: Saklı Yordamlar

-- 5.1 Yeni staj başvurusu oluşturma
CREATE PROCEDURE sp_StajBasvurusuOlustur
    @OgrenciID INT,
    @FirmaID INT,
    @DanismanID INT,
    @BaslangicTarihi DATE,
    @BitisTarihi DATE,
    @YeniStajID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @OgrenciBolumID INT;
    DECLARE @DanismanBolumID INT;
    DECLARE @FirmaAktifMi BIT;
    DECLARE @FirmaKontenjan INT;

    -- Süre kontrolü
    IF @BaslangicTarihi IS NULL OR @BitisTarihi IS NULL OR DATEDIFF(DAY, @BaslangicTarihi, @BitisTarihi) < 28
    BEGIN
        THROW 50015, N'Hata: Staj süresi en az 28 gün olmalıdır!', 1;
    END;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Öğrenci ve danışman bölüm kontrolü
        SELECT @OgrenciBolumID = BolumID FROM Ogrenciler WHERE OgrenciID = @OgrenciID;
        SELECT @DanismanBolumID = BolumID FROM Danismanlar WHERE DanismanID = @DanismanID;

        IF @OgrenciBolumID IS NULL OR @DanismanBolumID IS NULL OR @OgrenciBolumID <> @DanismanBolumID
        BEGIN
            THROW 50010, N'Hata: Öğrenci veya danışman geçersiz ya da bölümleri uyuşmuyor!', 1;
        END;

        -- Firma bilgilerini kilitleyerek alma
        SELECT
            @FirmaAktifMi = AktifMi,
            @FirmaKontenjan = Kontenjan
        FROM Firmalar WITH (UPDLOCK, HOLDLOCK)
        WHERE FirmaID = @FirmaID;

        IF @FirmaAktifMi IS NULL
        BEGIN
            THROW 50011, N'Hata: Firma bulunamadı!', 1;
        END;

        IF @FirmaAktifMi = 0
        BEGIN
            THROW 50012, N'Hata: Firma yeni başvuru kabul etmiyor!', 1;
        END;

        IF @FirmaKontenjan <= 0
        BEGIN
            THROW 50013, N'Hata: Firmanın kontenjanı dolmuştur!', 1;
        END;

        -- Aktif staj kontrolü
        IF EXISTS (
            SELECT 1
            FROM Stajlar WITH (UPDLOCK, HOLDLOCK)
            WHERE OgrenciID = @OgrenciID
              AND Durum IN (N'Başvuruldu', N'Onaylandı')
        )
        BEGIN
            THROW 50014, N'Hata: Öğrencinin zaten aktif bir stajı var!', 1;
        END;

        INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
        VALUES (@OgrenciID, @FirmaID, @DanismanID, @BaslangicTarihi, @BitisTarihi, N'Başvuruldu');

        SET @YeniStajID = CAST(SCOPE_IDENTITY() AS INT);

        UPDATE Firmalar
        SET Kontenjan = Kontenjan - 1
        WHERE FirmaID = @FirmaID;

        COMMIT TRANSACTION;

        PRINT N'Staj başvurusu başarıyla oluşturuldu.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 5.2 Staj durumu güncelleme
CREATE PROCEDURE sp_StajDurumGuncelle
    @StajID INT,
    @YeniDurum NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @MevcutDurum NVARCHAR(20);
    DECLARE @FirmaID INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        SELECT
            @MevcutDurum = Durum,
            @FirmaID = FirmaID
        FROM Stajlar WITH (UPDLOCK, HOLDLOCK)
        WHERE StajID = @StajID;

        IF @MevcutDurum IS NULL
        BEGIN
            THROW 50020, N'Hata: Staj kaydı bulunamadı!', 1;
        END;

        IF @YeniDurum IS NULL OR NOT (
            (@MevcutDurum = N'Başvuruldu' AND @YeniDurum IN (N'Onaylandı', N'Reddedildi'))
            OR (@MevcutDurum = N'Onaylandı' AND @YeniDurum = N'Tamamlandı')
        )
        BEGIN
            THROW 50021, N'Hata: Bu durum geçişine izin verilmiyor!', 1;
        END;

        UPDATE Stajlar
        SET Durum = @YeniDurum
        WHERE StajID = @StajID;

        -- Reddedildi veya Tamamlandı durumunda kontenjan iadesi
        IF @YeniDurum IN (N'Reddedildi', N'Tamamlandı')
        BEGIN
            UPDATE Firmalar
            SET Kontenjan = Kontenjan + 1
            WHERE FirmaID = @FirmaID;
        END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- 5.3 Stajları listeleme
CREATE PROCEDURE sp_StajListele
    @Durum NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.StajID,
        o.OgrenciNo,
        o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
        f.FirmaAdi,
        d.Ad + N' ' + d.Soyad AS DanismanAdSoyad,
        s.BaslangicTarihi,
        s.BitisTarihi,
        s.Durum
    FROM Stajlar s
    INNER JOIN Ogrenciler o ON s.OgrenciID = o.OgrenciID
    INNER JOIN Firmalar f ON s.FirmaID = f.FirmaID
    INNER JOIN Danismanlar d ON s.DanismanID = d.DanismanID
    WHERE @Durum IS NULL OR @Durum = N'' OR s.Durum = @Durum
    ORDER BY s.BaslangicTarihi ASC;
END;
GO

-- Görev 6: Trigger ve Log Tablosu

CREATE TABLE StajLog (
    LogID INT IDENTITY(1,1) CONSTRAINT PK_StajLog PRIMARY KEY,
    StajID INT NOT NULL CONSTRAINT FK_StajLog_Stajlar FOREIGN KEY REFERENCES Stajlar(StajID),
    EskiDurum NVARCHAR(20) NOT NULL,
    YeniDurum NVARCHAR(20) NOT NULL,
    DegisimZamani DATETIME NOT NULL CONSTRAINT DF_StajLog_DegisimZamani DEFAULT GETDATE(),
    Kullanici NVARCHAR(100) NOT NULL CONSTRAINT DF_StajLog_Kullanici DEFAULT SUSER_SNAME()
);
GO

-- Durum değişikliği log tetikleyicisi
CREATE TRIGGER trg_Stajlar_DurumLog
ON Stajlar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO StajLog (StajID, EskiDurum, YeniDurum)
    SELECT
        i.StajID,
        d.Durum,
        i.Durum
    FROM inserted i
    INNER JOIN deleted d ON i.StajID = d.StajID
    WHERE i.Durum <> d.Durum;
END;
GO