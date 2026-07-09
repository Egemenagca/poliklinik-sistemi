namespace PoliklinikSistemi.Application.Common.Interfaces;

public interface IChatbotService
{
    UzmanlikTahminiSonuc SikayetAnaliz(string sikayet);
}

public class UzmanlikTahminiSonuc
{
    public string? TahminEdilenUzmanlik { get; set; }
    public float GuvenSkoru { get; set; }
    public string BotYaniti { get; set; } = string.Empty;
    public bool RandevuOneriliyor { get; set; } = true;
}
