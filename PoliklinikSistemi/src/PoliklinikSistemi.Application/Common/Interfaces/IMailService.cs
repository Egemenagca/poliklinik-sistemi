namespace PoliklinikSistemi.Application.Common.Interfaces;

public interface IMailService
{
    Task GonderRandevuOnay(string email, string hastaAd, string doktorAd, DateTime tarih, TimeSpan saat, string uzmanlik);
    Task GonderRandevuHatirlama(string email, string hastaAd, string doktorAd, DateTime tarih, TimeSpan saat);
    Task GonderRandevuIptal(string email, string hastaAd, string doktorAd, DateTime tarih, string neden);
    Task GonderKarsilamaMaili(string email, string hastaAd);
}
