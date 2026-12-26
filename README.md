# Reef Bloom

Unity 6 ve C# ile yazılmış, dokunmalı bir bulmaca oyunu. Yan yana duran aynı renkli mercanları toplayıp resifteki atıkları temizliyorsun. 16 seviye var.

![Reef Bloom ekran görüntüleri](docs/onizleme.png)

**Tarayıcıda oyna:** https://nazife-fdnl.github.io/reef-bloom/

## Nasıl oynanır?

- Yan yana en az 2 aynı renkli mercana dokun, grup toplanır.
- 5 veya 6'lı grup **akıntı** oluşturur: bütün satırı ya da sütunu temizler.
- 7 ve üzeri grup **baloncuk** oluşturur: çevresindeki 3x3 alanı temizler.
- Güçlendiriciler birbirini tetikler.
- Atıklar, yanlarında yapılan her patlatmada bir can kaybeder. Koyu atıkların 2 canı vardır.
- Hamlen bitmeden hedefleri tamamla.

## Çalıştırma

1. Unity Hub'dan **Unity 6.3 LTS** (veya daha yeni bir Unity 6 sürümü) kur.
2. Hub'da **Add > Add project from disk** ile bu klasörü aç.
3. Game penceresinde dikey bir çözünürlük seç (1080x1920).
4. **Play**'e bas. Sahne hazırlamak gerekmez, oyun kendini koddan kurar.

Dokunma çalışmazsa **Project Settings > Player > Active Input Handling** ayarını **Both** yap.

Testler: **Window > General > Test Runner > EditMode > Run All**.

Web sürümü için Unity menüsünden **Reef Bloom > Build Web**. Sonuç `Builds/Web` klasörüne yazılır, oyun dosyaları yayındaki sayfanın klasörüne (`docs/Build`) kopyalanır. (Unity'de Web desteği kurulu olmalı.)

## Mimari

| Katman | Klasör | Görevi |
| --- | --- | --- |
| Core | `Assets/Scripts/Core` | Oyun kuralları. Unity'ye hiç bağımlı değil (`noEngineReferences`). |
| Game | `Assets/Scripts/Game` | Görüntü, animasyon, dokunma, kayıt. |
| Tests | `Assets/Tests/EditMode` | Core için 22 NUnit testi. |

Bir hamlenin akışı:

`ItemView` (dokunma) → `GameController` → `GameSession.Tap` → `BoardEngine.Tap` → `MoveResult` → `BoardView.Play`

Kurallar hamleyi anında hesaplar, `BoardView` sonucu sonradan canlandırır. Bu yüzden kurallar animasyon beklemez ve sahne açmadan test edilebilir.

### Nesne yönelimli tasarım

- **Soyutlama ve çok biçimlilik:** Bütün taşlar `BoardItem` sınıfından türer. `BoardEngine`, dokunma ve patlama sırasında taşın türünü sormaz, `GetAffectedCells` ve `TakeHit` metotlarını çağırır.
- **Kalıtım:** `BoosterItem` güçlendiricilerin ortak davranışını taşır. `CurrentItem` ve `BubbleItem` yalnızca patlama alanını tanımlar (Template Method).
- **Kapsülleme:** Tahtayı yalnızca `BoardEngine` değiştirir. Taşlar ve arayüz `IReadOnlyBoard` görür.
- **Bağımlılığın tersine çevrilmesi:** Rastgelelik `IRandom` arkasındadır. Aynı tohum aynı tahtayı verir, testler tekrarlanabilir.
- **Factory:** Taşlar yalnızca `ItemFactory` içinde oluşturulur.
- **Observer:** `GameSession.MovePlayed` olayı kuralları ekrandan ayırır.

### Yeni içerik ekleme

- **Yeni seviye:** `Assets/Resources/Levels` klasörüne bir JSON dosyası ekle. `.` rastgele mercan, `1`-`9` o kadar canı olan atıktır.
- **Yeni güçlendirici:** `BoosterItem`'dan bir sınıf türet, `ItemFactory`'ye oluşma koşulunu, `SpriteLibrary`'ye görünümünü ekle. `BoardEngine` değişmez.

### Görsel ve ses

- Bütün çizimler (`Shapes`, `SpritePainter`) ve sesler (`SoundPlayer`) kodla üretilir, projede hazır görsel ya da ses dosyası yoktur.
- `ReefView` hedefler tamamlandıkça resifi büyütür.

### Performans ve erişilebilirlik

- Taş görselleri havuzdan alınır (object pooling), hamle başına nesne yaratılıp yok edilmez.
- Her rengin ayrı bir şekli var, oyun yalnızca renk ayırt etmeye dayanmaz.

## Yapay zeka kullanımı

Bu projenin kodu yapay zeka desteğiyle (Claude) hazırlandı.
