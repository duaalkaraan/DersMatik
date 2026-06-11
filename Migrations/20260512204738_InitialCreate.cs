using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DersMatik.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Derslikler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false),
                    Bina = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Derslikler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Donemler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AkademikYil = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donemler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Duyurular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Icerik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HedefKitle = table.Column<int>(type: "int", nullable: false),
                    Oncelik = table.Column<int>(type: "int", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duyurular", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fakulteler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fakulteler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LogKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    DersKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogKayitlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SistemAyarlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KurumAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EpostaUzantisi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TalepYanitSuresi = table.Column<int>(type: "int", nullable: false),
                    GunlukMaxDersSaati = table.Column<int>(type: "int", nullable: false),
                    OtomatikCakismaKontrol = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SistemAyarlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bolumler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FakulteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bolumler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bolumler_Fakulteler_FakulteId",
                        column: x => x.FakulteId,
                        principalTable: "Fakulteler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Rol = table.Column<int>(type: "int", nullable: false),
                    OgrenciNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    BolumId = table.Column<int>(type: "int", nullable: true),
                    SifreHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Bolumler_BolumId",
                        column: x => x.BolumId,
                        principalTable: "Bolumler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Subeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BolumId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subeler_Bolumler_BolumId",
                        column: x => x.BolumId,
                        principalTable: "Bolumler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Dersler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Kredi = table.Column<int>(type: "int", nullable: false),
                    HaftalikSaat = table.Column<int>(type: "int", nullable: false),
                    BolumId = table.Column<int>(type: "int", nullable: true),
                    OgretimElemaniId = table.Column<int>(type: "int", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dersler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dersler_Bolumler_BolumId",
                        column: x => x.BolumId,
                        principalTable: "Bolumler",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Dersler_Kullanicilar_OgretimElemaniId",
                        column: x => x.OgretimElemaniId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "DersSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    DerslikId = table.Column<int>(type: "int", nullable: false),
                    OgretimElemaniId = table.Column<int>(type: "int", nullable: false),
                    DonemId = table.Column<int>(type: "int", nullable: false),
                    SubeId = table.Column<int>(type: "int", nullable: true),
                    Gun = table.Column<int>(type: "int", nullable: false),
                    BaslangicSaati = table.Column<TimeSpan>(type: "time", nullable: false),
                    SureSaat = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DersSaatleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DersSaatleri_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DersSaatleri_Derslikler_DerslikId",
                        column: x => x.DerslikId,
                        principalTable: "Derslikler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DersSaatleri_Donemler_DonemId",
                        column: x => x.DonemId,
                        principalTable: "Donemler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DersSaatleri_Kullanicilar_OgretimElemaniId",
                        column: x => x.OgretimElemaniId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DersSaatleri_Subeler_SubeId",
                        column: x => x.SubeId,
                        principalTable: "Subeler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Talepler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    RedNedeni = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IslemTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IslemYapan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Talepler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Talepler_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Talepler_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Dersler",
                columns: new[] { "Id", "Ad", "BolumId", "Durum", "HaftalikSaat", "Kod", "Kredi", "OgretimElemaniId" },
                values: new object[] { 5, "Teknik İngilizce", null, 2, 2, "ENG201", 2, null });

            migrationBuilder.InsertData(
                table: "Derslikler",
                columns: new[] { "Id", "Bina", "Durum", "Kapasite", "Kod", "Tur" },
                values: new object[,]
                {
                    { 1, "A Blok", 0, 60, "D-101", 0 },
                    { 2, "A Blok", 2, 80, "D-201", 0 },
                    { 3, "B Blok", 1, 45, "D-104", 0 },
                    { 4, "C Blok", 1, 30, "Lab-A", 1 },
                    { 5, "C Blok", 0, 30, "Lab-B", 1 },
                    { 6, "Ana Bina", 0, 200, "Amfi-1", 2 }
                });

            migrationBuilder.InsertData(
                table: "Donemler",
                columns: new[] { "Id", "Ad", "AkademikYil", "BaslangicTarihi", "BitisTarihi", "Durum" },
                values: new object[,]
                {
                    { 1, "2024–2025 Güz", "2024–2025", new DateTime(2024, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 2, "2024–2025 Bahar", "2024–2025", new DateTime(2025, 2, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, "2023–2024 Güz", "2023–2024", new DateTime(2023, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.InsertData(
                table: "Duyurular",
                columns: new[] { "Id", "Aktif", "Baslik", "HedefKitle", "Icerik", "OlusturmaTarihi", "Oncelik" },
                values: new object[,]
                {
                    { 1, true, "Final sınav programı güncellendi", 0, "2024-2025 Güz dönemi final sınav tarihleri ve salon atamaları güncellenmiştir.", new DateTime(2025, 4, 22, 9, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 2, true, "D-201 dersliği tadilata alındı", 1, "D-201 numaralı derslik 25.04.2025 tarihine kadar kullanılamayacaktır. Alternatif: D-101.", new DateTime(2025, 4, 21, 14, 30, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 3, true, "2024–2025 Bahar kayıtları açıldı", 2, "Bahar dönemi ders kayıtları 25.04.2025 tarihinde başlayacaktır.", new DateTime(2025, 4, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), 0 }
                });

            migrationBuilder.InsertData(
                table: "Fakulteler",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Mühendislik Fakültesi" },
                    { 2, "Fen-Edebiyat Fakültesi" },
                    { 3, "İktisadi ve İdari Bilimler" }
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "AdSoyad", "Aktif", "BolumId", "Eposta", "OgrenciNo", "OlusturmaTarihi", "Rol", "SifreHash" },
                values: new object[] { 1, "Admin", true, null, "admin@uni.edu.tr", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "$2a$11$o9KybF7cuW8GJB5wYIukneC4f.gnoqW8/cG1WYXqmqjITV4imkQTm" });

            migrationBuilder.InsertData(
                table: "LogKayitlari",
                columns: new[] { "Id", "Aciklama", "Baslik", "DersKodu", "Durum", "KullaniciAdi", "Tarih" },
                values: new object[,]
                {
                    { 1, "SİSTEM tarafından otomatik reddedildi — D-104, Salı 10:00–11:00 saatinde MAT101 için rezerve. Çakışma tespit edildi.", "BLM301 · D-104 Salı 10:00 talebi", "BLM301", 2, "Dr. Ayşe Kaya", new DateTime(2025, 4, 21, 14, 22, 8, 0, DateTimeKind.Unspecified) },
                    { 2, "Admin tarafından onaylandı. Ders saati Salı 11:00 → Çarşamba 09:00 olarak güncellendi.", "FZK102 · Çarşamba 09:00 saat değişikliği", "FZK102", 0, "Arş. Gör. Zeynep D.", new DateTime(2025, 4, 20, 11, 15, 33, 0, DateTimeKind.Unspecified) },
                    { 3, "SİSTEM tarafından otomatik reddedildi — Doç. Mehmet Öz Cuma 09:00 saatinde MAT101'de kayıtlı. Öğretmen çakışması.", "MAT201 · Cuma 09:00 ekleme talebi", "MAT201", 2, "Doç. Mehmet Öz", new DateTime(2025, 4, 20, 10, 5, 17, 0, DateTimeKind.Unspecified) },
                    { 4, "Admin tarafından onaylandı. Ders saati Pazartesi 09:00 D-104 olarak eklendi.", "BLM201 · Pazartesi 09:00 onaylandı", "BLM201", 0, "Dr. Ayşe Kaya", new DateTime(2025, 4, 19, 16, 30, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "SistemAyarlari",
                columns: new[] { "Id", "EpostaUzantisi", "GunlukMaxDersSaati", "KurumAdi", "OtomatikCakismaKontrol", "TalepYanitSuresi" },
                values: new object[] { 1, "@uni.edu.tr", 8, "Örnek Üniversitesi", true, 48 });

            migrationBuilder.InsertData(
                table: "Bolumler",
                columns: new[] { "Id", "Ad", "FakulteId" },
                values: new object[,]
                {
                    { 1, "Bilgisayar Mühendisliği", 1 },
                    { 2, "Makine Mühendisliği", 1 },
                    { 3, "Elektrik-Elektronik Mühendisliği", 1 },
                    { 4, "İnşaat Mühendisliği", 1 },
                    { 5, "Matematik", 2 },
                    { 6, "Fizik", 2 },
                    { 7, "İşletme", 3 },
                    { 8, "İktisat", 3 }
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "AdSoyad", "Aktif", "BolumId", "Eposta", "OgrenciNo", "OlusturmaTarihi", "Rol", "SifreHash" },
                values: new object[,]
                {
                    { 2, "Dr. Ayşe Kaya", true, 1, "a.kaya@uni.edu.tr", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "$2a$11$3PfJmpfBDwYEtiNW7EftI.mHSR6gpxrh0Reu.scbEN6VJLFHTCXD6" },
                    { 3, "Doç. Mehmet Öz", true, 5, "m.oz@uni.edu.tr", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "$2a$11$5lpJ5.Znx6LmLzmCg9KE8.8sQLIKOd.XL4iZGXBiaqiE7t1ZX7hxi" },
                    { 4, "Arş. Gör. Zeynep D.", true, 2, "z.d@uni.edu.tr", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "$2a$11$h01S05VVl/xr3KFVdn1.9uGXWwMLeT9R1gIpIowBtbBsP1GXcz6IK" },
                    { 5, "Ali Veli", true, 1, "ali.veli@std.uni.edu.tr", "2021100123", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "$2a$11$MazOHTnOc11c35Zk/NDBtO9x9M9VGHNENODlqEgZpQYphsldzUTPS" },
                    { 6, "Elif Çelik", true, 2, "elif.celik@std.uni.edu.tr", "2022200456", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "$2a$11$3wmMZvxE.naqzKfcyMGYouxhphme0Oi96IMEa8ssT6..PCLKTDI1u" }
                });

            migrationBuilder.InsertData(
                table: "Subeler",
                columns: new[] { "Id", "Ad", "BolumId" },
                values: new object[,]
                {
                    { 1, "A Şubesi", 1 },
                    { 2, "B Şubesi", 1 },
                    { 3, "A Şubesi", 2 }
                });

            migrationBuilder.InsertData(
                table: "DersSaatleri",
                columns: new[] { "Id", "BaslangicSaati", "DersId", "DerslikId", "DonemId", "Durum", "Gun", "OgretimElemaniId", "SubeId", "SureSaat" },
                values: new object[] { 5, new TimeSpan(0, 11, 0, 0, 0), 5, 2, 1, 0, 2, 3, null, 1 });

            migrationBuilder.InsertData(
                table: "Dersler",
                columns: new[] { "Id", "Ad", "BolumId", "Durum", "HaftalikSaat", "Kod", "Kredi", "OgretimElemaniId" },
                values: new object[,]
                {
                    { 1, "Veri Yapıları", 1, 0, 3, "BLM201", 3, 2 },
                    { 2, "Matematik I", null, 0, 4, "MAT101", 4, 3 },
                    { 3, "Fizik II", 2, 0, 3, "FZK102", 3, 4 },
                    { 4, "Algoritma Analizi", 1, 1, 3, "BLM301", 3, 2 },
                    { 6, "Matematik II", null, 0, 4, "MAT201", 4, 3 },
                    { 7, "Fizik I", 2, 0, 3, "FZK101", 3, 4 },
                    { 8, "Kimya I", null, 0, 3, "KIM101", 3, 3 },
                    { 9, "Veri Tabanı", 1, 0, 3, "BLM203", 3, 2 },
                    { 10, "İngilizce I", null, 0, 2, "ENG101", 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "DersSaatleri",
                columns: new[] { "Id", "BaslangicSaati", "DersId", "DerslikId", "DonemId", "Durum", "Gun", "OgretimElemaniId", "SubeId", "SureSaat" },
                values: new object[,]
                {
                    { 1, new TimeSpan(0, 8, 0, 0, 0), 2, 1, 1, 0, 2, 3, null, 2 },
                    { 2, new TimeSpan(0, 9, 0, 0, 0), 1, 3, 1, 0, 1, 2, null, 2 },
                    { 3, new TimeSpan(0, 9, 0, 0, 0), 3, 4, 1, 0, 3, 4, null, 2 },
                    { 4, new TimeSpan(0, 10, 0, 0, 0), 4, 3, 1, 1, 4, 2, null, 2 },
                    { 6, new TimeSpan(0, 13, 0, 0, 0), 6, 1, 1, 0, 1, 3, null, 2 },
                    { 7, new TimeSpan(0, 14, 0, 0, 0), 7, 5, 1, 0, 2, 4, null, 2 },
                    { 8, new TimeSpan(0, 13, 0, 0, 0), 9, 3, 1, 0, 3, 2, null, 2 },
                    { 9, new TimeSpan(0, 9, 0, 0, 0), 8, 6, 1, 0, 5, 3, null, 2 },
                    { 10, new TimeSpan(0, 14, 0, 0, 0), 10, 2, 1, 0, 4, 3, null, 2 }
                });

            migrationBuilder.InsertData(
                table: "Talepler",
                columns: new[] { "Id", "Aciklama", "DersId", "Durum", "IslemTarihi", "IslemYapan", "KullaniciId", "OlusturmaTarihi", "RedNedeni", "Tur" },
                values: new object[,]
                {
                    { 1, "MAT101 · Salı 09:00 → Çarşamba 11:00", 2, 0, null, null, 2, new DateTime(2025, 4, 22, 9, 12, 0, 0, DateTimeKind.Unspecified), null, 0 },
                    { 2, "BLM203 · D-201 dersliği talebi", 9, 0, null, null, 3, new DateTime(2025, 4, 22, 8, 30, 0, 0, DateTimeKind.Unspecified), null, 1 },
                    { 3, "FZK102 · Perşembe 14:00 ekleme", 3, 0, null, null, 4, new DateTime(2025, 4, 22, 6, 45, 0, 0, DateTimeKind.Unspecified), null, 2 },
                    { 4, "D-104 Salı 10:00", 4, 3, new DateTime(2025, 4, 21, 14, 22, 8, 0, DateTimeKind.Unspecified), "SİSTEM", 2, new DateTime(2025, 4, 21, 14, 22, 0, 0, DateTimeKind.Unspecified), "Derslik dolu — çakışma", 0 },
                    { 5, "Cuma 09:00 ekleme", 6, 3, new DateTime(2025, 4, 20, 10, 5, 17, 0, DateTimeKind.Unspecified), "SİSTEM", 3, new DateTime(2025, 4, 20, 10, 5, 0, 0, DateTimeKind.Unspecified), "Öğretmen başka derste", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bolumler_FakulteId",
                table: "Bolumler",
                column: "FakulteId");

            migrationBuilder.CreateIndex(
                name: "IX_Dersler_BolumId",
                table: "Dersler",
                column: "BolumId");

            migrationBuilder.CreateIndex(
                name: "IX_Dersler_Kod",
                table: "Dersler",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dersler_OgretimElemaniId",
                table: "Dersler",
                column: "OgretimElemaniId");

            migrationBuilder.CreateIndex(
                name: "IX_DersSaatleri_DersId",
                table: "DersSaatleri",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_DersSaatleri_DerslikId",
                table: "DersSaatleri",
                column: "DerslikId");

            migrationBuilder.CreateIndex(
                name: "IX_DersSaatleri_DonemId",
                table: "DersSaatleri",
                column: "DonemId");

            migrationBuilder.CreateIndex(
                name: "IX_DersSaatleri_OgretimElemaniId",
                table: "DersSaatleri",
                column: "OgretimElemaniId");

            migrationBuilder.CreateIndex(
                name: "IX_DersSaatleri_SubeId",
                table: "DersSaatleri",
                column: "SubeId");

            migrationBuilder.CreateIndex(
                name: "IX_Donemler_Ad",
                table: "Donemler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_BolumId",
                table: "Kullanicilar",
                column: "BolumId");

            migrationBuilder.CreateIndex(
                name: "IX_Subeler_BolumId",
                table: "Subeler",
                column: "BolumId");

            migrationBuilder.CreateIndex(
                name: "IX_Talepler_DersId",
                table: "Talepler",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_Talepler_KullaniciId",
                table: "Talepler",
                column: "KullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DersSaatleri");

            migrationBuilder.DropTable(
                name: "Duyurular");

            migrationBuilder.DropTable(
                name: "LogKayitlari");

            migrationBuilder.DropTable(
                name: "SistemAyarlari");

            migrationBuilder.DropTable(
                name: "Talepler");

            migrationBuilder.DropTable(
                name: "Derslikler");

            migrationBuilder.DropTable(
                name: "Donemler");

            migrationBuilder.DropTable(
                name: "Subeler");

            migrationBuilder.DropTable(
                name: "Dersler");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Bolumler");

            migrationBuilder.DropTable(
                name: "Fakulteler");
        }
    }
}
