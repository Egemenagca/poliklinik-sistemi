using Microsoft.Extensions.Logging;
using Microsoft.ML;
using Microsoft.ML.Data;
using PoliklinikSistemi.Application.Common.Interfaces;

namespace PoliklinikSistemi.Infrastructure.ML;

public class SikayetVeri
{
    public string Sikayet { get; set; } = string.Empty;
    public string Uzmanlik { get; set; } = string.Empty;
}

public class UzmanlikTahmini
{
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;
    public float[] Score { get; set; } = Array.Empty<float>();
}

public class ChatbotService : IChatbotService
{
    private readonly MLContext _mlContext;
    private PredictionEngine<SikayetVeri, UzmanlikTahmini>? _predictionEngine;
    private readonly string _modelPath;
    private readonly ILogger<ChatbotService> _logger;

    private static readonly Dictionary<string, string> _uzmanlikAciklamalari = new()
    {
        ["Kardiyoloji"] = "kalp ve damar hastalıkları",
        ["Nöroloji"] = "beyin ve sinir sistemi hastalıkları",
        ["Ortopedi"] = "kemik, eklem ve kas hastalıkları",
        ["Dermatoloji"] = "cilt ve deri hastalıkları",
        ["Dahiliye"] = "genel iç hastalıkları",
        ["Gastroenteroloji"] = "sindirim sistemi hastalıkları",
        ["Göz Hastalıkları"] = "göz ve görme sorunları",
        ["KBB"] = "kulak, burun ve boğaz hastalıkları",
        ["Psikiyatri"] = "ruh sağlığı ve psikolojik sorunlar",
        ["Üroloji"] = "idrar yolları ve böbrek hastalıkları",
        ["Endokrinoloji"] = "hormon ve metabolizma bozuklukları",
        ["Genel Cerrahi"] = "cerrahi müdahale gerektiren durumlar"
    };

    public ChatbotService(string modelPath, ILogger<ChatbotService> logger)
    {
        _mlContext = new MLContext(seed: 42);
        _modelPath = modelPath;
        _logger = logger;
        YükleModel();
    }

