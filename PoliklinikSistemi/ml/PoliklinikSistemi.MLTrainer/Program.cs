using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Text;

// ── DATASET DÖNÜŞTÜRME MODU (dataset.csv -> egitim_verisi.csv) ─────────────────
// Eğer program çalıştırılırken "--convert" parametresi verilirse, ham İngilizce
// dataset.csv dosyasını DatasetConverter aracılığıyla Türkçeleştirir ve kaydeder.
if (args.Contains("--convert"))
{
    var baseDir = Directory.GetCurrentDirectory();
    var datasetPath = Path.Combine(baseDir, "..", "..", "dataset.csv");
    if (!File.Exists(datasetPath))
        datasetPath = Path.Combine(baseDir, "dataset.csv");

    var hedefPath = Path.Combine(baseDir, "egitim_verisi.csv");

    // Dönüştürme işlemini tetikleyen statik metot çağrısı
    DatasetConverter.Run(datasetPath, hedefPath);
    Console.WriteLine("\nDönüştürme tamamlandı. Eğitime devam ediliyor...\n");
}
// ────────────────────────────────────────────────────────────────────────────

Console.WriteLine("🤖 Poliklinik ML Model Eğitimi Başlıyor...");
Console.WriteLine("=========================================");

// 1. MLCONTEXT BAŞLATMA
// MLContext, ML.NET'teki tüm işlemlerin (veri yükleme, ön işleme, eğitim, test vb.) 
// yönetildiği ana sınıftır. Seed: 42 verilerek sonuçların tekrarlanabilir (reproducible) olması sağlanır.
var mlContext = new MLContext(seed: 42);

// 2. VERİ DOSYASININ YOLUNU BELİRLEME
var dataPath = Path.Combine(AppContext.BaseDirectory, "egitim_verisi.csv");
if (!File.Exists(dataPath))
    dataPath = Path.Combine(Directory.GetCurrentDirectory(), "egitim_verisi.csv");

Console.WriteLine($"📂 Veri dosyası: {dataPath}");

// 3. VERİ YÜKLEYİCİ (TEXT LOADER) OLUŞTURMA
// CSV formatındaki veriyi okumak için kolon şemasını tanımlıyoruz.
// 0. kolonu "Sikayet" (Girdi metni), 1. kolonu "Uzmanlik" (Hedef poliklinik sınıfı) olarak eşliyoruz.
var loader = mlContext.Data.CreateTextLoader(
    separatorChar: ',',
    hasHeader: true,
    columns: new[]
    {
        new TextLoader.Column("Sikayet", DataKind.String, 0),
        new TextLoader.Column("Uzmanlik", DataKind.String, 1)
    });

// Veriyi belleğe yükleme (Lazy loading prensibiyle çalışır)
var data = loader.Load(dataPath);

// Toplam kayıt sayısını hesaplama ve konsola yazdırma
var rowCount = mlContext.Data.CreateEnumerable<SikayetGirdisi>(data, reuseRowObject: false).Count();
Console.WriteLine($"📊 Toplam eğitim verisi: {rowCount} kayıt");

// 4. TÜRKÇE STOPWORDS (ETKİSİZ KELİMELER) LİSTESİ
// Metin analizinde cümlenin poliklinik sınıfını tahmin etmeye katkısı olmayan, 
// sadece dilbilgisi bağı kuran kelimeleri (stopwords) temizlemek için listeliyoruz.
var stopwords = new[]
{
    "ve", "ile", "bir", "bu", "da", "de", "den", "den", "için",
    "var", "yok", "çok", "az", "ben", "benim", "bende", "bana",
    "olan", "olan", "oldu", "oluyor", "gibi", "kadar", "sonra",
    "önce", "veya", "ya", "mi", "mı", "mu", "mü", "ki", "ama"
};

// 5. TRAIN / TEST SPLIT (%80 Eğitim - %20 Test)
// Veri setini modelin eğitimi için %80, eğitilen modeli test etmek için %20 oranında ikiye bölüyoruz.
// Tekrarlanabilir sonuçlar elde etmek için aynı seed (42) kullanılır.
var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.20, seed: 42);

Console.WriteLine("🔧 Pipeline'lar oluşturuluyor...");

// 6. ETİKET KODLAMA (LABEL ENCODING)
// Makine öğrenmesi algoritmaları metin etiketleri (örn: "Kardiyoloji") doğrudan anlayamaz.
// Bu yüzden "Uzmanlik" sütununu sayısal anahtarlara (Key type) dönüştürüp "Label" adında yeni bir sütun oluşturuyoruz.
var labelEncoding = mlContext.Transforms.Conversion
    .MapValueToKey(inputColumnName: "Uzmanlik", outputColumnName: "Label");

