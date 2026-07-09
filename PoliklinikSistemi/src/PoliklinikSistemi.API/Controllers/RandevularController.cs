using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoliklinikSistemi.Application.Features.Randevular.Commands;
using PoliklinikSistemi.Application.Features.Randevular.Queries;
using PoliklinikSistemi.Domain.Enums;
using PoliklinikSistemi.Infrastructure.Persistence;
using System.Security.Claims;

namespace PoliklinikSistemi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RandevularController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly AppDbContext _context;

    public RandevularController(IMediator mediator, AppDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }

    [HttpPost("al")]
    public async Task<IActionResult> RandevuAl([FromBody] RandevuAlRequest request)
    {
        var hastaId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var command = new RandevuAlCommand(
            hastaId,
            request.DoktorId,
            request.UzmanlikId,
            request.RandevuTarihi,
            request.RandevuSaati,
            request.Notlar);

        var result = await _mediator.Send(command);
        if (!result.Basarili)
            return BadRequest(new { mesaj = result.Mesaj });

        return Ok(new { randevuId = result.RandevuId, mesaj = result.Mesaj });
    }

    [HttpDelete("{id}/iptal")]
    public async Task<IActionResult> RandevuIptal(int id, [FromBody] IptalRequest request)
    {
        var hastaId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _mediator.Send(new RandevuIptalCommand(id, hastaId, request.Neden));

        if (!result)
            return BadRequest(new { mesaj = "Randevu iptal edilemedi." });

        return Ok(new { mesaj = "Randevunuz başarıyla iptal edildi." });
    }

    [HttpGet("benimkiler")]
    public async Task<IActionResult> GetBenimRandevularim()
    {
        var hastaId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await _mediator.Send(new HastaRandevulariGetirQuery(hastaId));
        return Ok(result);
    }

    [HttpGet("doktorkiler")]
    [Authorize(Roles = "Doktor,Admin")]
    public async Task<IActionResult> GetDoktorRandevulari()
    {
        var email = User.FindFirstValue(ClaimTypes.Email)!;
        var result = await _mediator.Send(new DoktorRandevulariGetirQuery(email));
        return Ok(result);
    }

    [HttpGet("musait-slotlar")]
    [AllowAnonymous]
    public async Task<IActionResult> GetMüsaitSlotlar([FromQuery] int doktorId, [FromQuery] DateTime tarih)
    {
        var result = await _mediator.Send(new MüsaitSlotlarGetirQuery(doktorId, tarih));
        return Ok(result.Select(s => s.ToString(@"hh\:mm")));
    }

    // ─── DOKTOR: Randevu Onay/Red ─────────────────────────────────────────

    [HttpPut("{id}/onayla")]
    [Authorize(Roles = "Doktor,Admin")]
    public async Task<IActionResult> RandevuOnayla(int id)
    {
        var randevu = await _context.Randevular.FindAsync(id);
        if (randevu == null) return NotFound();

        randevu.Durum = RandevuDurum.Onaylandi;
        await _context.SaveChangesAsync();
        return Ok(new { mesaj = "Randevu onaylandı." });
    }

    [HttpPut("{id}/reddet")]
    [Authorize(Roles = "Doktor,Admin")]
    public async Task<IActionResult> RandevuReddet(int id, [FromBody] DoktorNotDto dto)
    {
        var randevu = await _context.Randevular.FindAsync(id);
        if (randevu == null) return NotFound();

        randevu.Durum = RandevuDurum.Iptal;
        randevu.DoktorNotlari = dto.Not;
        await _context.SaveChangesAsync();
        return Ok(new { mesaj = "Randevu reddedildi." });
    }

    [HttpPut("{id}/tamamla")]
    [Authorize(Roles = "Doktor,Admin")]
    public async Task<IActionResult> RandevuTamamla(int id, [FromBody] DoktorNotDto dto)
    {
        var randevu = await _context.Randevular.FindAsync(id);
        if (randevu == null) return NotFound();

        randevu.Durum = RandevuDurum.Tamamlandi;
        if (!string.IsNullOrEmpty(dto.Not))
            randevu.DoktorNotlari = dto.Not;
        await _context.SaveChangesAsync();
        return Ok(new { mesaj = "Randevu tamamlandı olarak işaretlendi." });
    }

    [HttpPut("{id}/not-ekle")]
    [Authorize(Roles = "Doktor,Admin")]
    public async Task<IActionResult> DoktorNotEkle(int id, [FromBody] DoktorNotDto dto)
    {
        var randevu = await _context.Randevular.FindAsync(id);
        if (randevu == null) return NotFound();

        randevu.DoktorNotlari = dto.Not;
        await _context.SaveChangesAsync();
        return Ok(new { mesaj = "Not eklendi." });
    }
}

public record RandevuAlRequest(int DoktorId, int UzmanlikId, DateTime RandevuTarihi, TimeSpan RandevuSaati, string? Notlar);
public record IptalRequest(string? Neden);
public record DoktorNotDto(string? Not);
