using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PoliklinikSistemi.Application.Common.Interfaces;
using PoliklinikSistemi.Domain.Entities;

namespace PoliklinikSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoktorlarController : ControllerBase
{
    private readonly IDoktorRepository _doktorRepo;
    private readonly IUzmanlikRepository _uzmanlikRepo;

    public DoktorlarController(IDoktorRepository doktorRepo, IUzmanlikRepository uzmanlikRepo)
    {
        _doktorRepo = doktorRepo;
        _uzmanlikRepo = uzmanlikRepo;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] int? uzmanlikId)
    {
        var doktorlar = uzmanlikId.HasValue
            ? await _doktorRepo.GetByUzmanlikAsync(uzmanlikId.Value)
            : await _doktorRepo.GetAllAsync();

        return Ok(doktorlar.Select(d => new
        {
            d.Id,
            d.Ad,
            d.Soyad,
            d.Unvan,
            tamAd = d.TamAd,
            d.Fotograf,
            d.Biyografi,
            d.Email,
            d.Telefon,
            uzmanlik = new { d.Uzmanlik?.Id, d.Uzmanlik?.Ad, d.Uzmanlik?.Ikon }
        }));
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var doktor = await _doktorRepo.GetByIdAsync(id);
        if (doktor == null) return NotFound();

        return Ok(new
        {
            doktor.Id,
            doktor.Ad,
            doktor.Soyad,
            doktor.Unvan,
            tamAd = doktor.TamAd,
            doktor.Fotograf,
            doktor.Biyografi,
            doktor.Email,
            uzmanlik = new { doktor.Uzmanlik?.Id, doktor.Uzmanlik?.Ad },
            musaitlikSlotlari = doktor.MüsaitlikSlotlari.Select(s => new
            {
                s.HaftaGunu,
                baslangic = s.BaslangicSaati.ToString(@"hh\:mm"),
                bitis = s.BitisSaati.ToString(@"hh\:mm"),
                s.SlotSuresiDakika
            })
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] DoktorEkleDto dto)
    {
        var doktor = new Doktor
        {
            Ad = dto.Ad,
            Soyad = dto.Soyad,
            Unvan = dto.Unvan,
            UzmanlikId = dto.UzmanlikId,
            Biyografi = dto.Biyografi,
            Email = dto.Email,
            Telefon = dto.Telefon
        };

        await _doktorRepo.AddAsync(doktor);
        await _doktorRepo.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = doktor.Id }, new { doktor.Id });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] DoktorEkleDto dto)
    {
        var doktor = await _doktorRepo.GetByIdAsync(id);
        if (doktor == null) return NotFound();

        doktor.Ad = dto.Ad;
        doktor.Soyad = dto.Soyad;
        doktor.Unvan = dto.Unvan;
        doktor.UzmanlikId = dto.UzmanlikId;
        doktor.Biyografi = dto.Biyografi;
        doktor.Email = dto.Email;
        doktor.Telefon = dto.Telefon;

        await _doktorRepo.UpdateAsync(doktor);
        await _doktorRepo.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _doktorRepo.DeleteAsync(id);
        await _doktorRepo.SaveChangesAsync();
        return NoContent();
    }
}

[ApiController]
[Route("api/[controller]")]
public class UzmanliklarController : ControllerBase
{
    private readonly IUzmanlikRepository _uzmanlikRepo;

    public UzmanliklarController(IUzmanlikRepository uzmanlikRepo)
    {
        _uzmanlikRepo = uzmanlikRepo;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var uzmanliklar = await _uzmanlikRepo.GetAllAsync();
        return Ok(uzmanliklar);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var uzmanlik = await _uzmanlikRepo.GetByIdAsync(id);
        return uzmanlik == null ? NotFound() : Ok(uzmanlik);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] UzmanlikEkleDto dto)
    {
        var uzmanlik = new Uzmanlik { Ad = dto.Ad, Aciklama = dto.Aciklama, Ikon = dto.Ikon };
        await _uzmanlikRepo.AddAsync(uzmanlik);
        await _uzmanlikRepo.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = uzmanlik.Id }, uzmanlik);
    }
}

public record DoktorEkleDto(string Ad, string Soyad, string? Unvan, int UzmanlikId, string? Biyografi, string? Email, string? Telefon);
public record UzmanlikEkleDto(string Ad, string Aciklama, string Ikon);