// 7. UNIGRAM ÖZELLİK ÇIKARIM AYARLARI
// Kelimeleri tek tek (1-gram) ele alan ve Türkçe stopwords temizliği yapan TF-IDF ayarları.
var unigramOptions = new TextFeaturizingEstimator.Options
{
    WordFeatureExtractor = new WordBagEstimator.Options
    {
        NgramLength = 1,
        UseAllLengths = false,
        Weighting = NgramExtractingEstimator.WeightingCriteria.TfIdf // Terim Sıklığı - Ters Belge Sıklığı ağırlıklandırması
    },
    CharFeatureExtractor = null, // Karakter düzeyinde analiz kapalı
    StopWordsRemoverOptions = new CustomStopWordsRemovingEstimator.Options
    {
        StopWords = stopwords
    }
};

// 8. BIGRAM / TRIGRAM ÖZELLİK ÇIKARIM AYARLARI
// Kelime düzeyinde ikili kelime gruplarını (Bigram) ve karakter düzeyinde üçlü grupları (Trigram) ele alan
// ve daha karmaşık metin kalıplarını yakalamaya yarayan gelişmiş TF-IDF ayarları.
var bigramOptions = new TextFeaturizingEstimator.Options
{
    WordFeatureExtractor = new WordBagEstimator.Options
    {
        NgramLength = 2,
        UseAllLengths = true,
        Weighting = NgramExtractingEstimator.WeightingCriteria.TfIdf
    },
    CharFeatureExtractor = new WordBagEstimator.Options
    {
        NgramLength = 3,
        UseAllLengths = false,
        Weighting = NgramExtractingEstimator.WeightingCriteria.TfIdf
    },
    StopWordsRemoverOptions = new CustomStopWordsRemovingEstimator.Options
    {
        StopWords = stopwords
    }
};

// 9. ORTAK NLP ÖN İŞLEME PİPELİNE'I (FEATURE PIPELINE)
// Adımları sırasıyla birbirine ekliyoruz:
// - Sınıf isimlerini sayısal anahtara çevir (Label encoding)
// - "Sikayet" metninden 1-gram TF-IDF özellikleri çıkar ve "UnigramFeatures" adıyla sakla
// - "Sikayet" metninden 2-gram / 3-gram özellikleri çıkar ve "BigramFeatures" adıyla sakla
// - Bu iki özellik vektörünü tek bir "Features" sütununda birleştir (Concatenate)
// - Eğitim süresini optimize etmek için ara kontrol noktası (CacheCheckpoint) koy.
var featurePipeline = labelEncoding
    .Append(mlContext.Transforms.Text.FeaturizeText("UnigramFeatures", unigramOptions, "Sikayet"))
    .Append(mlContext.Transforms.Text.FeaturizeText("BigramFeatures", bigramOptions, "Sikayet"))
    .Append(mlContext.Transforms.Concatenate("Features", "UnigramFeatures", "BigramFeatures"))
    .AppendCacheCheckpoint(mlContext);

// ─────────────────────────────────────────────────────
// MODEL 1: SDCA Maximum Entropy (Eğitim & Çıkış Dönüşümü)
// ─────────────────────────────────────────────────────
// Stokastik Dual Koordinat Artışı algoritmasıyla eğitilen maksimum entropi (Çok Sınıflı Lojistik Regresyon) modelidir.
// Son adımda tahmin edilen sayısal anahtar sınıfı tekrar metin tipine ("PredictedLabel") geri dönüştürülür.
var sdcaPipeline = featurePipeline
    .Append(mlContext.MulticlassClassification.Trainers
        .SdcaMaximumEntropy(
            labelColumnName: "Label",
            featureColumnName: "Features",
            maximumNumberOfIterations: 300, // Maksimum iterasyon limiti
            l1Regularization: 0.005f,      // L1 (Lasso) Regülasyon katsayısı
            l2Regularization: 0.0005f))    // L2 (Ridge) Regülasyon katsayısı
    .Append(mlContext.Transforms.Conversion
        .MapKeyToValue(inputColumnName: "PredictedLabel", outputColumnName: "PredictedLabel"));

