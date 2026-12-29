# Oyun Tasarım Dokümanı (GDD) — Kod Adı: *StarBlast 16-Bit*

> **Sürüm:** 2.1  
> **Doküman durumu:** Geliştirme için tasarım taslağı  
> **Temel hedef:** Tek elle oynanan, kısa sürede öğrenilebilen; refleks, taktiksel kararlar ve tatmin edici zincirleme reaksiyonlar üzerine kurulu dikey arcade space shooter.

> **Tasarım notu:** Bu dokümandaki süreler, yüzdeler, skor eşikleri ve düşman dayanıklılıkları başlangıç dengeleme değerleridir. Oynanış prototipi ve cihaz testleri sırasında ölçülerek ayarlanmalıdır. Özellikle sınırsız kalıcı gelişim ile düşman zorluğunun birlikte dengelenmesi kritik önemdedir.

---

## 1. Genel Bakış ve Vizyon

* **Tür:** Dikey (Portrait) Arcade Space Shooter (Endless High-Score)
* **Platform:** Mobil (Android / iOS) — Tek elle oynanış odaklı
* **Motor ve Altyapı:** Unity (Universal 2D / URP), 9:16 dikey ekran (1080x1920 referans; piksel sanatı 360x640 referans, 32 PPU)
* **Görsel Stil:** 16-Bit Retro Pixel Art (SNES / Sega Genesis dönemi estetiği)
* **Gelir Modeli:** Tamamen ücretsiz, reklamsız ve mikro ödemesiz; saf oyun içi ilerleme ve tatmin odaklı
* **Oyun Yapısı:** Sonsuz hayatta kalma / yüksek skor odaklı ana mod; isteğe bağlı eşit başlangıç koşullu mücadele modu

### 1.1. Tasarım Sütunları (Core Pillars)

1. **Zahmetsiz Akış (Frictionless Flow):** Tek parmakla anında kavranan kontrol, sıfır bekleme süresi ve hızlı yeniden başlama.
2. **Yüksek Tatmin (Juicy Feedback):** Kesintisiz kombo tırmanışı, müzikal olarak yükselen patlamalar, ekranı temizleyen zincirleme reaksiyonlar ve dokunsal (haptic) geri bildirimler.
3. **Refleks ve Taktik Dengesi:** Parmağı kaldırınca devreye giren kısa süreli ağır çekim sayesinde kaotik anlarda nefes alma ve ustalaşma hissi.
4. **Anlamlı Gelişim:** Her maç sonunda ilerleme hissi; kalıcı gemi gelişimi ile maç içinde oluşturulan geçici silah kombinasyonlarının birbirini tamamlaması.
5. **Tekrar Oynanabilirlik:** Değişen sektörler, düşman dizilimleri, silah evrimleri, boss karşılaşmaları ve görevler sayesinde maçların birbirinden farklı hissettirmesi.

### 1.2. Oyunun Temel Vaatleri

* Oyuncu birkaç saniye içinde hareket etmeyi ve ateş etmeyi öğrenebilmelidir.
* İyi zamanlanmış hareketler, kıl payı kaçışlar ve zincirleme patlamalar ödüllendirilmelidir.
* Oyuncu yalnızca daha yüksek istatistikler kazanmakla kalmamalı; farklı silah kombinasyonları ve gemi uzmanlıkları deneyebilmelidir.
* Görsel efektler yoğunlaşsa bile düşmanlar, mermiler ve oyuncu gemisi her zaman ayırt edilebilir kalmalıdır.
* Kalıcı gelişim güçlü bir motivasyon sağlamalı, ancak yüksek skorun yalnızca grind süresine bağlı olmasına izin verilmemelidir.

---

## 2. Kontroller ve Temel Mekanikler

### 2.1. Göreceli Dokunmatik Hareket (1:1 Relative Drag)

* Oyuncu parmağını ekranın herhangi bir noktasına koyup kaydırdığında gemi, parmağın hareket vektörüyle (delta pozisyon) birebir ve gecikmesiz hareket eder.
* Gemi parmağın tam altına ışınlanmaz; böylece parmak gemiyi ve gelen mermileri kapatmaz.
* Yeni dokunuş geminin üstüne veya hemen yanına gelirse gemi 0.2 saniyede parmağın 2.5 birim önüne kayar. Uzağa dokunmak gemiyi oynatmaz.
* Gemi ekran sınırlarının dışına çıkamaz; kenarlarda güvenli pay (padding) bulunur.
* Hareket, farklı ekran boyutlarında aynı hissi verecek şekilde ekran çözünürlüğüne ve referans alana göre normalize edilir.

### 2.2. Otomatik Ateş Sistemi

* Parmak ekrana temas ettiği sürece gemi otomatik olarak ateş eder.
* Atış aralığı başlangıçta 0.2 sn'dir. Bu, 150 BPM'lik müzikte bir sekizlik notadır; Fever'da 0.1 sn ile onaltılığa iner. Atış hızı her hız seviyesinde müzikle aynı oranda artar (3.2), böylece silah hep ritimde kalır.
* Ekstra ateş tuşu bulunmaz; oyuncu tüm odağını kaçmaya, konum almaya ve güçlendirme toplamaya verir.
* Oyuncu parmağını kaldırdığında otomatik ateş durur ve Tactical Slow-Motion devreye girer. Ağır çekim bekleme süresindeyse yalnızca ateş durur.

### 2.3. Refleks Ağır Çekim (Tactical Slow-Motion)

* **Tetikleme:** Oyuncu oyun sırasında parmağını ekrandan kaldırdığında otomatik ateş durur ve zaman yavaşlar (`Time.timeScale = 0.25f`).
* **Süre ve sınır:** Tek kullanımda en fazla **1.5 saniye** sürer. Süre dolduğunda veya oyuncu ekrana tekrar dokunduğunda zaman yumuşak geçişle normal hızına (`1.0f`) döner.
* **Bekleme süresi (Cooldown):** Kullanım sonrasında yaklaşık **4 saniyede** dolar. Göstergesi geminin çevresinde veya HUD'ın alt köşesinde ince bir yay bar ile sunulur.
* **Görsel ve işitsel his:** Ağır çekimde arka plan hafifçe soğuk maviye kayar (vignette), sesler boğuklaşır (Low-Pass Filter) ve ekran kenarlarında retro scanline parlaması belirir.
* **Zaman hesabı:** Ağır çekimin 1.5 saniyelik süresi gerçek zamanla ölçülmelidir (`Time.unscaledDeltaTime`). Böylece `timeScale` değişimi kullanım süresini bozmaz.
* **Arayüz ve animasyonlar:** Cooldown, oyun duraklatıldığında ilerlemez; HUD animasyonları ve zaman göstergeleri gerektiğinde unscaled time kullanır.

### 2.4. Hasar Alma ve Can Sistemi

* Oyuncu düşman mermisi veya düşman gövdesiyle çarpıştığında **1 can** kaybeder.
* Hasar sonrasında oyuncuya kısa bir dokunulmazlık süresi verilir. Başlangıç dengeleme hedefi **0.8 saniyedir**; bu sırada gemi kontrollü biçimde yanıp söner.
* Başlangıç canı, maksimum can ve hasar sonrası dokunulmazlık süresi merkezi bir dengeleme ayarından değiştirilebilir olmalıdır. İlk prototip için başlangıç canı **3**, maksimum can **5** olarak denenebilir.
* Hasar almak aktif kombo zincirini sıfırlar ve hasarsız seri katkısını keser. MVP'de hasar Fever barını sıfırlamaz: mevcut doluluk korunur, yalnızca komboya bağlı ek dolum kaybolur. Bu karar oynanış testlerinde yeniden değerlendirilir.
* Can sıfıra ulaştığında maç sona erer ve Game Over ekranı açılır. Ölümden sonra ağır çekim tetiklenmez; yanlışlıkla yeniden başlatmayı önlemek için **0.5 saniye** (gerçek zaman) dokunuş kabul edilmez.

---

## 3. Oyun Döngüsü ve Tatmin (Juice) Sistemleri

### 3.1. Temel Döngü (Core Loop)

**Maç Modunu Seç → İsteğe Bağlı Maç Başı Desteği Seç → Düşman Dalgalarını Yok Et → Kombo ve Near Miss Yap → Güçlendirme Topla ve Silahını Evrilt → Fever / Zincirleme Patlama Anları Yaşa → Kredi ve Skor Kazan → Rekor / Görev İlerlemesi Sağla → Hangarda Geliş → Tekrar Oyna**

### 3.2. Dinamik Zorluk Ölçeklenmesi (Difficulty Director)

