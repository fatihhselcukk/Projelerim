# Ortak Çalışma — Akım Vision (SiLite)

Bu dosya ekibin ortak panosudur: **kim neyle uğraşıyor**, **birbirimize notlar** ve **kim ne güncelledi** burada görünür.
Her iş öncesi `git pull`, her iş sonrası buraya bir satır + `git push`.

## Ekip

| GitHub | Kişi | Çalıştığı dal | Sorumluluk alanı |
|---|---|---|---|
| `omeryilmaz92` | Ömer (depo sahibi) | `main` | Genel geliştirme, kamera/PLC entegrasyonu |

Kişisel ayrıntılı kayıtlar: [`.ai/users/`](.ai/users/).

## Çalışma kuralları

> **Kurallar yalnız depo sahibi `omeryilmaz92` tarafından değiştirilir.** Bu kapsamdadır: bu dosyadaki *Çalışma kuralları* ve *Ekip* tablosunun *Çalıştığı dal / Sorumluluk* sütunları dışındaki yapı, `CLAUDE.md` içindeki *Ortak çalışma* bölümü ve `.ai/RULES.md` başındaki ortak çalışma kuralı. Diğer kişiler değişiklik önerisini **Mesajlar** bölümüne yazar; Ömer onaylarsa kendisi uygular. Herkes kendi satırlarını (ekip satırı, kim ne yapıyor, mesajlar, güncellemeler) serbestçe yazar.

1. **Herkes kendi dalında çalışır (`wip/<github-adı>`) ve doğrudan `push` eder; PR ve onay gerekmez.** İşini `main`'e de kendisi birleştirip gönderebilir (önce `git pull`, çakışmayı kendisi çözer). Tek şart: her değişiklik aşağıdaki **Güncellemeler** listesine kaydedilir. `push --force` ve geçmiş silme yasak.
2. **İşe başlamadan:** `git pull`, sonra aşağıdaki **Şu an kim ne yapıyor** tablosuna satır ekle. Aynı dosyada iki kişi aynı anda çalışmasın (özellikle büyük formlar: `Form1.cs`, `StartMeasurement.cs`, `NewReferenceForm.cs`).
3. **İş bitince:** tablodan satırını sil, **Güncellemeler** listesinin **en üstüne** tek satır ekle, `commit` + `push`.
4. Satırlar kısa olsun; ayrıntı `.ai/memory/CHANGELOG_MEMORY.md`'ye yazılır.
5. Bu dosyada çakışma (merge conflict) çıkarsa iki tarafın satırlarını da koru, hiçbirini silme.
6. Şifre, API anahtarı, lisans bilgisi buraya yazılmaz.
7. **Push zamanı serbest:** Sabit saat yok; herkes kendi dalına istediği zaman `commit` + `push` eder. Ajanla (Claude vb.) çalışılıyorsa ajan da gerekli gördüğünde (özellikle **büyük bir değişiklik bitip derleme geçince**) kendi dalına push eder ve kullanıcıya haber verir; kullanıcı push'u unutmuşsa hatırlatır. **Push'tan önce** depo okunur: `git fetch`, yeni gelen commit'lere ve panoya (Mesajlar, Güncellemeler) bakılır; `main`'de ya da kendi dalında yeni güncelleme varsa önce o alınır (`git pull`), kullanıcıya söylenir, sonra push edilir. **Her push'ta Güncellemeler'e satır yazılır — unutulmaz.** Yarım iş `main`'e gönderilmez; `push --force` yasak.
8. **Ortak sürüm — herkes en son sürümü bilmeden güncelleme yapamaz.** Ortak sürüm hattı `main`'dir; sürüm tek yerde: `SiLite_Kaynak/SiLite/Properties/AssemblyInfo.cs` (`AssemblyVersion` ve `AssemblyFileVersion`, şu an `0.1.1.0`).
   - İşe başlarken ve güncellemeyi göndermeden önce: `git pull origin main` ile ortaktaki son sürümü kendi dalına al. Örnek: Ömer'de 0.3, diğerinde 0.2 ise önce 0.3 alınır, iş onun üstüne konur, 0.4 olarak gönderilir.
   - `main`'e giren her **yazılım** güncellemesinde (`SiLite_Kaynak/SiLite/` altındaki kod değiştiyse) sürüm artırılır; yalnız belge değişikliği (bu pano, `.ai/`) sürüm artırmaz: yeni özellik 0.1.1.0 → 0.2.0.0, küçük düzeltme 0.1.1.0 → 0.1.2.0. **Güncellemeler** satırına yeni sürüm yazılır.
   - İki kişi aynı anda aynı numarayı verirse ikinci gönderen `git pull` yapar, çakışmayı bir sonraki numarayla çözer.
9. **Derleme çıktısı da depodadır** (`bin/`, `obj/` — çalışma dosyaları: Calib, Models, License, Database, Devices.dev, *.dtb). Kişiye/makineye özel ayar değiştiyse (ör. `Devices.dev` IP'leri) Güncellemeler satırında belirtilir.

## Şu an kim ne yapıyor

İşe başlarken ekle, bitince sil. Biçim: `kişi — dal — konu — dokunulan dosyalar/alan — başlangıç tarihi`

| Kişi | Dal | Konu | Dosyalar / alan | Başlangıç |
|---|---|---|---|---|

## Mesajlar

En yeni en üstte. Biçim: `**tarih — kimden → kime:** mesaj`. Cevap verince altına girintili yaz; konu kapanınca `✔` koy.

## Güncellemeler

En yeni en üstte. Biçim: `**tarih — kişi — dal** — ne yapıldı — **Değişen:** dosyalar/klasörler (commit kısa kimliği) — doğrulama — açık kalan` (`main`'e girdiyse yeni sürüm: `v0.2.0`). **Değişen** alanı zorunlu: değişikliğin yapıldığı dosyalar (çoksa klasör) yazılır; satıra bakan doğrudan o yere gider. Bir dosyanın tüm geçmişi: `git log --oneline -- <dosya>`.

- **2026-12-02 — omeryilmaz92 — main** — Derleme çıktısı (`bin/`, `obj/`) depoya eklendi; ortak çalışma panosu açıldı (Milgor kuralları uyarlandı), `CLAUDE.md`, `.ai/RULES.md`, `.ai/INDEX.md` bağlandı; `.ai/users/omeryilmaz92.md` açıldı. — **Değişen:** `.gitignore`, `ORTAK_CALISMA.md`, `CLAUDE.md`, `.ai/`, `SiLite_Kaynak/SiLite/bin/`, `SiLite_Kaynak/SiLite/obj/` — belge — yok.
- **2026-12-02 — omeryilmaz92 — main** — Depo açıldı: SiLite kaynak kodu + AI hafıza sistemi (AI_Kit). — **Değişen:** `SiLite_Kaynak/`, `CLAUDE.md`, `.ai/` (`b2b9f5a`) — belge — yok.
- **2026-12-01 → 2026-12-02 — (depo öncesi)** — Doğrulama akışı, Data Matrix yedek okuyucu, Hikrobot kamera, satır dizilimi, Akım Vision markası + tema, ilerleme penceresi düzeltmesi, Profinet adresleri, doğrulama bitinin PLC'ye yazılması. Ayrıntı: `SiLite_Kaynak/DEGISIKLIKLER_2026-12-01.txt`.
