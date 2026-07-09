using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Domain.Entities;
using PoliklinikSistemi.Infrastructure.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PoliklinikSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IHastaRepository _hastaRepo;
    private readonly IMailService _mailService;
    private readonly IConfiguration _config;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IHastaRepository hastaRepo,
        IMailService mailService,
        IConfiguration config)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _hastaRepo = hastaRepo;
        _mailService = mailService;
        _config = config;
    }

    [HttpPost("kayit")]
    public async Task<IActionResult> Kayit([FromBody] KayitDto dto)
    {
        var mevcutKullanici = await _userManager.FindByEmailAsync(dto.Email);
        if (mevcutKullanici != null)
            return BadRequest(new { mesaj = "Bu e-posta adresi zaten kayıtlı." });

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Ad = dto.Ad,
            Soyad = dto.Soyad,
            Rol = "Hasta"
        };

        var result = await _userManager.CreateAsync(user, dto.Sifre);
        if (!result.Succeeded)
            return BadRequest(new { hatalar = result.Errors.Select(e => e.Description) });

        await _userManager.AddToRoleAsync(user, "Hasta");

        // Hasta profili oluştur
        var hasta = new Hasta
        {
            Id = user.Id,
            Ad = dto.Ad,
            Soyad = dto.Soyad,
            Email = dto.Email,
            Telefon = dto.Telefon
        };
        await _hastaRepo.AddAsync(hasta);
        await _hastaRepo.SaveChangesAsync();

        // Karşılama maili (hata olursa sessizce geç)
        try { await _mailService.GonderKarsilamaMaili(dto.Email, $"{dto.Ad} {dto.Soyad}"); } catch { }

        return Ok(new { mesaj = "Kayıt başarılı! Sisteme giriş yapabilirsiniz." });
    }

    [HttpPost("giris")]
    public async Task<IActionResult> Giris([FromBody] GirisDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return Unauthorized(new { mesaj = "E-posta veya şifre hatalı." });

        if (await _userManager.IsLockedOutAsync(user))
            return Unauthorized(new { mesaj = "Hesabınız geçici olarak kilitlendi. Lütfen daha sonra tekrar deneyin." });

        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Sifre, lockoutOnFailure: true);
        if (!result.Succeeded)
            return Unauthorized(new { mesaj = "E-posta veya şifre hatalı." });

        var roller = await _userManager.GetRolesAsync(user);
        var token = TokenOlustur(user, roller);

        return Ok(new
        {
            token,
            kullanici = new
            {
                id = user.Id,
                ad = user.Ad,
                soyad = user.Soyad,
                email = user.Email,
                telefon = user.PhoneNumber,
                rol = roller.FirstOrDefault() ?? "Hasta"
            }
        });
    }

    [HttpGet("profil")]
    [Authorize]
    public async Task<IActionResult> GetProfil()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var roller = await _userManager.GetRolesAsync(user);
        var hasta = await _hastaRepo.GetByIdAsync(userId);

        return Ok(new
        {
            id = user.Id,
            ad = user.Ad,
            soyad = user.Soyad,
            email = user.Email,
            telefon = user.PhoneNumber ?? hasta?.Telefon,
            rol = roller.FirstOrDefault() ?? "Hasta",
            kayitTarihi = hasta?.KayitTarihi  // Hasta tablosundan gerçek kayıt tarihi
        });
    }

    [HttpPut("profil-guncelle")]
    [Authorize]
    public async Task<IActionResult> ProfilGuncelle([FromBody] ProfilGuncelleDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        user.Ad = dto.Ad;
        user.Soyad = dto.Soyad;
        user.PhoneNumber = dto.Telefon;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return BadRequest(new { hatalar = result.Errors.Select(e => e.Description) });

        // Hasta tablosunu da güncelle
        var hasta = await _hastaRepo.GetByIdAsync(userId);
        if (hasta != null)
        {
            hasta.Ad = dto.Ad;
            hasta.Soyad = dto.Soyad;
            hasta.Telefon = dto.Telefon;
            await _hastaRepo.UpdateAsync(hasta);
            await _hastaRepo.SaveChangesAsync();
        }

        return Ok(new { mesaj = "Profil başarıyla güncellendi." });
    }

    [HttpPost("sifre-degistir")]
    [Authorize]
    public async Task<IActionResult> SifreDegistir([FromBody] SifreDegistirDto dto)
    {
        if (dto.YeniSifre != dto.YeniSifreTekrar)
            return BadRequest(new { mesaj = "Yeni şifreler eşleşmiyor." });

        if (dto.YeniSifre.Length < 6)
            return BadRequest(new { mesaj = "Şifre en az 6 karakter olmalıdır." });

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var result = await _userManager.ChangePasswordAsync(user, dto.MevcutSifre, dto.YeniSifre);
        if (!result.Succeeded)
        {
            var ilkHata = result.Errors.FirstOrDefault()?.Description ?? "Mevcut şifre hatalı.";
            return BadRequest(new { mesaj = ilkHata.Contains("Incorrect") || ilkHata.Contains("incorrect")
                ? "Mevcut şifre hatalı." : ilkHata });
        }

        return Ok(new { mesaj = "Şifreniz başarıyla değiştirildi." });
    }

    private string TokenOlustur(ApplicationUser user, IList<string> roller)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.GivenName, user.Ad),
            new(ClaimTypes.Surname, user.Soyad),
            new(ClaimTypes.Name, $"{user.Ad} {user.Soyad}"),
        };
        claims.AddRange(roller.Select(r => new Claim(ClaimTypes.Role, r)));

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),  // 7 gün fazla uzun; 8 saat daha güvenli
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public record KayitDto(string Ad, string Soyad, string Email, string Sifre, string? Telefon);
public record GirisDto(string Email, string Sifre);
public record ProfilGuncelleDto(string Ad, string Soyad, string? Telefon);
public record SifreDegistirDto(string MevcutSifre, string YeniSifre, string YeniSifreTekrar);