Oyun zorluğu tek bir değere veya yalnızca öldürülen düşman sayısına bağlı olmamalıdır. İyi oynayan oyuncunun daha fazla düşman öldürmesi, oyunun kontrolsüz biçimde zorlaşmasına ve başarının cezalandırılmasına neden olabilir.

* **Hayatta kalma süresi:** Zorluğun ana ilerleme girdisidir. Süre arttıkça dalga yoğunluğu, düşman türü çeşitliliği ve saldırı desenleri kademeli olarak gelişir. Dalga aralığı ve düşman hızı 120 saniyede üst sınırına ulaşır (ilk telefon testinde 180 saniye kolay geldi).
* **Skor eşikleri:** Yeni düşman varyasyonlarını, mini-boss ve boss karşılaşmalarını tetiklemek için kullanılır.
* **Oyuncu performansı:** Hasar almadan geçirilen süre, kombo istikrarı ve yok etme verimliliği zorluk ayarına sınırlı ve yumuşatılmış katkı sağlar.
* **Sınırlar:** Aynı anda ekranda bulunabilecek düşman ve düşman mermisi sayısı için üst sınır belirlenir. Zorluk artışı ani sıçramalar yerine yumuşak geçişlerle gerçekleşir.
* **Gemi gücüne uyum:** Kalıcı gemi seviyesi düşman dayanıklılığına sınırlı ölçüde yansıtılabilir. Bu ölçekleme oyuncunun gelişim hissini yok etmemeli; her yükseltme pratikte fark edilir kalmalıdır.
* **Hız kontrolü:** Düşman hızı ve dalga sıklığı kontrollü bir üst sınıra kadar büyür. Oyuncu gemisinin hareket hızı bu artıştan daha düşük oranda etkilenir veya sabit tutulur.

Zorluk ayarları `DifficultyProfile` / `DifficultyDirector` üzerinden merkezi olarak yönetilmelidir. Değerler maç sırasında aniden değişmemeli; kısa geçiş süreleriyle uygulanmalıdır.

#### Hız seviyeleri

Maç, hızlanmanın duyulduğu ve görüldüğü seviyelere bölünür. Seviye yalnızca hayatta kalma süresine bağlıdır:

| Seviye | Başlangıç | Müzik ve atış temposu | Arka plan hızı | Müzik katmanı |
| :--- | :--- | :--- | :--- | :--- |
| 0 | 0. sn | x1.00 | x1.0 | Sakin |
| 1 | 20. sn | x1.03 | x1.6 | Tam |
| 2 | 45. sn | x1.06 | x2.2 | Tam |
| 3 | 75. sn | x1.09 | x2.8 | Zirve |
| 4 | 105. sn | x1.12 | x3.4 | Zirve |

* Yeni seviye, süresi dolunca müziğin bir sonraki ölçü başında devreye girer. O anda `SPEED UP!` yazısı, geçiş sesi, titreşim ve arka planda kısa bir hız patlaması birlikte gelir.
* Fever sırasında arka plan ayrıca 1.5 kat hızlanır ve Fever müzik katmanı çalar.
* Hız seviyeleri düşman hızını ve dalga aralığını değiştirmez; onları yukarıdaki zorluk eğrisi yönetir.

### 3.3. Kombo ve Ses Tırmanışı

* Arka arkaya düşman yok ettikçe kombo sayacı artar (`x2`, `x3`, ... `x50+`).
* Başlangıç kombo zamanlayıcısı hedefi **2.5 saniyedir**. Bu süre içinde yeni bir düşman yok edilmezse kombo sıfırlanır. Zamanlayıcı oyun zamanıyla akar; böylece ağır çekim kombo süresini tüketmez.
* Patlama sesi anında çalar; üstüne binen kısa nota müziğin bir sonraki onaltılığına oturur (en fazla 0.1 sn sonra). Nota her zaman müziğin o ölçüdeki akorundan gelir ve kombo arttıkça akorun altı basamağında yükselir: her 3 öldürmede bir basamak, `x15`'te en üstte durur, böylece ses rahatsız edici tizliğe çıkmaz. Her öldürmede müzik çok kısa geri çekilir. Kombo kopunca başa döner. Patlamanın kendisi üç varyasyonludur ve perdesi yalnızca ±%6 oynar. Reaktörün sesi sabittir.
* Belirli eşiklerde ekranın üst kısmında piksel fontlu parlak metinler belirir:
  * `x10` — `GREAT!`
  * `x25` — `UNSTOPPABLE!`
  * `x50` — `COSMIC!`
  * `x75+` — `BEYOND LIMIT!` (isteğe bağlı ileri aşama)
* Kombo, skor kazanımını artırır. Kredi bonusu daha düşük tutulur; ekonomi kombo kasmaya aşırı bağımlı hale gelmemelidir.

### 3.4. Kombo Risk / Ödül Sistemi

Yüksek kombo, oyuncuyu daha fazla risk almaya teşvik etmeli; ancak tek bir hata bütün maçın değerini yok etmemelidir.

| Kombo eşiği | Önerilen ödül |
| :--- | :--- |
| `x10` | Skor kazancına +%5 bonus |
| `x20` | Skor kazancına +%10 bonus |
| `x30` | Skor kazancına +%15 bonus |
| `x50` | Özel `Cosmic` görsel/işitsel efekt ve zincir başına bir kez +2000 skor |
| `x75+` | Geçici üst seviye kombo efekti; ek bonusun üst sınırı korunur |

* Kombo çarpanlarının birbirine eklenerek kontrolsüz büyümesi engellenir; toplam skor bonusu için bir üst sınır bulunur.
* Hasar almak aktif komboyu sıfırlar.
* Kombo ödülleri skor odaklıdır. Kredi bonusları daha düşük oranlı ve sınırlı olmalıdır.
* Eşik bonusları toplanmaz; ulaşılan en yüksek basamak geçerlidir ve üst sınır +%15'tir. Eşiğe ulaştıran düşman da bonusu alır.
* MVP'de kombo krediyi artırmaz. Ekrandan kaçan düşman ödül vermez ama komboyu da bozmaz.
* Dokunulmazken emilen vuruş komboyu bozmaz. Ölümden sonra havadaki mermilerin öldürdüğü düşman sayılmaz.

### 3.5. Fever / Overdrive Modu

* Hasar almadan düşman yok etmek, Near Miss yapmak ve kombo zincirini korumak ekran kenarındaki **Fever Barı**nı doldurur.
* Bar düşman yok etme, kombo ve Near Miss ile dolar.
* **Başlangıç dolum değerleri:** Bar 100 puanda dolar. Her öldürme 2 puan, kombo `x10` ve üzerindeyse 3 puan verir. Her Near Miss 3 puan verir. Hatasız oynayan bir test botunda ilk Fever yaklaşık 20. saniyede, sonrakiler yaklaşık 25 saniyede bir gelir (Near Miss eklenmeden önce ölçüldü).
* Bar %100 olduğunda otomatik olarak **6 saniyelik Fever Modu** tetiklenir. Süre oyun zamanıyla akar.
* Fever başlangıcında:
  * Kısa bir `0.06 sn` hitstop ve kontrollü ekran sarsıntısı gerçekleşir.
  * Gemi geçici olarak dokunulmaz olur.
  * Atış hızı ikiye katlanır ve mermiler delici lazer/enerji görünümü alır.
  * Bu sürede kazanılan skor ve kredi **2 katına** çıkar.
  * Müzik daha enerjik katmana geçer.
* 2 kat çarpanı kombo bonusundan sonra uygulanır ve `x50` Cosmic bonusunu da kapsar. Fever'ı başlatan öldürme normal ödül verir.
* Fever aktifken bar yeniden dolmaz veya sonraki Fever için ayrı bir dolum biriktirmez; bu karar ilk dengeleme sürümünde sabit tutulur.
* Fever dokunulmazlığı görsel olarak net anlaşılmalı ve oyuncunun normal can sistemiyle karıştırılmamalıdır. Gemi camgöbeği bir enerji kalkanıyla çevrilir; hasar sonrası yanıp sönme bu sırada kapalıdır. Kalkan son 1.2 saniyede titreyerek korumanın bittiğini haber verir.

### 3.6. Zincirleme Patlama (Chain Reaction)

* Dalgalar arasında parlayan, kararsız enerji çekirdeği taşıyan **Reaktör / Bomba Düşmanları** ortaya çıkar.
* Reaktör vurulduğunda geniş bir şok dalgası yayar. Alan içindeki düşmanlar yok edilir veya türlerine göre yüksek hasar alır.
* Patlama başka bir reaktöre ulaşırsa o reaktör de tetiklenir ve domino etkisi oluşturur.
* Zincirleme patlama skor, kombo ve Fever ilerlemesine katkı sağlar. Tek bir patlamanın ödülü, kombo ve kredi ekonomisini bozmayacak şekilde sınırlandırılır.
* Patlama ek bonus vermez: her düşman yalnızca bir kez ve kendi normal ödülünü verir. Böylece tek bir zincirin ödülü ekrandaki düşman sayısıyla (en fazla 20) sınırlıdır.

