# Akıllı Liman ve Konteyner Takip Otomasyonu

C# / .NET 8 WinForms + DevExpress 24.1 ile geliştirilmiş, yerel yapay zeka (Ollama) destekli liman yönetim uygulaması.

## Çalıştırma (Visual Studio 2022)

1. `AkilliLiman.sln` dosyasını Visual Studio 2022 ile açın.
2. Başlangıç projesi: **AkilliLiman.UI** → F5.
3. İlk açılışta SQL Server'da `AkilliLimanDb` veritabanı otomatik oluşturulur ve örnek veri yüklenir.
   Bağlantı ayarı: `src/AkilliLiman.UI/appsettings.json` → `ConnectionStrings:LimanDb`.

Formların tamamı `.Designer.cs` dosyalarıyla gelir; VS Designer'da açılıp sürükle-bırak ile düzenlenebilir.

## Yapay zeka

Tüm modeller **yerel** çalışır (Ollama). Veriler bilgisayardan çıkmaz.

| Özellik | Model (appsettings.json) | Nerede |
|---|---|---|
| AI Ajan (araç çağırma / tool calling) | `Ollama:Model` = `qwen2.5:7b` | AI Operasyon Asistanı → Ajan Modu |
| Sohbet, vardiya raporu, uyarı kök-neden analizi | `Ollama:Model` | Asistan, Uyarılar, Ana Pano |
| Akıllı Kapı: konteyner no OCR + hasar tespiti | `Ollama:GorselModel` = `qwen2.5vl:7b` | Akıllı Kapı (Görüntü AI) |

Model yüklü değilse uygulama içindeki **Modeli İndir** penceresi ilerleme çubuğuyla indirir.
Alternatif olarak terminalden:

```powershell
ollama pull qwen2.5:7b
ollama pull qwen2.5vl:7b
```

Dil modeli gerektirmeyen akıllı özellikler (her zaman çalışır):

- **Tahmin modeli:** geçmiş veriden konteyner bekleme süresi ve gemi gecikme riski
- **Akıllı yerleşim motoru:** rehandle, ağırlık, gruplama ve IMDG / reefer kurallarıyla yığın önerisi
- **Anomali motoru:** sıcaklık sapması, aşırı ağırlık, yanlış alandaki tehlikeli madde, rıhtım çakışması, ETA/ETD aşımı vb.

## Proje yapısı

```
src/AkilliLiman.Core   Varlıklar, EF Core DbContext, örnek veri, servisler, yapay zeka (Ollama, Ajan, Görüntü AI)
src/AkilliLiman.UI     DevExpress formlar, modüller (Pano, Konteyner, Gemi, Saha, Uyarı, Asistan, Kapı, Tanımlar)
```