// ─────────────────────────────────────────────────────
// MODEL 2: Naive Bayes (Eğitim & Çıkış Dönüşümü)
// ─────────────────────────────────────────────────────
// Kelimelerin birbirinden bağımsız olduğunu varsayan olasılık temelli sınıflandırma algoritmasıdır.
var naiveBayesPipeline = featurePipeline
    .Append(mlContext.MulticlassClassification.Trainers
        .NaiveBayes(
            labelColumnName: "Label",
            featureColumnName: "Features"))
    .Append(mlContext.Transforms.Conversion
        .MapKeyToValue(inputColumnName: "PredictedLabel", outputColumnName: "PredictedLabel"));

// ─────────────────────────────────────────────────────
// MODEL 3: LBFGS Logistic Regression (Eğitim & Çıkış Dönüşümü)
// ─────────────────────────────────────────────────────
// Quasi-Newton sınıfından sınırlı bellek kullanan BFGS algoritmasıyla eğitilen Lojistik Regresyon sınıflandırıcısıdır.
var lbfgsPipeline = featurePipeline
    .Append(mlContext.MulticlassClassification.Trainers
        .LbfgsMaximumEntropy(
            labelColumnName: "Label",
            featureColumnName: "Features",
            l1Regularization: 0.01f,
            l2Regularization: 0.01f))
    .Append(mlContext.Transforms.Conversion
        .MapKeyToValue(inputColumnName: "PredictedLabel", outputColumnName: "PredictedLabel"));

// ─────────────────────────────────────────────────────
// MODEL KARŞILAŞTIRMASI (Yarışma Aşaması)
// ─────────────────────────────────────────────────────
Console.WriteLine("\n╔══════════════════════════════════════════════╗");
Console.WriteLine("║        MODEL KARŞILAŞTIRMASI                ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");

// Yarıştırılacak 3 modeli bir dizi içinde topluyoruz
var modeller = new (string Ad, IEstimator<ITransformer> Pipeline)[]
{
    ("SDCA Maximum Entropy", sdcaPipeline),
    ("Naive Bayes",          naiveBayesPipeline),
    ("LBFGS Logistic Reg.",  lbfgsPipeline),
};

string enIyiModelAdi = "";
double enIyiMikroDogruluk = 0;
ITransformer? enIyiModel = null;

// Modelleri sırayla eğitiyoruz ve test setiyle değerlendiriyoruz
foreach (var (ad, pipeline) in modeller)
{
    Console.WriteLine($"\n🔄 {ad} eğitiliyor...");
    
    // Modeli eğitim verisiyle eğit (Fit)
    var egitilmisModel = pipeline.Fit(split.TrainSet);
    
    // Test verisi üzerinde tahminler yap (Transform)
    var tahminler = egitilmisModel.Transform(split.TestSet);
    
    // Tahmin başarı metriklerini hesapla (Evaluate)
    var metrikler = mlContext.MulticlassClassification.Evaluate(tahminler,
        labelColumnName: "Label",
        predictedLabelColumnName: "PredictedLabel");

    // Konsola başarı sonuçlarını yazdır
    Console.WriteLine($"   ├─ Mikro Doğruluk : {metrikler.MicroAccuracy:P2}"); // Genel doğruluk (Toplam Doğru Tahmin / Toplam Kayıt)
    Console.WriteLine($"   ├─ Makro Doğruluk : {metrikler.MacroAccuracy:P2}"); // Sınıf bazlı doğrulukların ortalaması (Sınıf dengesizliğine duyarlı)
    Console.WriteLine($"   ├─ Log Kaybı      : {metrikler.LogLoss:F4}");       // Tahmin olasılığının hedeften uzaklığı (Düşük olması istenir)
    Console.WriteLine($"   └─ Log K. Azalma  : {metrikler.LogLossReduction:F4}");

    // En iyi modeli mikro doğruluğa göre şampiyon seç
    if (metrikler.MicroAccuracy > enIyiMikroDogruluk)
    {
        enIyiMikroDogruluk = metrikler.MicroAccuracy;
        enIyiModelAdi = ad;
        enIyiModel = egitilmisModel;
    }
}

Console.WriteLine($"\n🏆 En İyi Model: {enIyiModelAdi} (Mikro Doğruluk: {enIyiMikroDogruluk:P2})");
File.WriteAllText("dogruluk_sonuclari.txt", $"En İyi Model: {enIyiModelAdi} (Mikro Doğruluk: {enIyiMikroDogruluk:P2})\n");

