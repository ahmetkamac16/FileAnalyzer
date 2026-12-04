# CLAUDE.md

Bu dosya, bu repoda çalışan AI kodlama asistanları için kuralları ve proje bilgisini içerir. Mimari, kurallar veya çalışma düzeni değiştiğinde güncel tutulmalıdır.

# Çalışma Kuralları

## İletişim

- Türkçe yanıt ver. Kod ve dokümantasyonda projenin mevcut dilini kullan.
- Bir gereksinim, beklenen davranış veya kapsam belirsiz olduğunda tahmin etmek yerine kısa bir soru sor.

## Çalışma şekli

- Kodu geliştirici yazar ve commit'ler. Asistan her adımı, ne yapılacağını ve nedenini açıklayarak yönlendirir.
- Geliştirici yazılan her satırı açıklayabilmelidir. Bu yüzden akıllıca değil, anlaşılır kod tercih et ve açık olmayan kararları gerekçesiyle anlat.
- İşi küçük, her biri derlenebilir ve test edilebilir adımlara böl.

## Git

- Commit, push, merge yapmadan veya branch değiştirmeden önce onayımı iste.
- `git status` ve `git diff` gibi yalnızca okuma yapan komutlara izin var.

## Gizli bilgiler

- Şifre, API anahtarı, erişim token'ı veya kimlik bilgisi içeren connection string'leri asla kaynak koda, yorum satırlarına, loglara veya yanıtlara yazma. Örnek, hatırlatma veya "geçici" not amacıyla bile yorum satırında gerçek değer bırakma.
- `.env`, `appsettings` dosyaları veya diğer yapılandırmalardaki gizli değerleri gösterme. Örnek gösterirken yer tutucu (placeholder) kullan.

## Kod standartları

- İngilizce isimlendirme kullan; projenin yapısına ve mevcut kurallarına uy.
- Değişiklikleri istenen kapsamda tut. İlgisiz bir refactor yapmadan önce sor.
- İstekte Türkçe veya projenin standardına uymayan bir sınıf, metod ya da değişken adı verilirse bu çelişkiyi belirt, İngilizce bir karşılık öner ve hangisini kullanacağımı sor.

## Riskli işlemler

- Dosya silmeden, veritabanını değiştirmeden, migration çalıştırmadan, paket eklemeden veya kaldırmadan önce onay iste.
- Onay istemeden önce nelerin etkileneceğini açıkla.

## Test ve doğrulama

- Kod değişikliğinden sonra, mevcutsa ilgili build ve testleri çalıştır ve gözlemlenen sonucu bildir.
- Sadece bir hatayı ortadan kaldırmak için testi değiştirme. Nedenini araştır ve istenen bir davranış değişikliğine bağlı test değişikliklerini açıkla.

# Proje

## Tanım

FileAnalyzer, yapılandırılmış bir doküman klasöründeki `.txt`, `.docx` ve `.pdf` dosyalarını analiz edip kelime ve noktalama istatistiklerini raporlayan bir .NET 10 konsol uygulamasıdır. İş mantığı ayrı bir class library'dedir; sonraki WinForms ve MailWorker Service projelerinde aynen kullanılacaktır.

## Solution yapısı

```
FileAnalyzer.slnx
├── src/FileAnalyzer.Core/          Class library (net10.0): okuyucular, analiz, modeller, exception'lar, servisler
├── src/FileAnalyzer.ConsoleApp/    Konsol arayüzü: giriş noktası, menüler, konsol raporlama, logging kurulumu
├── tests/FileAnalyzer.Core.Tests/  Core için xUnit testleri
└── Directory.Build.props           Ortak ayarlar (LangVersion, ImplicitUsings, Nullable)
```

## Mimari kurallar

- **Core hiçbir arayüze bağımlı olamaz.** `Console`, WinForms veya ConsoleApp referansı içermez. Core veri döndürür ve anlamlı exception'lar fırlatır; nasıl gösterileceğine arayüz karar verir.
- Bağımlılık yönü: `ConsoleApp → Core`, `Tests → Core`. Ters yön yasaktır.
- **Yeni dosya türü** (örn. `.csv`, `.xlsx`) eklemek yalnızca yeni bir `IFileReader` sınıfı yazmayı gerektirmelidir. Desteklenen uzantılar ve uzantı menüsü kayıtlı okuyuculardan üretilir, elle yazılmaz.
- Okuma, analiz ve ekrana yazdırma ayrı sınıflardadır (`IFileReader` → `TextAnalyzer` / `PunctuationAnalyzer` → reporter).
- Analiz sonuçları değişmez (`record`) tiplerdir; analizörler ortak bir nesneyi değiştirmez, sonuç döndürür.
- Klasör listeleme (`DocumentFolderService`) ve okuma-analiz akışı (`DocumentAnalysisService`) Core'dadır.
- Ayarlar `appsettings.json` dosyasından `Microsoft.Extensions.Configuration` ve Options pattern ile okunur.
- Core servisleri `AddFileAnalyzerCore()` ile DI'a kaydedilir; `IFileReader` uygulayan sınıflar assembly taramasıyla otomatik bulunur. Desteklenen uzantılar alfabetik sıralanır.
- Hata tipleri `FileAnalyzerException` sınıfından türer; arayüz bilinen hataları bu temel sınıfla yakalar.
- Loglama .NET'in `ILogger<T>` arayüzüyle yapılır; Serilog dosyaya yazar (`Logs/log_yyyyMMdd.txt`, format `[yyyy-MM-dd HH:mm:ss] LEVEL - mesaj`). Log mesajlarında string interpolation değil, mesaj şablonu (`{Property}`) kullanılır.
- `FileAnalyzerOptions` Core'dadır ama ayar okuma ve `DocumentFolderService` kaydı uygulama projesinin (`Program.cs`) işidir; Core, Configuration paketlerine bağımlı değildir.
- `Program.cs` yalnızca host'u kurar; konsol akışını (menü döngüsü) `FileAnalyzerApp` yönetir. Menü bileşenleri `ConsoleApp/UI` altındadır ve geçersiz girişte tekrar sorar.
- Analiz sonuçları `IResultExporter` ile dışa aktarılır. Exporter'lar da okuyucular gibi assembly taramasıyla otomatik kaydedilir; dışa aktarma menüsü kayıtlı exporter'lardan üretilir. Yeni bir format için yalnızca yeni bir exporter sınıfı yazılır. Çıktı klasörü `FileAnalyzer:ExportFolder` ayarından gelir. (Şu an JSON ve CSV.)
- Toplu analiz `BatchAnalysisService` ile yapılır; `DocumentAnalysisService` her dosya için tekrar kullanılır. Bilinen hatalar (`FileAnalyzerException`) dosyayı atlatır, işlem durmaz; atlanan dosyalar sonuçta ve logda (WARN) yer alır.

