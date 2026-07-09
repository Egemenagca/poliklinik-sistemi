using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PoliklinikSistemi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Ad = table.Column<string>(type: "text", nullable: false),
                    Soyad = table.Column<string>(type: "text", nullable: false),
                    Rol = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hastalar",
                columns: table => new
                {
                    Id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Soyad = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Telefon = table.Column<string>(type: "text", nullable: true),
                    DogumTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Cinsiyet = table.Column<string>(type: "text", nullable: true),
                    KanGrubu = table.Column<string>(type: "text", nullable: true),
                    Adres = table.Column<string>(type: "text", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hastalar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Uzmanliklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Ikon = table.Column<string>(type: "text", nullable: false),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uzmanliklar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChatbotKonusmalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HastaId = table.Column<string>(type: "character varying(450)", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SonMesajTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatbotKonusmalari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatbotKonusmalari_Hastalar_HastaId",
                        column: x => x.HastaId,
                        principalTable: "Hastalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Doktorlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Soyad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Unvan = table.Column<string>(type: "text", nullable: true),
                    UzmanlikId = table.Column<int>(type: "integer", nullable: false),
                    Fotograf = table.Column<string>(type: "text", nullable: true),
                    Biyografi = table.Column<string>(type: "text", nullable: true),
                    Telefon = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doktorlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Doktorlar_Uzmanliklar_UzmanlikId",
                        column: x => x.UzmanlikId,
                        principalTable: "Uzmanliklar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChatbotMesajlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KonusmaId = table.Column<int>(type: "integer", nullable: false),
                    HastaMesajiMi = table.Column<bool>(type: "boolean", nullable: false),
                    Icerik = table.Column<string>(type: "text", nullable: false),
                    TahminEdilenUzmanlik = table.Column<string>(type: "text", nullable: true),
                    GuvenSkoru = table.Column<float>(type: "real", nullable: true),
                    Tarih = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatbotMesajlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatbotMesajlari_ChatbotKonusmalari_KonusmaId",
                        column: x => x.KonusmaId,
                        principalTable: "ChatbotKonusmalari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DoktorIzinleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DoktorId = table.Column<int>(type: "integer", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Aciklama = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoktorIzinleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoktorIzinleri_Doktorlar_DoktorId",
                        column: x => x.DoktorId,
                        principalTable: "Doktorlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MüsaitlikSlotlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DoktorId = table.Column<int>(type: "integer", nullable: false),
                    HaftaGunu = table.Column<int>(type: "integer", nullable: false),
                    BaslangicSaati = table.Column<TimeSpan>(type: "interval", nullable: false),
                    BitisSaati = table.Column<TimeSpan>(type: "interval", nullable: false),
                    SlotSuresiDakika = table.Column<int>(type: "integer", nullable: false),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MüsaitlikSlotlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MüsaitlikSlotlari_Doktorlar_DoktorId",
                        column: x => x.DoktorId,
                        principalTable: "Doktorlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HastaId = table.Column<string>(type: "character varying(450)", nullable: false),
                    DoktorId = table.Column<int>(type: "integer", nullable: false),
                    UzmanlikId = table.Column<int>(type: "integer", nullable: false),
                    RandevuTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RandevuSaati = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Durum = table.Column<int>(type: "integer", nullable: false),
                    HastaNotlari = table.Column<string>(type: "text", nullable: true),
                    DoktorNotlari = table.Column<string>(type: "text", nullable: true),
                    HatirlaticiGonderildi = table.Column<bool>(type: "boolean", nullable: false),
                    DegerlendirmeGonderildi = table.Column<bool>(type: "boolean", nullable: false),
                    OlusturulmaTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Randevular_Doktorlar_DoktorId",
                        column: x => x.DoktorId,
                        principalTable: "Doktorlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Hastalar_HastaId",
                        column: x => x.HastaId,
                        principalTable: "Hastalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Uzmanliklar_UzmanlikId",
                        column: x => x.UzmanlikId,
                        principalTable: "Uzmanliklar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Uzmanliklar",
                columns: new[] { "Id", "Aciklama", "Ad", "AktifMi", "Ikon", "OlusturulmaTarihi" },
                values: new object[,]
                {
                    { 1, "Kalp ve damar hastalıkları uzmanı", "Kardiyoloji", true, "❤️", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4431) },
                    { 2, "Sinir sistemi hastalıkları uzmanı", "Nöroloji", true, "🧠", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4442) },
                    { 3, "Kas-iskelet sistemi hastalıkları", "Ortopedi", true, "🦴", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4444) },
                    { 4, "Cilt hastalıkları uzmanı", "Dermatoloji", true, "🩺", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4445) },
                    { 5, "İç hastalıkları uzmanı", "Dahiliye", true, "💊", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4446) },
                    { 6, "Sindirim sistemi hastalıkları", "Gastroenteroloji", true, "🫁", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4448) },
                    { 7, "Göz hastalıkları ve cerrahisi", "Göz Hastalıkları", true, "👁️", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4449) },
                    { 8, "Kulak Burun Boğaz Hastalıkları", "KBB", true, "👂", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4451) },
                    { 9, "Ruh sağlığı ve hastalıkları", "Psikiyatri", true, "🧘", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4452) },
                    { 10, "Üriner sistem hastalıkları", "Üroloji", true, "🩻", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4638) },
                    { 11, "Hormon ve metabolizma hastalıkları", "Endokrinoloji", true, "⚗️", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4639) },
                    { 12, "Cerrahi müdahale gerektiren durumlar", "Genel Cerrahi", true, "🔪", new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4641) }
                });

            migrationBuilder.InsertData(
                table: "Doktorlar",
                columns: new[] { "Id", "Ad", "AktifMi", "Biyografi", "Email", "Fotograf", "OlusturulmaTarihi", "Soyad", "Telefon", "Unvan", "UzmanlikId" },
                values: new object[,]
                {
                    { 1, "Ahmet", true, "20 yıllık kardiyoloji deneyimi", "ahmet.yilmaz@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4974), "Yılmaz", "0212-555-0001", "Prof. Dr.", 1 },
                    { 2, "Fatma", true, "Koroner arter hastalıkları uzmanı", "fatma.kaya@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4986), "Kaya", "0212-555-0002", "Doç. Dr.", 1 },
                    { 3, "Mehmet", true, "Epilepsi ve nöroşirürji uzmanı", "mehmet.demir@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4988), "Demir", "0212-555-0003", "Prof. Dr.", 2 },
                    { 4, "Ayşe", true, "Diz ve kalça protezi cerrahı", "ayse.celik@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4990), "Çelik", "0212-555-0004", "Dr.", 3 },
                    { 5, "Ali", true, "Dermatoloji ve kozmetik cilt", "ali.sahin@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4992), "Şahin", "0212-555-0005", "Doç. Dr.", 4 },
                    { 6, "Zeynep", true, "Diyabet ve iç hastalıkları uzmanı", "zeynep.arslan@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4993), "Arslan", "0212-555-0006", "Prof. Dr.", 5 },
                    { 7, "Mustafa", true, "Gastroenteroloji ve endoskopi uzmanı", "mustafa.koc@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4995), "Koç", "0212-555-0007", "Dr.", 6 },
                    { 8, "Elif", true, "Retina ve göz cerrahisi", "elif.yildiz@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4997), "Yıldız", "0212-555-0008", "Doç. Dr.", 7 },
                    { 9, "Can", true, "Baş boyun ve kulak cerrahisi", "can.ozturk@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(4999), "Öztürk", "0212-555-0009", "Dr.", 8 },
                    { 10, "Selin", true, "Depresyon ve anksiyete bozuklukları", "selin.aktas@poliklinik.com", null, new DateTime(2026, 4, 29, 20, 3, 43, 854, DateTimeKind.Utc).AddTicks(5001), "Aktaş", "0212-555-0010", "Prof. Dr.", 9 }
                });

            migrationBuilder.InsertData(
                table: "MüsaitlikSlotlari",
                columns: new[] { "Id", "AktifMi", "BaslangicSaati", "BitisSaati", "DoktorId", "HaftaGunu", "SlotSuresiDakika" },
                values: new object[,]
                {
                    { 1, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 1, 1, 15 },
                    { 2, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 1, 2, 15 },
                    { 3, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 1, 3, 15 },
                    { 4, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 1, 4, 15 },
                    { 5, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 1, 5, 15 },
                    { 6, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 2, 1, 15 },
                    { 7, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 2, 2, 15 },
                    { 8, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 2, 3, 15 },
                    { 9, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 2, 4, 15 },
                    { 10, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 2, 5, 15 },
                    { 11, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 3, 1, 15 },
                    { 12, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 3, 2, 15 },
                    { 13, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 3, 3, 15 },
                    { 14, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 3, 4, 15 },
                    { 15, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 3, 5, 15 },
                    { 16, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 4, 1, 15 },
                    { 17, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 4, 2, 15 },
                    { 18, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 4, 3, 15 },
                    { 19, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 4, 4, 15 },
                    { 20, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 4, 5, 15 },
                    { 21, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 5, 1, 15 },
                    { 22, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 5, 2, 15 },
                    { 23, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 5, 3, 15 },
                    { 24, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 5, 4, 15 },
                    { 25, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 5, 5, 15 },
                    { 26, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 6, 1, 15 },
                    { 27, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 6, 2, 15 },
                    { 28, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 6, 3, 15 },
                    { 29, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 6, 4, 15 },
                    { 30, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 6, 5, 15 },
                    { 31, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 7, 1, 15 },
                    { 32, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 7, 2, 15 },
                    { 33, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 7, 3, 15 },
                    { 34, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 7, 4, 15 },
                    { 35, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 7, 5, 15 },
                    { 36, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 8, 1, 15 },
                    { 37, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 8, 2, 15 },
                    { 38, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 8, 3, 15 },
                    { 39, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 8, 4, 15 },
                    { 40, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 8, 5, 15 },
                    { 41, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 9, 1, 15 },
                    { 42, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 9, 2, 15 },
                    { 43, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 9, 3, 15 },
                    { 44, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 9, 4, 15 },
                    { 45, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 9, 5, 15 },
                    { 46, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 10, 1, 15 },
                    { 47, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 10, 2, 15 },
                    { 48, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 10, 3, 15 },
                    { 49, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 10, 4, 15 },
                    { 50, true, new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 17, 0, 0, 0), 10, 5, 15 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChatbotKonusmalari_HastaId",
                table: "ChatbotKonusmalari",
                column: "HastaId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatbotMesajlari_KonusmaId",
                table: "ChatbotMesajlari",
                column: "KonusmaId");

            migrationBuilder.CreateIndex(
                name: "IX_DoktorIzinleri_DoktorId",
                table: "DoktorIzinleri",
                column: "DoktorId");

            migrationBuilder.CreateIndex(
                name: "IX_Doktorlar_UzmanlikId",
                table: "Doktorlar",
                column: "UzmanlikId");

            migrationBuilder.CreateIndex(
                name: "IX_MüsaitlikSlotlari_DoktorId",
                table: "MüsaitlikSlotlari",
                column: "DoktorId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_DoktorId_RandevuTarihi_RandevuSaati",
                table: "Randevular",
                columns: new[] { "DoktorId", "RandevuTarihi", "RandevuSaati" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HastaId",
                table: "Randevular",
                column: "HastaId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_UzmanlikId",
                table: "Randevular",
                column: "UzmanlikId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ChatbotMesajlari");

            migrationBuilder.DropTable(
                name: "DoktorIzinleri");

            migrationBuilder.DropTable(
                name: "MüsaitlikSlotlari");

            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ChatbotKonusmalari");

            migrationBuilder.DropTable(
                name: "Doktorlar");

            migrationBuilder.DropTable(
                name: "Hastalar");

            migrationBuilder.DropTable(
                name: "Uzmanliklar");
        }
    }
}