#### Standart Reaktör kuralları (MVP)

* İki vuruşta patlar. Şok dalgası `0.4 sn` içinde 3 birim yarıçapa büyür ve düşmana, halka ona ulaştığı anda 5 hasar verir. Bu, mevcut bütün standart düşmanları yok eder; daha dayanıklı türler ağır hasarla kurtulur.
* Dalga oyuncu gemisine zarar vermez ve düşman mermilerini silmez. Ekranın üst kenarından henüz girmemiş düşmanları da etkilemez.
* Ekrandan çıkan Reaktör patlamaz.
* 28. saniyeden itibaren eskortlu tek Reaktör, 50. saniyeden itibaren birbirini tetikleyebilen üçlü dizilim gelebilir. Reaktör dalgaları, patlamanın dışında kalan Scout'larla biter; aksi halde erken temizlenen dalga kombo süresini aşan bir boşluk bırakır.

#### Reaktör varyasyonları

| Tür | Davranış | Oyuncuya sunduğu karar |
| :--- | :--- | :--- |
| **Standart Reaktör** | Vurulduğunda orta menzilli patlama oluşturur. | Uygun zamanda patlatıp çevresindeki grubu temizlemek. |
| **Büyük Reaktör** | Daha geniş alana etki eder; dayanıklılığı biraz daha yüksektir. | Daha fazla düşman birikmesini bekleyerek yüksek ödül elde etmek. |
| **Kritik Reaktör** | Çekirdeği kısa aralıklarla parlar; belirli süre içinde etkisizleştirilmezse kendiliğinden patlar. | Patlamadan önce vurmak veya patlamanın konumunu avantaja çevirmek. |

Kritik Reaktör'ün kendiliğinden patlaması oyuncuya haksız, kaçınılmaz hasar vermemelidir. Uyarı animasyonu ve patlama alanı önceden okunabilir olmalıdır.

### 3.7. Kıl Payı Kaçış (Near Miss)

Düşman mermisinin oyuncu gemisine çok yakın geçmesi, çarpışma olmadan gerçekleşen başarılı bir kaçış olarak algılanır.

* **Tespit:** Oyuncu gemisi ile düşman mermisi arasındaki mesafe belirlenen güvenli yakınlık eşiğinin altına indiğinde Near Miss tetiklenir.
* **Ödül:** Küçük skor bonusu ve Fever barına sınırlı katkı verilir.
* **Geri bildirim:** Kısa bir parıltı, ince bir ses efekti ve küçük `CLOSE CALL!` metni gösterilebilir.
* **Tekrarlanma kontrolü:** Aynı mermi tek geçişte birden fazla Near Miss ödülü veremez. Çok sık tetiklenmesini önlemek için kısa bir oyuncu bazlı bekleme süresi kullanılabilir.
* **Adalet:** Near Miss ödülü çarpışma alanıyla karıştırılmamalı; oyuncu gerçek hasar almadan kaçmış olmalıdır.
* **Ağır çekim etkileşimi:** Slow-motion sırasında tespit sistemi tutarlı çalışmalı; aynı mermi ağır çekimde uzun süre yakın kaldığı için tekrar tekrar ödül üretmemelidir.

#### Near Miss kuralları

Değerler başlangıç değerleridir; telefon testlerinde ayarlanır.

* Mermi, merkezi gemi merkezine `1.0` birimden fazla yaklaşıp vurmadan uzaklaştığında ödül verir. Yakınlaşma anında ödül yoktur, çünkü mermi hâlâ vurabilir.
* Ödül sabit 50 skor ve 3 Fever puanıdır. Kombo bonusu uygulanmaz; kombo artmaz ve süresi yenilenmez. Barı dolduran Near Miss Fever'ı başlatır.
* Her mermi en fazla bir kez ödül verir. Oyuncu bazlı bekleme süresi yoktur: iki mermiden kaçmak iki ödüldür.
* Mermi yakındayken gemi bir an bile dokunulmazsa (Fever veya hasar sonrası) o mermi ödül vermez; risk yoksa ödül de yoktur.
* Hızlı bir kaydırmayla merminin içinden geçmek kaçış sayılmaz ve ödül vermez.
* Yalnızca düşman mermileri sayılır, düşman gövdesi sayılmaz.
* Geminin çevresinde kısa bir parıltı çıkar, ince bir ses çalar ve mesaj alanında `CLOSE CALL!` yazar. Yazı, ekrandaki kombo veya `FEVER!` mesajının yerini almaz.

### 3.8. Dokunsal ve Görsel Geri Bildirimler

* **Haptic:** Normal öldürmede çok hafif titreşim; zincirleme patlama, Fever başlangıcı ve yeni hız seviyesinde orta şiddette darbe; hasar almada keskin çift titreşim. Şimdilik yalnızca Android 8 ve üstünde çalışır; daha eski Android sürümlerinde yalnızca hasar titreşir.
* **Vuruş geri bildirimi:** Hasar alan düşman `0.05 sn` boyunca bembeyaz parlar (white flash) ve çok hafif geriye seker.
* **Parçacık efektleri:** Düşmanlar patladığında renk paletine uygun pikselli enkaz kareleri saçılır. Düşen krediler gemiye doğru mıknatıs gibi çekilir.
* **Ekran sarsıntısı:** Sadece önemli olaylarda kullanılır. Sürekli sarsıntı, nişan ve kaçış okunabilirliğini bozmamalıdır.
* **Efekt yoğunluğu:** Fever, boss ve zincirleme patlama aynı anda gerçekleştiğinde efektler katmanlanır; oyuncu gemisi ve tehlikeli mermiler öncelikli görünürlükte kalır.

---

## 4. Düşman Tasarımı, Çevresel Nesneler ve Dalga Yapısı

Düşmanlar tek tek rastgele gelmek yerine belirli **Dalga Kalıpları (Formation Patterns)** halinde ortaya çıkar. Örnekler: V dizilimi, çapraz hat, ikili kıskaç, yatay sıra, merkezden açılan yay ve çevreleme.

### 4.1. Standart Düşman Türleri

| Düşman tipi | Hareket paterni | Dayanıklılık | Özel davranış / rol |
| :--- | :--- | :--- | :--- |
| **İzci (Scout)** | Hızlı, düz veya V diziliminde toplu iniş | Düşük (1–2 vuruş) | Kombo ve Fever barı doldurma kaynağı |
| **Avcı (Striker)** | Orta hız, sabit veya hafif kavisli rota | Orta (3–4 vuruş) | Temel denge düşmanı, standart loot bırakır |
| **Zikzakçı (Weaver)** | Sinüs dalgası çizerek sağa-sola süzülme | Düşük–Orta | Oyuncunun nişan ve hareket refleksini test eder |
| **Nişancı (Shooter)** | Ekranın üst üçte birinde kısa duraklama | Orta | Oyuncuya doğru yavaş ve okunabilir enerji mermisi atar |
| **Zırhlı (Tank)** | Çok yavaş, ağır ilerleyiş | Yüksek (8–10 vuruş) | Alanı daraltır; yok edildiğinde yüksek kredi ve güçlendirme bırakma ihtimali sunar |
| **Reaktör (Chain Bomb)** | Yavaş süzülme, nabız gibi parlayan çekirdek | Düşük | Alan patlaması ve zincirleme reaksiyon başlatır |
| **Filo Lideri (Mini-Boss)** | Ekran üstünde yatay devriye veya belirlenmiş rota | Çok yüksek | Belirli skor / süre aralıklarında gelir; farklı mermi desenleri kullanır |

#### Nişancı atış kuralları

* Üst üçte birlik alanın ortasında `1.8 sn` durur, bu sürede iki mermi atar ve yoluna devam eder. Beklerken namlusu parlar; atış önceden okunur.
* Mermi, atış anındaki oyuncu konumuna düz gider ve hedefi takip etmez. Hızı (5 birim/sn) zorlukla artmaz.
* Ekranda en fazla 12 düşman mermisi bulunur; sınır dolunca atış atlanır.
* Mermi yuvarlak ve pembedir; oyuncunun altın renkli mermisinden ayrılır ve patlamaların üstünde çizilir.
* Dokunulmaz gemiye çarpan mermi can götürmez ama yok olur.
* Nişancı 22. saniyeden itibaren tek, 45. saniyeden itibaren ikili gelebilir.

#### Başlangıç skor ve kredi değerleri