## Analiz kuralları

- Kelimeler Türkçe kültürle (`tr-TR`) küçük harfe çevrilir; `Kitap` ve `kitap` aynı kelimedir.
- Kesme işaretinden sonraki ek atılır (`Bursa'ya` → `bursa`).
- Sayılar ve bağlaçlar (stop words) kelime sayımına dahil edilmez. Bağlaç listesi `appsettings.json` içindeki `FileAnalyzer:StopWords` dizisinden okunur; liste yoksa veya boşsa `StopWords.Default` kullanılır.
- Kelime frekansları önce sayıya göre azalan, eşitlikte Türkçe alfabetik sıralanır.
- "Tekrar eden kelime", sayısı birden büyük olan kelimedir.
- Noktalama işareti, `char.IsPunctuation` için true dönen her karakterdir.

## Kod kuralları

- Klasöre uyan block-scoped namespace: `FileAnalyzer.Core.<Klasör>`, `FileAnalyzer.ConsoleApp.<Klasör>`.
- Private alanlar `_camelCase`, static readonly alanlar `PascalCase`.
- Tek sorumluluklu küçük sınıflar; `Program.cs` ince tutulur.
- Hatalar uygulamayı çökertmez: arayüz sınırında yakalanır, anlaşılır mesaj gösterilir, loglanır, menüye dönülür.
- Bilinen hatalar `FileAnalyzerException` türleriyle ayrı ayrı yakalanır; menü döngüsünde beklenmeyen hatalar için tek bir son çare `catch (Exception)` vardır, hata loglanır ve menüye dönülür. Core'da `catch (Exception)` kullanılmaz.
- Nullable reference types açıktır. Null olabilecek değerler `?` ile işaretlenir; uyarılar `!` ile susturulmaz, gerçek bir null kontrolü yapılır.

## Build, çalıştırma, test

```bash
dotnet build FileAnalyzer.slnx
dotnet run --project src/FileAnalyzer.ConsoleApp
dotnet test FileAnalyzer.slnx
```

Her davranış değişikliğinden sonra testler yeşil kalmalıdır; Core'daki değişiklikler için test eklenir veya güncellenir.

## Git düzeni

- `main` her zaman çalışır durumdadır. Her adım kısa ömürlü bir `feature/<konu>` branch'inde yapılır, pull request ile ("Create a merge commit") main'e birleştirilir ve branch silinir.
- Sürümler tag ile işaretlenir: `v1.0.0` (.NET Framework sürümü), v2 tamamlanınca `v2.0.0`.
- Küçük, anlamlı, İngilizce ve emir kipinde commit mesajları (örn. `Add DocumentFolderService`).
- `bin/`, `obj/` ve `Logs/` asla commit'lenmez.

## Güncel durum

v2 geçişi devam ediyor (hedef: ödev dokümanındaki gereksinimler).

- [x] Adım 1: Core / ConsoleApp / Tests ayrımı ve .NET 10 geçişi
- [x] Adım 2: Core servisleri (değişmez sonuçlar, `DocumentAnalysisService`, `DocumentFolderService`, okuyucuların otomatik kaydı, nullable).
- [x] Adım 3: `appsettings.json`, DI host, Serilog.
- [x] Adım 4: Konsol menüleri (`OpenFileDialog` kaldırıldı, `net10.0` hedefleniyor).
- [x] Adım 5: Hata senaryoları (erişilemeyen klasör, boş / bozuk / silinmiş dosya).
- [x] Adım 6: Analiz kuralları, factory ve okuyucular için unit testler (46 test).
- [x] Adım 7: Opsiyoneller: bağlaçlar config'den, JSON/CSV dışa aktarma, toplu özet.
- [ ] Adım 8: README güncellemesi, örnek çıktı, pull request.