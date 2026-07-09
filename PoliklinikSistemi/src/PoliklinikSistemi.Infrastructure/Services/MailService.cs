using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using PoliklinikSistemi.Application.Common.Interfaces;

namespace PoliklinikSistemi.Infrastructure.Services;

public class MailService : IMailService
{
    private readonly IConfiguration _config;

    public MailService(IConfiguration config)
    {
        _config = config;
    }

    private async Task SendMailAsync(string toEmail, string toName, string subject, string htmlBody)
    {
        var mailSettings = _config.GetSection("MailSettings");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            mailSettings["SenderName"] ?? "Poliklinik Sistemi",
            mailSettings["SenderEmail"] ?? "noreply@poliklinik.com"));
        message.To.Add(new MailboxAddress(toName, toEmail));
        message.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = htmlBody };
        message.Body = builder.ToMessageBody();

        try
        {
            using var client = new SmtpClient();
            await client.ConnectAsync(
                mailSettings["SmtpHost"] ?? "smtp.gmail.com",
                int.TryParse(mailSettings["SmtpPort"], out var smtpPort) ? smtpPort : 587,
                SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(
                mailSettings["SmtpUser"],
                mailSettings["SmtpPass"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            // Loglama yap, mail gönderilemese de sistem çalışmaya devam eder
            Console.WriteLine($"[MAIL HATA] {ex.Message}");
        }
    }

    public async Task GonderRandevuOnay(string email, string hastaAd, string doktorAd,
        DateTime tarih, TimeSpan saat, string uzmanlik)
    {
        var html = $$"""
            <!DOCTYPE html>
            <html lang="tr">
            <head><meta charset="UTF-8"><style>
            body { font-family:'Segoe UI',Arial,sans-serif; background:#f0f4ff; margin:0; padding:20px }
            .card { background:#fff; border-radius:16px; max-width:560px; margin:auto; padding:40px; box-shadow:0 4px 24px rgba(26,111,191,0.12) }
            .header { background:linear-gradient(135deg,#1A6FBF,#0d4e8f); color:#fff; border-radius:12px; padding:24px; text-align:center; margin-bottom:28px }
            .header h1 { margin:0; font-size:22px }
            .info-row { display:flex; justify-content:space-between; padding:12px 0; border-bottom:1px solid #e8ecf5 }
            .info-label { color:#6b7a99; font-size:14px }
            .info-val { color:#1a2340; font-weight:600 }
            .badge { background:#e8f5e9; color:#28a745; border-radius:20px; padding:4px 14px; font-size:13px; font-weight:600 }
            .footer { text-align:center; margin-top:28px; color:#9ba8bf; font-size:12px }
            </style></head>
            <body>
            <div class="card">
              <div class="header">
                <div style="font-size:40px;margin-bottom:8px">🏥</div>
                <h1>Randevu Onaylandı!</h1>
                <p style="margin:4px 0;opacity:.9">Randevunuz başarıyla oluşturuldu.</p>
              </div>
              <div class="info-row"><span class="info-label">Hasta</span><span class="info-val">{{hastaAd}}</span></div>
              <div class="info-row"><span class="info-label">Doktor</span><span class="info-val">{{doktorAd}}</span></div>
              <div class="info-row"><span class="info-label">Uzmanlık</span><span class="info-val">{{uzmanlik}}</span></div>
              <div class="info-row"><span class="info-label">Tarih</span><span class="info-val">{{tarih:dd MMMM yyyy dddd}}</span></div>
              <div class="info-row"><span class="info-label">Saat</span><span class="info-val">{{saat:hh\:mm}}</span></div>
              <div class="info-row"><span class="info-label">Durum</span><span class="badge">✓ Onaylandı</span></div>
              <div style="background:#fff8e1; border-radius:10px; padding:16px; margin-top:20px">
                <b>⚠️ Önemli:</b> Randevunuzdan 10 dakika önce poliklinik girişinde bulunmanız gerekmektedir.
                Randevuyu iptal etmek için sistemimize giriş yapınız.
              </div>
              <div class="footer">Poliklinik Randevu Sistemi • Bu otomatik bir e-postadır, lütfen yanıtlamayınız.</div>
            </div>
            </body></html>
            """;

        await SendMailAsync(email, hastaAd, "✅ Randevu Onayı - Poliklinik Sistemi", html);
    }

    public async Task GonderRandevuHatirlama(string email, string hastaAd, string doktorAd,
        DateTime tarih, TimeSpan saat)
    {
        var html = $$"""
            <!DOCTYPE html>
            <html lang="tr">
            <head><meta charset="UTF-8"><style>
            body { font-family:'Segoe UI',Arial,sans-serif; background:#fff3e0; margin:0; padding:20px }
            .card { background:#fff; border-radius:16px; max-width:560px; margin:auto; padding:40px; box-shadow:0 4px 24px rgba(255,152,0,0.15) }
            .header { background:linear-gradient(135deg,#ff9800,#e65100); color:#fff; border-radius:12px; padding:24px; text-align:center }
            </style></head>
            <body>
            <div class="card">
              <div class="header">
                <div style="font-size:40px;margin-bottom:8px">🔔</div>
                <h1 style="margin:0">Randevu Hatırlatması</h1>
              </div>
              <p style="color:#333;margin-top:24px">Sayın <b>{{hastaAd}}</b>,</p>
              <p>Yarın <b>{{tarih:dd MMMM yyyy}}</b> günü saat <b>{{saat:hh\:mm}}</b>'de <b>{{doktorAd}}</b> ile randevunuz bulunmaktadır.</p>
              <p>Lütfen zamanında gelmeyi unutmayınız. 🏥</p>
            </div>
            </body></html>
            """;

        await SendMailAsync(email, hastaAd, "🔔 Randevu Hatırlatması - Yarın Randevunuz Var!", html);
    }

    public async Task GonderRandevuIptal(string email, string hastaAd, string doktorAd,
        DateTime tarih, string neden)
    {
        var html = $$"""
            <!DOCTYPE html>
            <html lang="tr">
            <head><meta charset="UTF-8"><style>
            body { font-family:'Segoe UI',Arial,sans-serif; background:#fce4ec; margin:0; padding:20px }
            .card { background:#fff; border-radius:16px; max-width:560px; margin:auto; padding:40px; box-shadow:0 4px 24px rgba(233,30,99,0.12) }
            .header { background:linear-gradient(135deg,#e91e63,#880e4f); color:#fff; border-radius:12px; padding:24px; text-align:center }
            </style></head>
            <body>
            <div class="card">
              <div class="header">
                <div style="font-size:40px;margin-bottom:8px">❌</div>
                <h1 style="margin:0">Randevu İptal Edildi</h1>
              </div>
              <p style="color:#333;margin-top:24px">Sayın <b>{{hastaAd}}</b>,</p>
              <p><b>{{tarih:dd MMMM yyyy}}</b> tarihli <b>{{doktorAd}}</b> randevunuz iptal edilmiştir.</p>
              <p><b>Neden:</b> {{neden}}</p>
              <p>Yeni randevu almak için sisteme giriş yapabilirsiniz.</p>
            </div>
            </body></html>
            """;

        await SendMailAsync(email, hastaAd, "❌ Randevu İptal Bildirimi - Poliklinik Sistemi", html);
    }

    public async Task GonderKarsilamaMaili(string email, string hastaAd)
    {
        var html = $$"""
            <!DOCTYPE html>
            <html lang="tr">
            <head><meta charset="UTF-8"><style>
            body { font-family:'Segoe UI',Arial,sans-serif; background:#e8f5e9; margin:0; padding:20px }
            .card { background:#fff; border-radius:16px; max-width:560px; margin:auto; padding:40px; box-shadow:0 4px 24px rgba(40,167,69,0.12) }
            .header { background:linear-gradient(135deg,#28a745,#1e7e34); color:#fff; border-radius:12px; padding:24px; text-align:center }
            </style></head>
            <body>
            <div class="card">
              <div class="header">
                <div style="font-size:40px;margin-bottom:8px">🎉</div>
                <h1 style="margin:0">Hoş Geldiniz!</h1>
              </div>
              <p style="color:#333;margin-top:24px">Sayın <b>{{hastaAd}}</b>,</p>
              <p>Poliklinik Randevu Sistemine başarıyla kaydoldunuz. Artık kolayca randevu alabilirsiniz.</p>
              <ul>
                <li>Uzmanına göre doktor seçin</li>
                <li>Uygun saati takvimden belirleyin</li>
                <li>Anında randevunuzu alın</li>
              </ul>
            </div>
            </body></html>
            """;

        await SendMailAsync(email, hastaAd, "🎉 Poliklinik Sistemine Hoş Geldiniz!", html);
    }
}