    private void YükleModel()
    {
        if (!File.Exists(_modelPath))
        {
            _logger.LogWarning("[CHATBOT] ML model dosyası bulunamadı: {Path}", _modelPath);
            return;
        }

        try
        {
            var model = _mlContext.Model.Load(_modelPath, out _);
            _predictionEngine = _mlContext.Model
                .CreatePredictionEngine<SikayetVeri, UzmanlikTahmini>(model);
            _logger.LogInformation("[CHATBOT] ML model başarıyla yüklendi: {Path}", _modelPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[CHATBOT] ML model yüklenirken hata oluştu: {Path}", _modelPath);
            _predictionEngine = null;
        }
    }

    public UzmanlikTahminiSonuc SikayetAnaliz(string sikayet)
    {
        if (string.IsNullOrWhiteSpace(sikayet))
        {
            return new UzmanlikTahminiSonuc
            {
                TahminEdilenUzmanlik = "Dahiliye",
                GuvenSkoru = 0f,
                BotYaniti = "Şikayetinizi değerlendiremedim. Lütfen Dahiliye bölümüne başvurunuz veya şikayetlerinizi daha ayrıntılı belirtiniz.",
                RandevuOneriliyor = true
            };
        }

        var temizSikayet = sikayet.ToLower().Trim();
        temizSikayet = new string(temizSikayet.Where(c => !char.IsPunctuation(c)).ToArray()).Trim();

        // 1. Çok kısa girişleri yakala
        if (temizSikayet.Length < 3)
        {
            return new UzmanlikTahminiSonuc
            {
                TahminEdilenUzmanlik = null,
                GuvenSkoru = 0f,
                BotYaniti = "Size daha iyi yardımcı olabilmem için yaşadığınız şikayet veya belirtileri en az birkaç kelimeyle detaylı yazabilir misiniz? (Örn: 'Başım ağrıyor', 'Midemde yanma var')",
                RandevuOneriliyor = false
            };
        }

        // 2. Yardım ve bilgi taleplerini yakala
        var yardimKelimeleri = new[] { "kimsin", "nedir", "yardım", "yardim", "nasıl çalışır", "nasil calisir", "ne işe yararsın", "ne ise yararsin" };
        if (yardimKelimeleri.Any(y => temizSikayet.Contains(y)))
        {
            return new UzmanlikTahminiSonuc
            {
                TahminEdilenUzmanlik = null,
                GuvenSkoru = 1.0f,
                BotYaniti = "Ben yapay zeka destekli bir poliklinik yönlendirme asistanıyım 🤖. Şikayetlerinizi analiz ederek sizi en uygun uzmanlık alanına yönlendirebilirim. Lütfen belirtilerinizi yazın. Örneğin; 'Göğsümde sıkışma ve ağrı var' yazarak deneyebilirsiniz.",
                RandevuOneriliyor = false
            };
        }

        // 3. Sohbet/Selamlaşma kelimelerini ayıkla
        var kelimeler = temizSikayet.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var selamKelimeleri = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "merhaba", "selam", "mrb", "slm", "günaydın", "gunaydin", "iyi", "günler", "gunler",
            "akşamlar", "aksamlar", "geceler", "hello", "hi", "hey", "selamlar", "merhabalar"
        };
        var tesekkurKelimeleri = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "teşekkürler", "teşekkür", "tesekkurler", "tesekkur", "ederim", "sağ", "ol", "sağol", "sagol",
            "tşk", "tsk", "eyvallah"
        };
        var halhatirKelimeleri = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "nasılsın", "nasilsin", "gidiyor", "keyifler", "naber", "nasılsınız", "nasilsiniz"
        };
        var vedalasmaKelimeleri = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "görüşürüz", "gorusuruz", "hoşça", "kal", "hoscakal", "bay", "bye"
        };

        var sohbetKelimeleri = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        sohbetKelimeleri.UnionWith(selamKelimeleri);
        sohbetKelimeleri.UnionWith(tesekkurKelimeleri);
        sohbetKelimeleri.UnionWith(halhatirKelimeleri);
        sohbetKelimeleri.UnionWith(vedalasmaKelimeleri);

        bool hepsiSohbetMi = kelimeler.Length > 0 && kelimeler.All(k => sohbetKelimeleri.Contains(k));

        if (hepsiSohbetMi)
        {
            string botYaniti;
            if (kelimeler.Any(k => selamKelimeleri.Contains(k)))
            {
                botYaniti = "Merhaba! Ben Dr. Bot 🤖. Size en doğru polikliniği önerebilmem için lütfen yaşadığınız şikayetleri veya belirtileri kısaca yazar mısınız? (Örn: 'Başım ağrıyor ve dönüyor' veya 'Midemde yanma var')";
            }
            else if (kelimeler.Any(k => tesekkurKelimeleri.Contains(k)))
            {
                botYaniti = "Rica ederim! Sağlıklı günler dilerim. Yardımcı olabileceğim başka bir şikayetiniz var mı? 🌸";
            }
            else if (kelimeler.Any(k => halhatirKelimeleri.Contains(k)))
            {
                botYaniti = "Çok teşekkür ederim, sizleri sağlıklı ve iyi görmek beni mutlu ediyor! Size yardımcı olabileceğim bir sağlık şikayetiniz var mı?";
            }
            else
            {
                botYaniti = "Görüşmek üzere, kendinize çok iyi bakın! Sağlıklı günler dilerim.";
            }

            return new UzmanlikTahminiSonuc
            {
                TahminEdilenUzmanlik = null,
                GuvenSkoru = 1.0f,
                BotYaniti = botYaniti,
                RandevuOneriliyor = false
            };
        }

        if (_predictionEngine == null)
        {
            return new UzmanlikTahminiSonuc
            {
                TahminEdilenUzmanlik = "Dahiliye",
                GuvenSkoru = 0f,
                BotYaniti = "Şikayetinizi değerlendiremedim. Lütfen Dahiliye bölümüne başvurunuz veya şikayetlerinizi daha ayrıntılı belirtiniz.",
                RandevuOneriliyor = true
            };
        }

        var veri = new SikayetVeri { Sikayet = temizSikayet };
        var tahmin = _predictionEngine.Predict(veri);

        var guven = tahmin.Score.Length > 0 ? tahmin.Score.Max() : 0f;
        var uzmanlik = tahmin.PredictedLabel;
        var aciklama = _uzmanlikAciklamalari.GetValueOrDefault(uzmanlik, "ilgili uzmanlık alanı");

        string yanit;
        if (guven >= 0.40f)
        {
            yanit = $"Anlattığınız belirtiler değerlendirildi 🔍\n\n" +
                     $"Semptomlarınız **{uzmanlik}** ({aciklama}) uzmanlığıyla ilişkili görünüyor.\n\n" +
                     $"📊 Analiz güveni: %{(guven * 100):F0}\n\n" +
                     $"Size en uygun **{uzmanlik}** doktorumuzu önereyim mi?";
        }
        else if (guven >= 0.20f)
        {
            yanit = $"Belirtileriniz değerlendirildi 🔍\n\n" +
                     $"Şikayetleriniz **{uzmanlik}** alanıyla bağlantılı olabilir, ancak kesin yönlendirme için ek bilgiye ihtiyacım var.\n\n" +
                     $"Belirtilerinizi biraz daha detaylı anlatır mısınız? (ağrı süresi, yoğunluğu, eşlik eden semptomlar)";
        }
        else
        {
            yanit = $"Belirtileriniz birden fazla uzmanlık alanını ilgilendirebilir.\n\n" +
                     $"Size **Dahiliye** (iç hastalıkları) bölümümüzü öneririm; uzman hekimimiz sizi doğru yönlendirecektir.\n\n" +
                     $"Belirtilerinizi daha ayrıntılı yazarsanız daha iyi yardımcı olabilirim.";
            uzmanlik = "Dahiliye";
        }

        return new UzmanlikTahminiSonuc
        {
            TahminEdilenUzmanlik = uzmanlik,
            GuvenSkoru = guven,
            BotYaniti = yanit,
            RandevuOneriliyor = guven >= 0.20f
        };
    }
}