Kombo, Fever ve diğer bonuslar uygulanmadan önceki taban değerlerdir; oynanış testlerinde ayarlanır.

| Düşman | Skor | Kredi |
| :--- | :--- | :--- |
| Scout | 100 | 1 |
| Weaver | 150 | 2 |
| Striker | 200 | 2 |
| Shooter | 300 | 3 |
| Reaktör | 250 | 3 |
| Tank | 600 | 8 |
| Mini-Boss | 5000 | 50 |

### 4.2. Boss Karşılaşmaları

Mini-Boss'lar standart düşmanlardan daha büyük ve dayanıklı olmanın ötesinde, ayrı saldırı desenleri ve aşamaları bulunan özel karşılaşmalar sunmalıdır.

* Her boss'un kendine ait görsel tasarımı, can göstergesi, saldırı seti, giriş animasyonu ve yenilme animasyonu bulunur.
* Boss saldırıları önceden okunabilir uyarılarla sunulur. Oyuncu, tek elle kontrol ve ağır çekim mekaniğini kullanarak saldırılara karşılık verebilmelidir.
* Boss'un canı azaldıkça saldırı düzeni değişebilir; ancak mermi yoğunluğu cihaz performansı ve oyuncu okunabilirliği sınırları içinde kalmalıdır.
* Boss yenildiğinde yüksek miktarda kredi, skor ve belirlenmiş ödül düşürür. Ödül, oyuncunun o maçtaki gelişimini anlamlı biçimde desteklemelidir.
* Boss savaşları sırasında oyun müziği özel bir katmana geçebilir.

#### İlk boss örneği: THE DESTROYER

1. **Aşama 1 — Baskı:** Düzenli aralıklarla oyuncuya yönelen enerji mermileri gönderir.
2. **Aşama 2 — Alan Kontrolü:** Ekranın belirli bölgelerini sırayla hedefleyen lazer saldırıları kullanır. Saldırı bölgeleri önceden işaretlenir.
3. **Aşama 3 — Kritik Durum:** Canı azaldığında saldırı sıklığı artar ve daha karmaşık mermi desenleri kullanır.

Bu boss ilk karşılaşma için öğretici nitelikte olmalı; oyuncuya ağır çekim ve konum almanın önemini göstermelidir.

### 4.3. Çevresel Nesneler ve Uzay Tehlikeleri

Uzay arka planı yalnızca dekor olarak kalmamalı; belirli aralıklarla oyuncunun etkileşime girebildiği nesneler sunmalıdır.

| Nesne | Davranış | Etkileşim / Ödül |
| :--- | :--- | :--- |
| **Asteroid** | Ekranda belirlenmiş bir rotada ilerler. | Vurulduğunda küçük parçalara ayrılabilir; parçalar görsel tehlike oluşturabilir. |
| **Enerji Kristali** | Kısa süreliğine ekranda belirir. | Toplandığında Fever barına katkı sağlar. |
| **Patlayıcı Meteor** | Çekirdeği parlayarak yaklaşır. | Yok edildiğinde çevresindeki düşmanlara hasar verir. |
| **Kara Delik** | Belirli süreliğine alan etkisi oluşturur. | Yakındaki düşmanları merkezine çekerek oyuncuya zincirleme patlama fırsatı yaratır. |

* Çevresel nesneler aynı anda çok sık üretilmemelidir.
* Tehlikeli nesnelerin hareketi ve etki alanı önceden okunabilir olmalıdır.
* Kara Delik oyuncu gemisini kontrolsüz biçimde çekmemelidir. İlk sürümde yalnızca düşmanları etkiler; oyuncuyu etkileyen varyasyon daha sonra değerlendirilebilir.
* Çevresel nesneler ile düşman mermilerinin renk ve şekilleri birbirinden kolayca ayırt edilmelidir.

### 4.4. Dalga Yönetimi

* Düşman dalgaları `WavePatternSO` verileriyle tanımlanır.
* Her dalga kalıbı spawn noktalarını, düşman türlerini, giriş zamanlarını, hareket rotalarını ve dalga içi gecikmeleri içerir.
* Aynı kalıp art arda sürekli tekrarlanmamalıdır. Rastgelelik, adil ve okunabilir desenler arasından seçim yapacak şekilde sınırlandırılır.
* Maçın ilk saniyelerinde en az dört kalıp açıktır; oyun tekdüze başlamaz.
* Sağ yarıda doğan Weaver sinüsün ters yönüyle başlar; ikili dizilimler ortaya doğru kapanır.
* İki dalga arasındaki boşluk kombo süresinden (2.5 saniye) kısa tutulur; aksi halde kombo oyuncunun hatası olmadan düşer.
* Belirli süre veya skor eşiklerinde mini-boss / boss karşılaşmaları başlatılır.
* Sektör geçişlerinde dalga kalıpları ve düşman kombinasyonları değişir.

---

## 5. Oyun İçi Güçlendirmeler ve Silah Evrimi (In-Run Power-Ups)

Güçlendirmeler maç sırasında düşmanlardan veya çevresel nesnelerden belirli olasılıklarla düşer. Bu geliştirmeler **maç süresince geçerlidir**; maç sona erdiğinde sıfırlanır. Böylece kalıcı gemi gelişimiyle karışmaz.

### 5.1. Temel Power-Up'lar

* **Hızlı Ateş (Rapid Fire — Sarı):** 6 saniye boyunca atış aralığını yarıya indirir.
* **3'lü / Yelpaze Atış (Spread Shot — Mavi):** 6 saniye boyunca açılı 3 mermi fırlatır.
* **Enerji Kalkanı (Shield — Turkuaz):** Bir sonraki düşman çarpışmasını veya mermisini hasar almadan emer.
* **Tamir Kiti (Health — Yeşil):** Eksik canı 1 birim yeniler. Can doluysa belirlenmiş miktarda ekstra kredi ve skor verir.
* **Kredi Mıknatısı (Magnet — Mor):** 8 saniye boyunca ekrandaki kredileri gemiye çeker.
* **Plazma Çekirdeği (Plasma Core — Pembe):** Silah evrimi tariflerinde kullanılan nadir bir maç içi güçlendirmedir.

### 5.2. Güçlendirme Birikimi ve Sinerji Kuralları

* Farklı türde güçlendirmeler aynı anda aktif olabilir. Örneğin Rapid Fire ve Spread Shot birlikte kullanılabilir.
* Aynı güçlendirme tekrar alındığında etkisi sınırsız biçimde katlanmaz. Varsayılan davranış, aktif sürenin belirli bir üst sınıra kadar yenilenmesidir.
* Kalkan gibi tek kullanımlık güçlendirmeler üst üste biriktirilecekse maksimum yük sayısı belirlenir. İlk deneme için aynı anda en fazla 2 kalkan yükü önerilir.
* Mıknatısın etkisi kredi ve belirlenmiş toplanabilir güçlendirmelerle sınırlıdır; tehlikeli nesneleri veya düşman mermilerini çekmez.
* Güçlendirme düşme oranları düşman türüne göre ayarlanır. Güçlü düşmanların ödülleri daha yüksek olabilir, ancak garanti düşüşler oyunun ekonomisini bozmayacak şekilde sınırlanır.

### 5.3. Silah Evrimi (Weapon Evolution)

Weapon Evolution, maç içinde toplanan güçlendirmelerin belirli kombinasyonlara ulaşmasıyla geçici olarak daha güçlü ve görsel olarak farklı bir silaha dönüşmesini sağlar.

* Evrimler kalıcı gemi istatistiklerini değiştirmez; yalnızca mevcut maç için geçerlidir.
* Evrim tarifleri `WeaponEvolutionDataSO` dosyalarında tanımlanır. Yeni tarif eklemek için temel silah kodunun değiştirilmesi gerekmez.
* Bir evrim tetiklendiğinde kısa bir dönüşüm animasyonu, özel ses ve HUD bildirimi gösterilir.
* Evrim etkisinin süresi ve hasar çarpanı sınırlandırılır. Ekranı tamamen kaplayan efektlerden kaçınılır.

#### Örnek evrim: PLASMA STORM

**Gerekli bileşenler:** Rapid Fire + Spread Shot + Plasma Core.

**Etkisi:** Belirli süre boyunca üçlü atış plazma mermilerine dönüşür; mermiler sınırlı delme etkisine sahip olur ve düşmanlara çarptığında küçük enerji patlaması oluşturur.

#### İleride eklenebilecek evrim örnekleri

| Evrim | Tarif fikri | Oynanış etkisi |
| :--- | :--- | :--- |
| **Nova Beam** | Rapid Fire + Plasma Core | Daha dar ama güçlü enerji ışını |
| **Starburst** | Spread Shot + Plasma Core | Geniş açılı enerji patlamaları |
| **Singularity Shot** | Plasma Core + belirli sayıda Reaktör tetikleme | Vuruş noktasında kısa süreli düşman çekimi |

