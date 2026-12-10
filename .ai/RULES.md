# Akim Vision (SiLite) - Proje Kurallari

> **Ortak çalışma kuralı (2026-12-02, her kişi ve ajan için geçerli):** Bu projede birden çok kişi çalışır. Tüm koordinasyon
> [`ORTAK_CALISMA.md`](../ORTAK_CALISMA.md) üzerinden yapılır: işe başlarken `git pull` + **Şu an kim ne yapıyor** tablosuna satır,
> iş bitince **Güncellemeler** listesine tek satır + `push`; birbirine notlar **Mesajlar** bölümüne yazılır. Yeni gelen kişi ekip
> tablosuna kendini ekler, `.ai/users/<GitHub-adı>.md` dosyasını açar ve kendi dalında (`wip/<github-adı>`) çalışır.
> Çalışmak için onay yoktur (kod ve push serbest); tek şart her değişikliğin **Güncellemeler**'e kaydedilmesidir.
> Bu ortak çalışma kurallarını ise **yalnız depo sahibi `omeryilmaz92`** değiştirir; diğerleri öneriyi `ORTAK_CALISMA.md` **Mesajlar** bölümüne yazar.

## Mimari Kurallar

### Klasor Yapisi

- `SiLite_Kaynak/SiLite.sln` - Visual Studio cozumu
- `SiLite_Kaynak/SiLite/` - tum C# kaynak (tek proje, duz yapi; 73 form X.cs + X.Designer.cs + X.resx)
- `SiLite_Kaynak/SiLite/lib/` - referans DLL'ler (git'te tutulur, build icin gerekli)
- `SiLite_Kaynak/SiLite/Resources/` - uygulama resimleri (Akim Vision logolari dahil)
- `SiLite_Kaynak/SiLite/bin/`, `obj/` - derleme ciktisi + calisma dosyalari (git'te var)
- `SiLite_Kaynak/_yedekler_2026-12-01/` - degisiklik oncesi dosya yedekleri
- Testler yok.

### Kod Organizasyonu

- Is mantigi, UI ve altyapi katmanlari mumkun oldugunca ayrilacak.
- Tekrar eden davranislar once mevcut yardimci/API/pattern icinde aranacak.
- Yeni abstraction sadece gercek tekrar veya karmasayi azaltinca eklenecek.
- Projeye ozel kararlar `memory/DECISIONS.md` icine yazilacak.

### Stil ve Tutarlilik

- Mevcut kod stiline uy.
- Dosya geneli ilgisiz formatlama yapma.
- Kullanici degisikliklerini geri alma.
- Buyuk refactor icin once onay al.

## Build ve Test Kurali

- Build: `"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" SiLite_Kaynak\SiLite\SiLite.csproj /p:Configuration=Debug /p:Platform=x64`
- Run: `SiLite_Kaynak\SiLite\bin\x64\Debug\SiLite.exe (yonetici izni gerekir)`
- Test: otomatik test yok; ekranda elle deneme.
- Son build/test: 2026-12-02 (onceki oturum, DEGISIKLIKLER dosyasina gore) basarili.
- Calistirmak icin bin\x64\Debug'a "Release_OS - Copy" klasorunden Config.cfg,
  Devices.dev, Calib, Models, License, Database, *.dtb ve yerel DLL'ler kopyalanmali.

Her anlamli degisiklikten sonra uygun build/test calistir. Calistirilamadiysa
nedenini `SESSION_BRIEF.md` ve final cevapta belirt.

## Gelistirme Kurallari

### Yeni Ozellik Eklerken

1. Mevcut benzer ornegi bul.
2. En kucuk guvenli degisikligi yap.
3. Gerekli test/build komutunu calistir.
4. `SESSION_BRIEF.md`, `RULES.md`, `CHANGELOG_MEMORY.md` guncelle.

### Bug Fix Yaparken

1. Semptomu ve muhtemel kok nedeni ayir.
2. Ilgili dosyanin sadece gereken bolumunu oku.
3. Fix'i dar kapsamli tut.
4. Mümkunse regresyon testi veya build ile dogrula.

### Koklu Degisiklikler - Once Onay Al

- Mimari katman degisimi
- Yeni harici kutuphane
- Veritabani/kalici veri semasi
- Public API veya dosya formati degisimi
- Buyuk dosya tasima/yeniden adlandirma

## Aktif Yol Haritasi

### Aktif Faz

**Faz 0 - Proje temeli**

- [x] Proje klasor yapisi netlestirildi.
- [ ] Build komutu bu bilgisayarda dogrulanacak.
- [ ] Ilk teknik kararlar `DECISIONS.md` icine yazilacak.
- [x] `PROJECT_MEMORY.md` dosyasina teknik ozet eklendi.

### Bekleyen Isler (DEGISIKLIKLER_2026-12-01.txt "Acik Konular")

- [ ] "dogrulama" PLC sinyali icin gecerli adres belirlenip ProfinetDatabase.dtb'ye eklenecek.
- [ ] PLC'de yeri olmayan 7 sinyal (Olcum Start/Stop, Adim Tamamlandi, Tepe Lambasi,
      Poke Yoke, Cevrim Suresi, Recete) PLC'de tanimlanacak ya da SiLite'ta kapatilacak.
- [ ] Ekranda denenecek: satir dizilimi, HikCam150 (arayuzden), Data Matrix "Define",
      dogrulama akisi (gercek NOK/OK parca), Pattern ekraninda LED renkleri.
- [ ] Istege bagli: Profinet "Canli Izle" penceresi.
- [x] Yapay zeka anomali (PatchCore, ONNX) - SiLite icinden ogretme (wip/fatihhselcukk, 3647c7c).
- [x] Yapay zeka OCR (PaddleOCR, Tesseract yerine) (wip/fatihhselcukk, b7d1d44).
- [ ] Yapay zeka nesne sayma araci (ornekle ogret). Anomali + OCR gercek kamerayla denenecek.
- [ ] 2026-12-04 inceleme bulgulari: `docs/INCELEME_2026-12-04.md`; is listesi `ORTAK_CALISMA.md` > Yapilabilecek isler.
      Ilk karar: MIL mi OpenCV mi (4-1). Sonra hat guvenligi (4-2, 6-1, 6-2, 4-3, 4-4).

### Tamamlananlar

- [x] AI hafiza sistemi kuruldu.