// ─────────────────────────────────────────────────────
// 5-FOLD CROSS-VALIDATION (Aşırı Öğrenme / Ezber Testi)
// ─────────────────────────────────────────────────────
Console.WriteLine("\n╔══════════════════════════════════════════════╗");
Console.WriteLine("║        5-FOLD CROSS-VALIDATION              ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");
Console.WriteLine("⏳ SDCA modeli için 5-Fold CV uygulanıyor...\n");

// Tüm veri setini 5 eşit parçaya (fold) bölerek çapraz doğrulama yapıyoruz.
// Modelin genelleme yeteneğini ve varyansını test etmek için kritiktir.
var cvSonuclari = mlContext.MulticlassClassification.CrossValidate(
    data: data,
    estimator: sdcaPipeline,
    numberOfFolds: 5,
    labelColumnName: "Label",
    seed: 42);

// Her bir katın (fold) doğruluğunu ve ortalamasını hesaplama
double cvMikroOrtalama  = cvSonuclari.Average(r => r.Metrics.MicroAccuracy);
double cvMakroOrtalama  = cvSonuclari.Average(r => r.Metrics.MacroAccuracy);
// Standart sapma hesabı: Sonuçların ortalamadan ne kadar saptığını gösterir (Düşük varyans = Yüksek kararlılık)
double cvMikroStdDev    = Math.Sqrt(cvSonuclari.Select(r => Math.Pow(r.Metrics.MicroAccuracy - cvMikroOrtalama, 2)).Average());

for (int i = 0; i < cvSonuclari.Count; i++)
{
    var m = cvSonuclari[i].Metrics;
    Console.WriteLine($"   Fold {i + 1}: Mikro={m.MicroAccuracy:P2}  Makro={m.MacroAccuracy:P2}  LogLoss={m.LogLoss:F4}");
}

Console.WriteLine($"\n   📊 CV Mikro Doğruluk Ortalaması : {cvMikroOrtalama:P2}");
Console.WriteLine($"   📊 CV Makro Doğruluk Ortalaması : {cvMakroOrtalama:P2}");
Console.WriteLine($"   📊 Standart Sapma (Mikro)       : ±{cvMikroStdDev:P2}");

// Modelin varyans durumuna göre değerlendirme yapılması
if (cvMikroStdDev < 0.05)
    Console.WriteLine("   ✅ Model kararlı — düşük varyans");
else
    Console.WriteLine("   ⚠️  Yüksek varyans — daha fazla veri önerilir");

// ─────────────────────────────────────────────────────
// CONFUSION MATRIX (Karmaşıklık Matrisi / Hata Analizi)
// ─────────────────────────────────────────────────────
Console.WriteLine("\n╔══════════════════════════════════════════════╗");
Console.WriteLine("║        SINIF BAZLI PERFORMANS               ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");

// En iyi seçilen modelin test seti üzerindeki tahmin doğruluğunu detaylandırıyoruz
var sonTahmin = enIyiModel!.Transform(split.TestSet);
var sonMetrik = mlContext.MulticlassClassification.Evaluate(sonTahmin,
    labelColumnName: "Label",
    predictedLabelColumnName: "PredictedLabel");

var confusionMatrix = sonMetrik.ConfusionMatrix;
Console.WriteLine($"\n   Sınıf sayısı       : {confusionMatrix.NumberOfClasses}");
Console.WriteLine($"   Mikro Doğruluk     : {sonMetrik.MicroAccuracy:P2}");
Console.WriteLine($"   Makro Doğruluk     : {sonMetrik.MacroAccuracy:P2}");
Console.WriteLine($"   Log Kaybı          : {sonMetrik.LogLoss:F4}");
Console.WriteLine($"   Log Kaybı Azalması : {sonMetrik.LogLossReduction:F4}");
File.AppendAllText("dogruluk_sonuclari.txt", $"Makro Doğruluk: {sonMetrik.MacroAccuracy:P2}\nSon Mikro Doğruluk: {sonMetrik.MicroAccuracy:P2}\nLog Kaybı: {sonMetrik.LogLoss:F4}\nCV Mikro Ortalama: {cvMikroOrtalama:P2}\n");

// ─────────────────────────────────────────────────────
// EN İYİ MODELİ DISKE KAYDETME
// ─────────────────────────────────────────────────────
var outputDir = Path.Combine(AppContext.BaseDirectory, "ML");
Directory.CreateDirectory(outputDir);
var modelPath = Path.Combine(outputDir, "uzmanlik_model.zip");

// Eğitilen modeli ve veri şemasını diske zip formatında kaydeder
mlContext.Model.Save(enIyiModel, data.Schema, modelPath);
Console.WriteLine($"\n✅ En iyi model kaydedildi: {modelPath}");