İlk sürümde tek bir evrim (Plasma Storm) uygulanarak sistem doğrulanmalı; diğer tarifler sonraki içerik güncellemelerine bırakılmalıdır.

---

## 6. Ekonomi, Hangar ve Kalıcı İlerleme Sistemi

Oyun içinde gerçek para bulunmaz. Düşmanlardan, boss'lardan, görevlerden ve başarımlardan elde edilen **Yıldız Kredisi (Star Credits)** ile gemi geliştirmeleri ve kozmetik içerikler açılır.

### 6.1. Sınırsız Uçak Seviye Sistemi (Ship Leveling)

* Oyuncunun aktif uçağı seviye atladıkça küçük ama hissedilir kalıcı artışlar kazanır. Seviye üst sınırı bulunmaz.
* **Hasar ve atış hızı:** Her seviyede kademeli artış uygulanır. Büyüme doğrusal olarak sınırsız güç üretmemeli; logaritmik veya azalan getirili (diminishing returns) formül kullanılmalıdır.
* **Skor ve kredi çarpanı:** Her 5 seviyede bir ek bonus verilebilir. Toplam bonusun üst sınırı veya azalan getiri eğrisi bulunmalıdır.
* **Görsel evrim:** Her 10 seviyede bir mermi efektleri ve motor izi renk / parıltı kademesi değişir (Sarı → Turkuaz → Mor → Alev Turuncusu → Neon Beyaz). Son kademeden sonra alternatif animasyon veya yoğunluk seviyesi kullanılabilir.
* **Maliyet eğrisi:** Seviye maliyeti kontrollü artar. İlk aşamalarda oyuncu her 1–2 maç sonunda en az bir anlamlı yükseltme yapabilmelidir; ilerleyen seviyelerde hedef süre uzayabilir.
* **Denge ilkesi:** Oyuncunun seviyesi yükselse bile eski düşmanlar yalnızca can havuzu büyütülerek etkisiz hale getirilmemelidir. Düşman davranışı ve dalga çeşitliliği de ilerlemelidir.

### 6.2. Seviye Kilometre Taşları ve Uzmanlık Seçimleri

Her **5 seviyede bir** oyuncuya üç uzmanlık seçeneğinden birini seçme fırsatı verilir. Seçim, oyuncunun gemisini belirli bir oyun tarzına yönlendirir.

| Uzmanlık | Önerilen etki | Oyun tarzı |
| :--- | :--- | :--- |
| **Overcharge** | Mermi hasarına küçük, kalıcı artış | Yüksek hasar odağı |
| **Rapid Core** | Atış hızına küçük, kalıcı artış | Sürekli ateş ve kombo odağı |
| **Quantum Shield** | Kalkan / savunma verimliliğine artış | Daha güvenli hayatta kalma |

* Her kilometre taşında seçim ekranı açılır; normal seviyelerde seçim ekranı gösterilmez.
* Aynı uzmanlık tekrar seçilebilir, ancak her ek seviye azalan getiriyle çalışmalıdır.
* Uzmanlıkların toplam gücü test edilerek birbirine yakın tutulur. Hiçbir seçim her durumda açık ara en iyi seçenek olmamalıdır.
* Seçim ekranı maç sırasında değil, maç sonrasında Hangar'da gösterilir. Böylece oyun akışı kesilmez.

### 6.3. Uçak Skinleri ve Pasif Özellikler

Marketten oyun içi krediyle açılan her gemi farklı bir pixel art tasarımına ve oynanışı değiştiren benzersiz bir pasif yeteneğe sahiptir.

| Uçak adı | Görsel kimlik | Pasif özellik |
| :--- | :--- | :--- |
| **Vanguard-01** | Klasik mavi-beyaz retro savaşçı | Dengeli başlangıç gemisi (+%10 kombo süresi) |
| **Volt Viper** | İnce, sarı-turuncu hızlı tasarım | Ağır çekim bekleme süresi %25 daha kısa |
| **Nova Tank** | Geniş kanatlı, mor-gri ağır kruvazör | Maça +1 maksimum can ile başlar |
| **Prism Striker** | Neon cyan fütüristik keskin gövde | Power-up düşme şansı ve süresi %20 artar |
| **Magnetar** | Altın-kırmızı koleksiyoncu gemisi | Sürekli pasif kredi çekim alanı ve +%15 fazla kredi |

* Pasif özellikler birbiriyle ve maç başı desteklerle çakıştığında net öncelik kuralları uygulanır.
* Gemi seçimleri yalnızca görünüşten ibaret olmamalı; ancak hiçbir gemi diğerlerinin tüm kullanım alanlarını geçersiz kılmamalıdır.
* Kozmetik skinler ile oynanış pasifleri arayüzde açıkça belirtilmelidir.

### 6.4. Maç Başı Destekler (Pre-Run Boosters)

Oyuna başlamadan önce tek seferlik kredi harcanarak seçilebilen üç opsiyonel destek:

1. **Başlangıç Kalkanı:** Maça aktif bir enerji kalkanıyla başlar.
2. **Hiper Başlangıç (Head Start):** İlk 5 saniye dokunulmazlık ve güçlendirilmiş atış sağlar. Fever modunun tamamını taklit etmek yerine kontrollü bir başlangıç avantajı sunar.
3. **Çifte Kredi:** O maç boyunca toplanan kredileri 2 katına çıkarır.

* İlk sürümde maç başına yalnızca bir destek seçilebilir.
* Desteklerin maliyeti ve kazanç etkisi, oyuncunun normal ilerlemesini zorunlu kılacak kadar yüksek olmamalıdır.
* Challenge Mode'da destekler kapalıdır veya skor tablosu ayrı tutulur.

### 6.5. Günlük Görevler ve Başarımlar

Uzun vadeli hedefler oyuncuya düzenli oynama nedeni sunar. Bu sistem zorlayıcı bir günlük zorunluluğa dönüşmemelidir.

#### Günlük görev örnekleri

* 500 düşman yok et.
* Bir maçta x25 kombo yap.
* 3 kez Fever moduna gir.
* Reaktör zincirlemeleriyle toplam 30 düşman yok et.
* Hasar almadan 60 saniye hayatta kal.
* Bir boss'u yen.

#### Başarım örnekleri

* İlk 1.000 skoru elde et.
* x50 kombo yap.
* Bir boss'u hasar almadan yen.
* Tüm başlangıç gemilerini aç.
* Bir maçta belirli miktarda kredi topla.
* Tek bir zincirleme patlamada belirli sayıda düşman yok et.

* Günlük görev ödülleri kredi ve kozmetik açılımlar için ilerleme puanı olabilir.
* Başarımlar tek seferliktir; bazıları özel gemi skinleri, motor izleri veya patlama efektleri açabilir.
* Günlük görevi kaçırmak oyuncuyu cezalandırmamalı; seri giriş (streak) zorunluluğu bulunmamalıdır.
* Çevrimdışı kullanım destekleniyorsa görev yenilenmesi yerel takvim üzerinden çalışabilir. Çevrimiçi liderlik tablosu ve senkronizasyon ayrı bir teknik kapsam olarak ele alınmalıdır.

### 6.6. Oyun Modları

#### Classic Mode

* Kalıcı gemi seviyesi, gemi pasifleri ve maç başı destekler geçerlidir.
* Amaç mümkün olan en yüksek skora ulaşmak ve uzun vadeli gelişim sağlamaktır.
* Kişisel rekorlar bu mod için ayrı kaydedilir.

#### Challenge Mode

* Tüm oyuncular eşit başlangıç gücüyle başlar; kalıcı hasar ve atış hızı yükseltmeleri skor hesabında devre dışı bırakılır.
* Maç başı destekler kapalıdır.
* Zorluk ve dalga düzeni belirlenmiş ortak kurallarla çalışır.
* Amaç oyuncu becerisine dayalı, karşılaştırılabilir skor elde etmektir.
* İleride çevrimiçi liderlik tablosu eklenirse Classic ve Challenge skorları ayrı tutulmalıdır.

Challenge Mode ilk sürüm için zorunlu değildir; temel oyun döngüsü tamamlandıktan sonra eklenebilir.

---

## 7. Sektör ve Biyom Sistemi

Sonsuz modda belirli süre veya skor eşiklerinde yeni sektörlere geçilir. Sektör geçişleri yalnızca arka plan değişikliği olmamalı; düşman kombinasyonları, dalga kalıpları veya çevresel davranışlarda küçük farklılıklar getirmelidir.

| Sektör | Görsel tema | Oynanış özelliği / odak |
| :--- | :--- | :--- |
| **Solar Frontier** | Turuncu yıldızlar, asteroid kuşakları | Temel düşmanlar ve öğretici dalga kalıpları |
| **Nebula Rift** | Mor ve mavi bulutsular | Görsel atmosfer değişimi; arka plan efektleri mermileri örtmemelidir |
| **Frozen Sector** | Buz mavisi gezegenler ve kristaller | Daha hızlı hareket eden düşman kombinasyonları |
| **Void Sector** | Karanlık uzay, neon detaylar | Daha yoğun ama okunabilir saldırı desenleri |
| **Quantum Core** | Beyaz ve mor enerji yapıları | Gelişmiş düşmanlar, Reaktör varyasyonları ve boss karşılaşmaları |

* Sektörler belirli skor veya hayatta kalma süresi eşiklerinde değişir.
* Geçiş sırasında kısa bir isim kartı ve arka plan geçiş efekti gösterilir; oyuncunun kontrolü gereksiz yere uzun süre kilitlenmez.
* Sektörlere ait özel mekanikler ilk sürümde sınırlı tutulur. Önce her sektör için farklı dalga ve düşman kombinasyonları oluşturulur.
* Çevresel tehlikeler adil uyarılara sahip olmalı ve oyuncunun ekranı görmesini engellememelidir.

---

## 8. Görsel ve İşitsel Tasarım (Art & Audio)

### 8.1. Görsel Dil ve Renk Paleti

* **Referans estetik:** 16-bit yüksek kontrastlı retro uzay pixel art; zifiri siyah yerine derin gece laciverti zemin (`#0A0D24`), morumsu nebula kuşakları, dithering geçişli sıcak (turuncu-sarı) ve soğuk (elektrik mavisi-mor) gezegenler ile çok renkli minik yıldızlar.
* **4 katmanlı parallax arka plan:**
  1. *En arka katman:* Sabit koyu uzay zemini ve yavaş akan uzak yıldızlar.
  2. *Orta katman:* Düşük parlaklıkta (opacity düşürülmüş) yavaş kayan nebula bulutları.
  3. *Ön-arka katman:* Arada bir ekrandan süzülen büyük gezegenler.
  4. *Hız çizgileri:* Maç başında görünmez; arka plan hızlandıkça belirginleşen ince çizgiler. Gemi, düşman ve mermilerin arkasında kalır.
  * Katmanlar aşağı doğru farklı hızlarda kayar ve oyun zamanını kullanır; ağır çekimde arka plan da yavaşlar.
  * Arka plan canlıdır: yıldızlar yanıp söner, gezegenler kendi ekseninde döner ve seyrek olarak kayan yıldız geçer. Akış sakin başlar ve her hız seviyesinde belirgin biçimde hızlanır (3.2); okunabilirlik kuralı en yüksek hızda da geçerlidir.
* **Sektör görselleri:** Her sektörün renk kimliği farklı olmalı; oyuncu gemisi, düşmanlar ve mermiler her arka plandan ayrışmalıdır.
* **Okunabilirlik kuralı:** Arka plandaki gezegen ve nebulaların doygunluğu / parlaklığı yaklaşık %30–40 kısılır. Ön plandaki gemi, düşman ve özellikle parlak mermiler anında seçilebilmelidir.
* **Piksel tutarlılığı:** Sprite'lar `Filter Mode: Point (no filter)` ve uygun sıkıştırmasız / kayıpsız içe aktarma ayarlarıyla net görünür. Unity Pixel Perfect Camera kullanılır. Gemiler 34-50 piksel genişliğindedir; motor alevi 4 karelik döngüyle (kare başına 0.05 sn) canlanır, oyuncu gemisi yana giderken yatar. Referans çözünürlük 360x640, birim başına 32 pikseldir; bu genişlik 720, 1080 ve 1440 piksellik ekranlara tam bölündüğü için oyun alanı bu ekranlarda aynı genişlikte kalır.
* **Efekt bütçesi:** Aynı anda çok sayıda patlama, mermi ve parçacık oluştuğunda mobil cihazlarda performans korunur. Görsel efektler oynanabilirliği engellememelidir.

### 8.2. Ses ve Müzik Tasarımı

* **Müzik:** Hava savaşı enerjisi: önde distorsiyonlu gitar ve rock davulu, üstünde 16-bit renkli synth melodisi. Salt chiptune kullanılmaz; eski bir atari makinesi gibi duyulur. Aynı parçanın aynı uzunlukta dört katmanı (sakin, tam, zirve, Fever) maç boyunca eşzamanlı çalar; hız seviyesi ve Fever yalnızca hangisinin duyulduğunu değiştirir, geçiş vuruş başında olur. Tempo her hız seviyesinde artar (3.2). Ağır çekimde filtre ile boğulur ve perdesi düşer; duraklatmada durur; ölümde yavaşlayarak söner.
* **Müzikle senkron:** Atış sesleri ve kombo notaları müziğin onaltılık ızgarasına, Fever sesi vuruş başına, hız seviyesi sesi ölçü başına oturur. Sesler parçanın akorlarını da izler: silah her atışta o anki akordan bir nota çalar, Fever'da hızlı bir arpeje döner; kombo notası, Fever ve hız seviyesi sesleri de aynı akora uyar. Akor tablosu `Harmony` sınıfındadır ve müzikle birlikte değişir. Öldürmede müzik hafifçe, Fever başlangıcı, Reaktör dalgası ve hasarda belirgin biçimde kısılır.
* **Müzik kaynağı:** CC BY 4.0 lisanslı "Hot Rod Hot" (Fred Patry), `Tools/build_music.py` ile 150 BPM'e getirilir ve katmanlara ayrılır; davul, bas ve synth eklenir. Kaynaklar `Assets/Audio/CREDITS.md` dosyasındadır. Lisans, eser sahibinin adının oyuncuya gösterilmesini ister: herkese açık ilk sürümden önce oyunda bir künye ekranı bulunmalıdır.
* **Sektör müzikleri:** Her sektör için tamamen farklı parça üretmek zorunlu değildir. İlk aşamada ana parçanın varyasyonları ve geçiş katmanları kullanılabilir.
* **Boss müziği:** Boss karşılaşmalarında ayrı bir müzik katmanı veya özel parça devreye girer.
* **Ses efektleri (SFX):** Retro ama ağır: gövdeli, baslı ve kuyruklu. Atış sesi, üstüne komboyla yükselen nota binen patlama sesleri, kredi toplama tınısı, güçlendirme alma jingle'ı, Near Miss uyarısı, silah evrimi ve ağır çekime giriş-çıkış sesleri.
* **Ses dengesi:** Aynı sesin çok sık tekrarlanması rahatsız edici olmamalıdır. Pitch ve ses seviyesi için üst-alt sınırlar belirlenir. Sürekli çalan atış sesi en kısık sestir; patlamaların ve müziğin arkasında bir ritim dokusu olarak kalır.
* **MVP sesleri:** Atış, Fever atışı, 3 patlama varyasyonu, Reaktör dalgası, hasar, Fever başlangıcı, ağır çekime giriş-çıkış ve Game Over. Hepsi `Tools/generate_sfx.py` ile üretilir; ses ayarları MVP'de yoktur. MVP sonrasında Near Miss sesi, kombo notası ve hız seviyesi sesi eklendi.

### 8.3. Erişilebilirlik ve Konfor

* Titreşim açılıp kapatılabilir.
* Ekran sarsıntısı kapatılabilir veya azaltılabilir.
* Parlama / beyaz flaş efektleri için azaltılmış efekt seçeneği sunulur.
* Müzik ve ses efektleri ayrı ses seviyeleriyle kontrol edilir.
* Tehlikeli mermi, toplanabilir nesne ve düşmanlar yalnızca renkle değil şekil / ikon / animasyonla da ayırt edilir.
* HUD metinleri farklı ekran boyutlarında okunabilir kalır; güvenli alan (safe area) desteklenir.

---

## 9. Kullanıcı Arayüzü (UI) ve Ekran Akışı

Arayüz minimalist, tek elle ulaşılabilir ve yalnızca gerekli bilgileri gösterecek şekilde tasarlanır.

### 9.1. Ana Menü

* Arka planda canlı akan uzay sahnesi ve ortada bekleyen oyuncu gemisi bulunur.
* Hızlı başlatma alanına dokunup sürüklemek oyunu başlatır. Menü ikonlarına dokunmak oyun başlatma hareketi olarak algılanmamalıdır.
* Alt bölümde temel ikonlar bulunur: **Hangar**, **Mod Seçimi / Görevler** ve **Ayarlar**.
* Oyuncunun son modu, kişisel rekoru ve yeni açtığı içeriklere ait küçük bildirimler gösterilebilir.