// Canlı sistemin okuyabilmesi için modeli API projesinin içine kopyalar
var apiModelDir = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "src", "PoliklinikSistemi.API", "ML");
Directory.CreateDirectory(apiModelDir);
File.Copy(modelPath, Path.Combine(apiModelDir, "uzmanlik_model.zip"), overwrite: true);
Console.WriteLine($"✅ Model API projesine kopyalandı.");

// ─────────────────────────────────────────────────────
// PROD ÖNCESİ MANUEL TEST TAHMİNLERİ
// ─────────────────────────────────────────────────────
Console.WriteLine("\n╔══════════════════════════════════════════════╗");
Console.WriteLine("║        ÖRNEK TAHMİNLER                      ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");

// Hızlı tahmin üretebilmek için bir PredictionEngine oluşturuyoruz (Single prediction)
var predEngine = mlContext.Model.CreatePredictionEngine<SikayetGirdisi, UzmanlikTahmini>(enIyiModel);

// 24 farklı gerçekçi Türkçe test şikayetini ve beklenen poliklinik sınıflarını tanımlıyoruz
var testler = new (string Sikayet, string Beklenen)[]
{
    ("göğüs ağrısı nefes darlığı çarpıntı",     "Kardiyoloji"),
    ("kalbim sıkışıyor nefes alamıyorum",         "Kardiyoloji"),
    ("baş ağrısı baş dönmesi uyuşma",             "Nöroloji"),
    ("ellerim titriyor başım dönüyor",             "Nöroloji"),
    ("diz ağrısı eklem şişliği",                  "Ortopedi"),
    ("belim ağrıyor eğilemiyorum",                "Ortopedi"),
    ("cilt döküntüsü kaşıntı kızarıklık",         "Dermatoloji"),
    ("sivilce akne yüzümde var",                  "Dermatoloji"),
    ("ateş üşüme genel yorgunluk",                "Dahiliye"),
    ("öksürük ateş grip belirtileri",             "Dahiliye"),
    ("karın ağrısı bulantı kusma",                "Gastroenteroloji"),
    ("midem yanıyor reflü geğirme",               "Gastroenteroloji"),
    ("gözüm kızarıyor yaşarıyor",                 "Göz Hastalıkları"),
    ("görme keskinliği azaldı gözlük lazım",      "Göz Hastalıkları"),
    ("boğaz ağrısı yutkunamıyorum",               "KBB"),
    ("kulak ağrısı işitme kaybı",                 "KBB"),
    ("depresyon umutsuzluk motivasyon yok",       "Psikiyatri"),
    ("panik atak sürekli kaygı",                  "Psikiyatri"),
    ("idrar yaparken yanma ağrı",                 "Üroloji"),
    ("böbrek taşı yan ağrısı",                    "Üroloji"),
    ("şeker diyabet kontrolü insülin",            "Endokrinoloji"),
    ("tiroid büyümesi guatr şişlik",              "Endokrinoloji"),
    ("karın sağ alt ağrısı apandisit şüphesi",   "Genel Cerrahi"),
    ("kasık fıtığı şişlik ağrı",                 "Genel Cerrahi"),
};

Console.WriteLine();
int dogru = 0;

// Test tahminlerini yapıyor ve doğruluk oranlarını hesaplıyoruz
foreach (var (sikayet, beklenen) in testler)
{
    var tahmin = predEngine.Predict(new SikayetGirdisi { Sikayet = sikayet });
    var guven = tahmin.Score.Length > 0 ? tahmin.Score.Max() * 100 : 0;
    var dogruMu = tahmin.PredictedLabel == beklenen;
    if (dogruMu) dogru++;
    var ikon = dogruMu ? "✅" : "❌";
    Console.WriteLine($"   {ikon} '{sikayet}'");
    Console.WriteLine($"      → {tahmin.PredictedLabel} (%{guven:F0}) | Beklenen: {beklenen}\n");
}

Console.WriteLine($"\n🎯 Manuel Test Doğruluğu: {dogru}/{testler.Length} = %{(dogru * 100.0 / testler.Length):F0}");
Console.WriteLine("\n╔══════════════════════════════════════════════╗");
Console.WriteLine("║          EĞİTİM TAMAMLANDI 🎉               ║");
Console.WriteLine("╚══════════════════════════════════════════════╝");

// ─────────────────────────────────────────────────────
// VERİ MODEL TANIMLARI
// ─────────────────────────────────────────────────────
public class SikayetGirdisi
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