### 9.2. Oyun İçi HUD

* **Sol üst:** Kalp biçiminde can ikonları. Kaybedilen can boş kalp olarak kalır.
* **Orta üst:** Büyük ve net skor sayacı; hemen altında aktif kombo göstergesi (`x2`'den itibaren). Kombo süresi azaldıkça yazı solar.
* **Sağ üst:** Toplanan kredi ve duraklatma butonu.
* **Kenar / alt çizgi:** Fever doluluk barı, sağ altta kum saatli ağır çekim halkası. Halka kullanım sırasında boşalır, bekleme süresinde gri renkte dolar.
* **Geçici bildirim alanı:** Near Miss, kombo eşikleri, silah evrimi ve sektör geçişleri için kısa bildirimler.
* **Boss HUD:** Boss karşılaşmasında üst bölümde boss can barı ve adı görünür.
* HUD, ekranın önemli oyun alanını kapatmamalı ve tek elle erişimi zorlaştırmamalıdır.

### 9.3. Hangar

* Aktif gemi, gemi seviyesi, yükseltme maliyeti ve uzmanlık seçimleri gösterilir.
* Açılabilir gemiler kilitli / açık durumlarıyla listelenir.
* Gemi pasifleri satın almadan önce ve sonra açıkça gösterilir.
* Kozmetik içeriklerin (skin, motor izi, patlama efekti) oynanışa etkisi olup olmadığı belirtilir.
* Yeni bir seviye yükseltmesi veya açılabilir içerik varsa Hangar ikonunda küçük bildirim işareti görünür.

### 9.4. Görev ve Başarım Ekranı

* Günlük görevlerde ilerleme çubuğu, kalan hedef ve ödül gösterilir.
* Başarımlar kilitli / tamamlandı durumlarıyla listelenir.
* Tamamlanan görevler oyun akışını kesmeden sonuç ekranında veya menüde ödüllendirilebilir.

### 9.5. Duraklatma Ekranı

* Devam et, yeniden başlat ve ana menüye dön seçenekleri bulunur. Ana menü seçeneği, ana menü yapıldığında eklenir.
* Duraklatma ve devam etme parmak ekrana değdiği anda çalışır. Böylece duraklatma dokunuşu ateş veya ağır çekim sayılmaz; devam edildiğinde de parmak zaten ekrandadır ve gemi hemen yönetilebilir.
* Uygulama arka plana alındığında oyun kendiliğinden duraklar.
* Duraklatma sırasında oyun dünyası, düşmanlar, mermiler ve zamanlayıcılar tamamen durur.
* Ağır çekim aktifken duraklatma yapılırsa oyun normal bir duraklatma durumuna geçer; devam edildiğinde ağır çekimin durumu kontrollü biçimde yeniden değerlendirilir. Duraklatma ağır çekim süresini harcamaz; devam dokunuşu, her dokunuş gibi ağır çekimi bitirir.

### 9.6. Oyun Sonu (Game Over) Ekranı

* Elde edilen skor, kişisel rekor, kazanılan kredi ve maç içi başarımlar gösterilir.
* Yeni rekor kırıldıysa konfeti / parlama efekti kullanılır.
* **Tekrar Oyna**, **Hangar** ve **Ana Menü** butonları bulunur.
* MVP'de Hangar ve Ana Menü yoktur; ekranın herhangi bir yerine dokunmak yeni maçı başlatır. Panel, 0.5 saniyelik dokunuş kilidi bittiğinde görünür. Skor, kişisel rekor, öldürme sayısı, en yüksek kombo, Near Miss sayısı (`CLOSE CALLS`) ve kredi gösterilir; yeni rekor yanıp sönen `NEW RECORD!` yazısıyla kutlanır.
* Yeni bir yükseltme veya açılabilir içerik için yeterli kredi varsa Hangar butonunda ufak bildirim parıltısı çıkar.
* Maç özeti, oyuncuya Near Miss sayısı, ulaşılan en yüksek kombo, yok edilen düşman sayısı ve tetiklenen zincirleme reaksiyonlar gibi kısa istatistikler sunabilir.

---

## 10. Teknik Mimari ve Üretim Yol Haritası (Unity)

### 10.1. Temiz Mimari ve Veri Odaklı Tasarım

* **Data-Driven (ScriptableObject):** Her uçak (`ShipDataSO`), düşman tipi (`EnemyDataSO`), dalga kalıbı (`WavePatternSO`), sektör (`SectorDataSO`), boss (`BossDataSO`), güçlendirme (`PowerUpDataSO`), görev (`MissionDataSO`) ve silah evrimi (`WeaponEvolutionDataSO`) ayrı veri dosyalarıyla tanımlanır.
* **Object Pooling:** Mermiler, düşmanlar, krediler, çevresel nesneler ve patlama efektleri `Instantiate/Destroy` yerine havuzlama ile yönetilir.
* **Sistem ayrımı:** Hareket, ateş, hasar, kombo, Fever, Near Miss, silah evrimi, zorluk ve ekonomi sistemleri birbirinden sorumlu modüller halinde tasarlanır.
* **Difficulty Director:** Zorluk girdilerini toplar, dalga yoğunluğu ve düşman profillerini merkezi olarak yönetir.
* **Save sistemi:** Rekor, kredi, uçak seviyeleri, uzmanlık seçimleri, açık skinler, başarımlar ve görev ilerlemesi sürümlenebilir JSON veya uygun bir yerel kayıt yapısıyla saklanır.
* **Kayıt bütünlüğü:** Kayıt dosyası yazılırken kesinti yaşanmasına karşı geçici dosya üzerinden güvenli yazma ve yedekleme yaklaşımı değerlendirilir. Kayıt şeması sürüm numarası taşır.
* **Mobil performans:** Hedef 60 FPS'tir. Düşman, mermi ve parçacık sayısı için performans sınırları belirlenir; farklı seviyedeki Android cihazlarda profil çıkarılır.
* **Ekran uyumluluğu:** 9:16 referans tasarım korunurken farklı en-boy oranları, çözünürlükler ve cihaz safe area alanları desteklenir.
* **Zaman yönetimi:** Slow-motion ve pause sistemleri merkezi bir zaman yöneticisi üzerinden kontrol edilir. Gerçek zamanla ilerlemesi gereken UI ve cooldown sayaçları `unscaledDeltaTime` kullanır.

### 10.2. Önerilen Temel Sistem / Sınıf Sorumlulukları

| Sistem | Sorumluluk |
| :--- | :--- |
| `PlayerMovement` | Göreceli dokunmatik hareket ve ekran sınırları |
| `PlayerWeapon` | Otomatik ateş ve aktif silah davranışı |
| `TimeController` | Tactical Slow-Motion, normal zaman ve pause geçişleri |
| `HealthController` | Oyuncu canı, hasar ve geçici dokunulmazlık |
| `EnemyController` | Düşman hareketi, hasarı ve yok edilmesi |
| `WaveDirector` | Dalga kalıpları ve spawn zamanlaması |
| `DifficultyDirector` | Süre, skor ve performansa göre zorluk ayarı |
| `WorldSpeed` | Hız seviyesi; müzik, atış ve arka planın ortak temposu |
| `MusicPlayer` | Eşzamanlı müzik katmanları ve ritim ızgarası |
| `Harmony` | Müziğin akor tablosu; atış, kombo ve olay seslerinin perdesi |
| `ComboManager` | Kombo sayacı, zamanlayıcı ve eşik ödülleri |
| `FeverController` | Fever dolumu, tetiklenmesi ve süresi |
| `NearMissDetector` | Kıl payı kaçış tespiti ve tekrar ödülünü engelleme |
| `ChainReactionController` | Reaktör patlamaları ve zincir tetikleme |
| `WeaponEvolutionController` | Maç içi silah tarifleri ve evrim süreleri |
| `SectorController` | Sektör geçişleri ve sektör verileri |
| `BossController` | Boss aşamaları, saldırıları ve can yönetimi |
| `EconomyManager` | Kredi kazanımı, harcama ve ödül hesaplama |
| `ProgressionManager` | Kalıcı gemi seviyesi ve uzmanlık seçimleri |
| `MissionManager` | Günlük görevler ve başarımlar |
| `SaveManager` | Yerel kayıt, sürümleme ve yükleme |

Bu tablo kesin sınıf listesi değildir; üretim sırasında sorumluluklar test edilebilir ve gevşek bağlı modüller halinde düzenlenmelidir.

### 10.3. Test ve Dengeleme Kriterleri

* Dokunmatik hareket farklı cihazlarda gecikmesiz ve tutarlı hissettirmelidir.
* Oyuncu gemisi, düşman mermileri ve tehlikeli çevresel nesneler her efekt yoğunluğunda ayırt edilebilmelidir.
* Slow-motion tam 1.5 saniye gerçek zaman sürmeli; cooldown ve pause etkileşimleri doğru çalışmalıdır.
* Near Miss aynı mermi için tekrar tekrar ödül vermemelidir.
* Zincirleme reaktör patlamaları sonsuz döngüye veya aynı düşmana birden fazla ödül verilmesine yol açmamalıdır.
* Silah evrimi, normal güçlendirmelerin etkileriyle çakıştığında belirlenen üst sınırları aşmamalıdır.
* Kalıcı gemi gelişimi Classic Mode'da anlamlı olmalı; Challenge Mode'da eşit başlangıç koşulları korunmalıdır.
* Zorluk artışı iyi performansı cezalandırmamalı; aynı anda ekrandaki tehlike sayısı üst sınırları aşmamalıdır.
* Kayıt yükleme, uygulamanın beklenmedik kapanması ve kayıt sürümü değişimi senaryolarıyla test edilmelidir.
* Düşük ve orta seviye mobil cihazlarda uzun süreli performans testi yapılmalıdır.

### 10.4. Aşamalı Geliştirme Planı (Placeholder → Sanat)

| Faz | Odak alanı | Çıktı / hedef |
| :--- | :--- | :--- |
| **Faz 1: Çekirdek His** | Proje kurulumu, 1:1 dokunmatik hareket, otomatik ateş, Tactical Slow-Motion, temel can / hasar sistemi ve Object Pooling | Geçici şekillerle bile akıcı hissettiren, baştan sona oynanabilir mini prototip |
| **Faz 2: Düşman ve Dalgalar** | Temel düşman türleri, dalga kalıpları, düşman mermileri, Reaktör ve ilk mini-boss | Adil zorluk eğrisine ve okunabilir saldırılara sahip çatışma döngüsü |
| **Faz 3: Juice ve Savaş Derinliği** | Kombo, Fever, Near Miss, zincirleme patlamalar, ekran sarsıntısı, hitstop, white-flash ve haptic | Oyuncu aksiyonlarına güçlü ve anlaşılır geri bildirim veren çekirdek oynanış |
| **Faz 4: Power-Up ve Silah Evrimi** | Temel güçlendirmeler, birikim kuralları, Plasma Storm evrimi | Maçların farklı silah kombinasyonlarıyla çeşitlenmesi |
| **Faz 5: Meta ve Ekonomi** | Kredi, sınırsız gemi seviyesi, uzmanlık seçimleri, Hangar, skinler, maç başı destekler ve kayıt | Anlamlı ve dengeli uzun vadeli ilerleme döngüsü |
| **Faz 6: İçerik Çeşitliliği** | Sektörler, çevresel nesneler, boss aşamaları, günlük görevler ve başarımlar | Tekrar oynanabilirliği artıran yeni hedefler ve karşılaşmalar |
| **Faz 7: Görsel / İşitsel Cila** | Pixel Art, parallax arka plan, piksel fontlar, müzik katmanları, animasyonlar ve erişilebilirlik | Görsel kimliği oturmuş, mobil cihazlarda test edilmiş sürüm |
| **Faz 8: Ek Mod ve Yayına Hazırlık** | Challenge Mode, skor kayıtlarının ayrıştırılması, son dengeleme, cihaz ve kayıt testleri | Paylaşılabilir / yayınlanabilir sürüm |

### 10.5. İlk Oynanabilir Sürüm (MVP) Kapsamı

İlk hedef bütün sistemleri tamamlamak değil, oyunun temel döngüsünün gerçekten eğlenceli olduğunu doğrulamaktır.

**MVP içinde bulunacaklar:**

* Tek bir oyuncu gemisi ve temel dokunmatik hareket.
* Otomatik ateş ve Tactical Slow-Motion.
* Can, hasar ve Game Over.
* En az üç temel düşman tipi ve birkaç dalga kalıbı.
* Nişancı (Shooter) ve düşman mermisi. Ağır çekim ve kaçış hissi, mermi olmadan doğrulanamaz.
* Kombo, Fever ve bir standart Reaktör.
* Basit skor ve kredi hesabı.
* Placeholder görseller ve temel ses efektleri.

**MVP sonrasına bırakılabilecekler:**

* Near Miss (MVP sonrasının ilk işi).
* Çoklu sektörler ve çevresel tehlikeler.
* Gelişmiş boss aşamaları.
* Birden fazla Weapon Evolution tarifi.
* Günlük görevler, başarımlar ve Challenge Mode.
* Geniş skin koleksiyonu ve detaylı kozmetik özelleştirme.

Öncelik sırası, ilk prototip testlerinden sonra oyuncu geri bildirimlerine göre güncellenebilir.

---

## 11. Açık Tasarım Kararları ve Prototipte Doğrulanacak Konular

Aşağıdaki konular GDD'de başlangıç önerisi olarak yer alır; kesinleştirilmeden önce prototipte ölçülmelidir:

1. **Slow-Motion dengesi:** 1.5 saniye kullanım ve 4 saniye cooldown oyuncuya yeterli taktik alan sağlıyor mu?
2. **Can ekonomisi:** Başlangıç 3 can ve maksimum 5 can oyunun temposu için uygun mu?
3. **Near Miss eşiği:** Yakınlık mesafesi hangi oyuncu gemisi / mermi boyutunda adil hissettiriyor?
4. **Fever dolumu:** Near Miss, hasarsız seri ve düşman öldürme katkılarının ağırlıkları nasıl olmalı?
5. **Kombo süresi:** 2.5 saniye zamanlayıcı farklı düşman dalga yoğunluklarında adil mi?
6. **Weapon Evolution:** Evrimler kaç saniye sürmeli ve normal power-up etkileriyle nasıl etkileşmeli?
7. **Kalıcı gelişim:** Sınırsız seviye sisteminde azalan getiri eğrisi hangi noktada belirginleşmeli?
8. **Düşman ölçeklemesi:** Gemi seviyesi düşman dayanıklılığına ne kadar yansımalı ki gelişim hissi kaybolmasın?
9. **Ekonomi:** Ortalama bir maçın kredi getirisi, yükseltme maliyeti ve görev ödülleri ne kadar olmalı?
10. **Sektör geçişleri:** Oyuncu ne sıklıkta yeni görsel / oynanış temasına geçmeli?
11. **Boss aralığı:** Boss karşılaşmaları oyuncuyu akıştan koparmadan ne sıklıkta gelmeli?
12. **Challenge Mode:** İlk sürümde gerekli mi, yoksa ana mod doğrulandıktan sonra mı geliştirilmelidir?
13. **Ağır çekimde kontrol:** Ekrana dokunmak ağır çekimi bitirdiği için oyuncu bu sırada gemiyi hareket ettiremez. Yalnızca durumu okuma fırsatı vermesi yeterli mi, yoksa dokunuştan sonra kısa bir süre devam mı etmeli?
14. **Plasma Storm tarifi:** Üç bileşenin aynı anda aktif olması mı gerekir, yoksa maç içinde toplanmış olmaları yeterli mi? Güçlendirmeler 6 saniye sürdüğü için ilk seçenek çok nadir gerçekleşebilir.
15. **Çarpan üst sınırı:** Kombo, Fever, Çifte Kredi, gemi pasifi ve seviye bonusları birlikte çalıştığında toplam skor ve kredi çarpanı en fazla kaç olmalı?

---

## 12. Tasarım Öncelikleri — Kısa Özet

İlk geliştirme döngüsünde aşağıdaki özellikler önceliklidir:

1. **Çekirdek kontrol ve Tactical Slow-Motion:** Oyunun ayırt edici kontrol hissi.
2. **Can / hasar, kombo ve Fever:** Oynanışın temel risk-ödül döngüsü.
3. **Near Miss:** Refleks ve ustalık hissini güçlendiren mekanik.
4. **Reaktör zincirlemeleri:** Oyunun görsel ve işitsel açıdan en tatmin edici anlarından biri.
5. **Weapon Evolution:** Her maçın farklı silah kombinasyonlarıyla çeşitlenmesi.
6. **Boss karşılaşmaları ve sektörler:** Uzun vadeli içerik çeşitliliği.
7. **Ekonomi, uzmanlıklar ve görevler:** Oyuncuya uzun vadeli hedefler sunan meta sistemler.

**Temel tasarım ilkesi:** Yeni özellik eklemek tek başına hedef değildir. Özellikler birbirleriyle anlamlı etkileşim kurmalı, tek elle oynanışı karmaşıklaştırmamalı ve oyuncunun ekrandaki tehlikeleri okumasını zorlaştırmamalıdır.
