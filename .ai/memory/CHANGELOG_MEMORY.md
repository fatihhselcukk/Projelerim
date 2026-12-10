# Akim Vision (SiLite) - Degisiklik Hafizasi

Yeni girisleri en uste ekle. Eski ve uzun detaylari `CHANGELOG_ARCHIVE.md`
dosyasina tasi.

## 2026-12-02

### 2026-12-10 - (wip/fatihhselcukk) Bakma alani: elips, cokgen, firca (253261e)

- Istek: "bakilmayacak alanlari kare ya da dikdortgen disinda secimlerle de secelim".
- AnomalyIgnoreShape.cs (yeni): [Serializable] IgnoreShape { kind (Rectangle/Ellipse/Polygon/Brush), PointF[] points (ROI'ye gore 0-1), width (firca, ROI kisa kenarina gore) }; ToPath/Paint/HitTest/RoundPen. IgnoreMask.Cells(shapes, roiSize): sekiller uzun kenari 256 px bitmap'e (en-boy korunur) beyaz dokulur, hucrenin >= %25'i beyazsa bakilmaz.
- AnomalyDetector: [OptionalField] List<IgnoreShape> ignoreShapes; ignoreAreas yalniz eski kayit icin, [OnDeserialized] ile dikdortgen sekle tasinip null yapilir. IgnoreCells(Size roiSize), IgnoreShapeCount. PatchCoreModel.IgnoreCells(dikdortgen) kaldirildi.
- AnomalyMaskForm yeniden: arac satiri (RadioButton dugme gorunumu, secili Accent) Dikdortgen/Elips/Cokgen/Firca + Firca % (1-30, vars. 5); araca gore yardim yazisi; Shift kare/daire; cokgen ilk noktaya <= 8 px tik / cift tik (ust uste noktalar atilir) / Enter ile biter, Backspace/sag tik son kose, Esc vazgec, arac degisince ya da Tamam'da gecerliyse eklenir; firca surukle (>= 3 px aralik), imlecte kalinlik dairesi; sag tik ustteki sekli siler (HitTest); Geri Al (Ctrl+Z, anlik kopya yigini), Hepsini Sil. Duzenleme kopyada, Iptal'de asil liste degismez.
- Test (scratch render.exe): BinaryFormatter gidis-donus eski ignoreAreas -> 1 dikdortgen; dikdortgen 83 hucre (eski yontem 84); 4 sekil 220 hucre, esik 0.9 -> 0.2; HitTest elips/firca dogru. 3 arac durumu DrawToBitmap ile kontrol (930x849).

### 2026-12-10 - (wip/fatihhselcukk) Anomali bakma alani + hassasiyet (75cb86c)

- Istek: "anomalide ROI'de bazi noktalara bakmak istemiyorum, daha hassas yapmak istiyorum".
- PatchCoreModel: [OptionalField] looMaps (sampleCount x 1024, ogretmede disarida birakilarak olculen yumusatilmis haritalar), looCount; CanRethreshold; ThresholdFor(ignore) = maskesiz hucrelerin en buyugu (maske yoksa/eski modelde threshold); Score(crop, ignore, out map) maskeli hucreleri 0 yapar; IgnoreCells(areas): hucrenin >= %25'i alandaysa; CreateHeatmap(crop, map, thr).
- AnomalyDetector: [OptionalField] List<RectangleF> ignoreAreas (ROI kirpintisina gore 0-1), int sensitivity (0 = 100, 50-300'e sikistirilir, SensitivityPercent); EffectiveThreshold = ThresholdFor * 100 / hassasiyet; Check lastThreshold'u yazar, yuzde bununla; LastTeachSampleCopy.
- AnomalyMaskForm (kodla kurulan pencere): arka plan secili kameranin son goruntusunun ROI'si (yeni cekim yok), yoksa son ogretme ornegi; isteğe bagli son isi haritasi; sol tik surukle / sag tik sil / Hepsini Sil; kirmizi tarali hucreler; esik eski -> yeni; tum ROI kapatilamaz (Tamam pasif). Model 32x32 hucreyle calistigi icin maske hucre hassasiyetinde.
- FormAnomalyProperty: Hassasiyet (NumericUpDown 50-300, adim 10) y148, Yeni Goruntu Al y185, Roi y219, Bakma Alani y254 (tb + Duzenle), Ornek y289, Benzerlik y324, Ogret/Sifirla y359, Hdr y398, durum y428, form 364x492. ToolTip'ler.
- Bilinen sinir: CNN alici alani yuzunden maskeli alandaki buyuk degisiklik komsu hucreleri biraz etkileyebilir (gerekirse alani biraz genis cizin). Kucuk kusur icin daha yuksek cozunurluk (ROI'yi parcalara bolme) yapilmadi.
- Build 0 hata / 177 uyari. Yapay looMaps ile: esik 0.9 -> 0.2 (sicak bolge maskelenince), %150 -> 0.6, 1000 -> 300. Pencereler csc ile derlenen scratch render.exe (SiLite.exe'yi referans alir) ile DrawToBitmap.

### 2026-12-10 - (wip/fatihhselcukk) PiCam cekim/Trig duzeltmesi + kamera uyarisi (e30bd87, 39dcaa3)

- Sikayet: PiCam107 secilince Trig'de cekim yok, isik yanmiyor; bazen cekim yok, kilitleniyor, adim direkt hatali.
- DahsBoardForm.btnGetHDR_Click: SelectedPiCam varsa once o (TriggerPiCam: Task.Run, dugme cekim bitene kadar kapali). Eskiden once SelectedCamera (USB) bakiliyordu; PiCam adim penceresinden secilince USB secili kaliyor, ekran PiCam'i cizerken Trig USB'yi tetikliyordu.
- PiCamera: IoLock (kamera basina Monitor, 30 sn sira) - komut + goruntu portu alisverisi tek seferde. TrySendCommand: ConnectOnce 3 sn (TcpClient.Connect ~21 sn bekliyordu), yanit CommandTimeoutMs = 3..10 sn (TimeoutMs 30000 idi), hata turu (Busy, Unreachable, Refused, NoReply, Device, Transfer). Capture: <4 sn suren hatada bir kez daha (300 ms sonra); basarisizsa LastCaptureError + Run Info + CameraAlert; Refused/NoReply/Transfer'de RestartInBackground (tek seferlik, IoLock altinda SSH restart; eskiden SendCommand hatayi yuttugu icin komut zaman asiminda restart yoktu). ReceiveImage baglanti penceresi en cok 5 sn. RestartService Run Info'yu artik temizlemiyor. TriggerWithLight(renk): bos/taninmayan renk beyaz, LightOff isiksiz. ClearCachedImage.
- StartMeasurement.PatternSearch / DataMatrixSearch: PLC_LED disinda her zaman TriggerWithLight (eskiden tur ya da renk bossa cekim yok, onceki goruntuyle karar); hata mesajinda kamera adi + neden; DataMatrix piCam null ise adim atlanir (NRE yok).
- FormPatternProperty / FormDataMatrixProperty Trig: CameraSource.TriggerPiFromButton (arka planda, dugme kapali, Yeni Referans yenilenir); listede secili PiCam (yoksa adimin kayitlisi). DataMatrix'te adimda kamera yoksa hic tetiklemiyor, ad bulunamazsa NRE veriyordu.
- TriggerAll: cekemeyen kamerayi Run Info'ya yazar, result 0, o kameranin eski goruntusunu birakir (sonraki adimlar onceki parcayla karar vermesin); UpdateAllFeatures lblResult'i gunceller.
- CameraAlert.cs (yeni): kodla kurulan pencere (Designer/resx yok), Form1'in ortasinda, Tamam (Enter/Esc) ile kapanir, modal degil, tek pencere, kamera adina gore satir guncellenir (saatli). Cagri: ReferenceCameraCheck.Report, PiCamera.CaptureFailed, AnomalyChecker/DataOCRSearch (kamera bulunamadi, Grab hatasi), PatternSearchUsb (bagli degil).
- Build: 0 hata / 177 uyari. Program acildi. Uyari penceresi reflection + DrawToBitmap ile resme cizdirildi (2 satir, dogru boyut). Bu PC'den 192.168.0.106-108:5555/22 zaman asimi (PC Ethernet 192.168.1.55); gercek PiCam denemesi kaldi.

### 2026-12-10 - (wip/fatihhselcukk) Kamera secimi, Trig, program secilince kamera denetimi (eee2139)

- NewReferenceForm.Designer: btnAddAnomaly / btnAddOCR `Enabled = false` satirlari silindi (Tanima sekmesinde soluktular).
- CameraSource.cs (yeni): USB (listCameras) / ag kamerasi (Devices.dev.listPiCameras: PiCam + HikCamera) icin ortak kaynak. ListNames, FromName (once USB), FindPi (IP, sonra ad), ForStep(piCamIp, whichCamera) (kayitli kamera yoksa null; kayit yoksa ana ekrandaki), Grab(newImage) (Pi: TriggerCapture + getImage; USB: CaptureImage + getImage), MakeCurrent, ShowOnScreen (DahsBoardForm.cbCameras uzerinden secer: StopLive, pozlama, Yeni Referans olcegi orada).
- AnomalyDetector / TesseractOcr: [OptionalField] piCamIp. Ozellik pencerelerinde Cam listesi tum kameralar, bos adimda ana ekrandaki kamera secili gelir; Trig dugmesi (Cam yaninda, 66x29). StartMeasurement.AnomalyChecker / DataOCRSearch CameraSource ile (kayitli kamera bulunamazsa artik SelectedCamera'ya dusmez, "Kamera bulunamadi (ad)").
- Camera.Init: quiet parametresi (kamera yoksa hic mesaj yok), lastInitError, initDeviceTrigger. Reconnect(quiet): trig = deviceTriggerEnable || initDeviceTrigger || icCamera == null (acilista bulunamayan kamera serbest modda aciliyordu). FormInitialize.InitTisCameras quiet: true (acilista "Seri No'lu Kamera Takili Degil" kutusu yok).
- ReferenceCameraCheck (CameraSource.cs): DahsBoardForm.cbSelectReference_SelectedIndexChanged'ta CreateFormFeatures sonrasi. Adimlardan (anomali, OCR, desen, data matrix, blob, lazer, bitmap kaydet) kamera toplanir; USB cevrimdisiysa Reconnect(quiet) bir kez, olmazsa Run Info kirmizi "[Program: X] Kamera bagli degil: Y takili degil ... adimlar: ..."; PiCam/Hik Task.Run + GetStatus (eski secime ait sonuc atilir). Tarayici (Scan3D) denetlenmez.
- Build: 0 hata / 177 uyari. Program acildi; kamera yoktu, Trig ve denetim gercek kamerayla denenmedi.
- Not: kapatilan SiLite bir kez penceresiz asili kaldi (53828, CPU 0, 15 thread); yonetici islemi oldugu icin buradan kapatilamadi; yeni kopya acilinca kapanmisti (Program.cs "zaten acik" sorusu eskisini kapatabilir). Sebep bulunmadi.

### 2026-12-10 - (wip/fatihhselcukk) Acik kaynak yapay zeka: anomali + OCR

- AiEngine.cs: ONNX Runtime 1.20.1 (bin'de vardi; lib'e kopyalandi, csproj referansi + System.Memory). Oturum onbellegi, Run(file, output, out dims, AiInput[]), GetMetadata. Modeller AppDomain.BaseDirectory\Models\ai.
- PatchCoreModel.cs [Serializable]: gri ROI -> 256x256 -> patchcore_backbone.onnx (ResNet18 layer2+3, 3x3 ortalama, [1,384,32,32]); greedy k-center cekirdek kume (64 boyut rastgele izdusum, %10, 1000-3000 yama); esik = leave-one-out en yuksek skor (3x3 Gauss yumusatilmis haritanin maks.); knn_min_dist.onnx ile en yakin uzaklik; benzerlik % = 100*esik/skor; isi haritasi Jet (esik yesil, 2*esik kirmizi).
- AnomalyDetector: [OptionalField] model, getNewImage; [NonSerialized] teachSamples, heatmap, heatmapRect, lastRawScore. Eski HTTP/Python metotlari (Form1 pnlDlServerReady) dokunulmadi.
- FormAnomalyProperty: Iyi Parca Ekle (Task.Run CaptureImage + AddTeachSample, model varsa benzerlik), Ogret (Task.Run Train, ilerleme lblAiStatus), Sifirla, Yeni Goruntu Al; Accuracy ve Mask satirlari gizli; whichCamera null NRE giderildi.
- PaddleOcr.cs: PP-OCRv4 det (x/127.5-1, kisa kenar 736, max 2000, %10 replicate pad, esik 0.3, kutu 0.5, unclip 1.6) + rec (48 yukseklik, en az 320 genislik, CTC); sozluk ocr_rec.onnx metadata "character" (6623 + blank + bosluk). Satir bulunmazsa tum ROI tek satir.
- TesseractOcr: sinif adi korundu; ReadText/DefineOCR/FindOCRText PaddleOCR; [OptionalField] expectedText, lastConfidence; Matches (bosluk yok sayilir, ? * regex:); dataMatrix koduyla Contains. result = uyarsa guven %, degilse 0 (GO_NOGO bunu okur).
- StartMeasurement: AnomalyChecker (artik senkron) ve DataOCRSearch gercek; kamera = whichCamera adi (FindUsbCamera) yoksa SelectedCamera; getImage yoksa CaptureImage.
- DahsBoardForm paint: anomali isi haritasi ROI ustune (eski kod ekrani siyaha boyuyordu), yeni data_ocr kolu (ROI, satir kutulari, metin).
- tools/ai/export_models.py: modelleri uretir ve ORT 1.20.1 ile dogrular (Python yalniz bir kez: %LOCALAPPDATA%\AkimVisionAI\venv).
- Build 0 hata / 177 uyari. Kamerasiz test programi: anomali 12 ornekte ogretme 0.95 sn, kontrol ~15-25 ms; OCR ~150-260 ms. Commit 3647c7c, b7d1d44.

### 2026-12-09 - v0.10.2 Kamera yeniden baglanma

- Belirti: Trig -> "A set operation on a VCDProperty object failed". Sebep: USB kablosu program acikken cikip takilinca ICImagingControl baglantisi oluyor; program yeniden acilinca duzeliyordu.
- Camera.cs: DeviceLost dinleniyor (deviceLost bayragi + Run Info). Reconnect(): eski kontrol birakilir, Init ayni ayarlarla (initCropping/initFlipVertical/initFormat, mevcut tetik modu) UI thread'inde yeniden cagrilir. WithReconnect(): PushDeviceTrigger, CaptureImage (tek tetik) ve GetHdrImageCore bununla sariyor; hata gelirse yeniden baglan + bir kez tekrar. Init'e silent parametresi (MessageBox yerine Run Info).
- Build: basarili. Test: kamera parent USB aygiti Disable/Enable-PnpDevice sonrasi Trig HDR aldi. Gercek kablo cek-tak denenmedi.

### 2026-12-09 - v0.10.1 Kucuk duzeltmeler

- UpdateErrorInfo: Clear Items.Clear (Text='' calismiyordu), en fazla 200 satir, debugMode satiri ListBox'a.
- CalibrationForm: FormClosed -> RestoreMainWindow (Form1 Show + tmrPBRefresher).
- Program: CurrentDirectory = exe klasoru; HandleRunningInstance (ikinci kopya sorar; Evet eskiyi kapatir, Hayir eskiyi one getirir).
- StartMeasurement: FindGeometry/GoPos/GoYAxis icindeki interruptReset=false kaldirildi (Durdur).
- Measure.ExecuteRoi: getImage null kontrolu once.
- Build 0 hata. 7-3, 1-2 canli denendi. Kamera takili degildi. Commit 60ec0ab.

### 2026-12-05 - v0.10.0 Desen Esleme USB + Yeni Referans stili

- Camera.CaptureImage() (Live: son kare, HDR acik: GetHdrImage, degilse GrabTriggeredFrame); GetHdrImage artik bool.
- PatternMatcher.usbCamName [OptionalField]; PLC yazimi IsConnected korumali. StartMeasurement.FindUsbCamera + PatternSearchUsb (piCam null ise).
- FormPatternProperty: listede USB kameralar, ShowPatternCamera, Trig./Define/OK/secim USB dallari.
- NewReferenceForm: PolishNewReference (dashboard stili), sekmeler Accent/Raised, kutucuk 72x76 simge 46, arac alani 2 sira, pBoxProfile yuksekligi arttirildi (genislik ayni: alt siyah bant).
- Build 0 hata. Commit 5c1cad0.

### 2026-12-05 - v0.9.0 Yeni Referans USB kamera

- NewReferenceForm.cs: pBoxProfile_Paint_1'e SelectedCamera dali (getImage klon, Resize, using). btnSaveImage USB kamerayi kaydeder, goruntu yoksa uyarir. btnExecute gizli (kod duruyor), arac alani Execute'un yerine uzadi.
- Form1.cs: New Reference acilisinda USB kamera icin imageScale/scale.
- docs/INCELEME: 3-5 (giderildi), 3-6 (kenar bulma araci; Execute aracin altina eklenti). Pano listesi guncellendi.
- Build 0 hata. Commit 0bf8378.

### 2026-12-05 - v0.8.1 Arac sekmesi duzeni

- NewReferenceForm.cs: MirrorButton(btnRoi, btnRoi_Click) Tanima'da kopya (renk/Enabled yansir). btnMeasure 'Sonuc Ekle' Tanima'da, Enabled pnlMetrology'ye bagli. btnAddCMD 'Komut Ekle' Akis/Cikti'da.
- Build 0 hata, ekranda denendi. Commit 10e78cb.

### 2026-12-05 - v0.8.0 Yeni Referans arac sekmeleri

- NewReferenceForm.cs: BuildToolTabs; 32 dugme 5 sekmede (Geometri=pnlMetrology, Tanima, 3D/Lazer, Akis/Cikti, Araclar). Kutucuk: simge + ad; ada tiklama PerformClick. lastToolTab statik. panel1 ve label6 gizli. ToolTabButton odak/varsayilan cercevesi cizmez.
- Build 0 hata, ekran goruntusuyle dogrulandi. Commit b3a6091.

### 2026-12-04 - v0.7.6 Gain 0 dB

- Camera.cs Init: Gain Auto kapali, Gain degeri 0 dB (Range ise min). Kamera sokup takilinca gain degismesin.
- Build 0 hata, program acildi. Commit a44b8b1.

### 2026-12-04 - Inceleme raporu (kod degisikligi yok)

- docs/INCELEME_2026-12-04.md: 34 bulgu, 7 faz. Kritik: MIL hic baslatilmiyor (MilAllocate cagrilmiyor);
  PLC bagli degilken RunAll sonuc kismi plc.Write'ta (StartMeasurement:728) dusuyor; acilista PLC yoksa
  CheckProfinetAsync return edip bir daha baglanmiyor.
- ORTAK_CALISMA.md'ye "Yapilabilecek isler" bolumu eklendi.

### v0.7.5 (2026-12-04) - Sensor ayarlari: kamera dali, Device Properties, Auto Exposure

- SettingSensorForm.cBoxCameras_SelectedIndexChanged: Config.conf.cameraInfos dali eklendi (alanlar + btnCam1DevProperties).
- btnCam1DevProperties_Click: ShowPropertyDialog sonrasi Camera.ReadCameraExposure -> camInfo.exposureTime + SaveConfigurations.
- Camera.Init: VCDID_Exposure/VCDElement_Auto switch = false.

### v0.7.4 (2026-12-04) - HDR Fusion Coverage

- hdrFusionCoverage 0..1 oran (UI varsayilanlari 0.05/0.5); Config.cs varsayilani ve Config.cfg 0.5. Sadece MIL yolu kullanir.

### v0.7.3 (2026-12-04) - HDR kare sirasi, varsayilan ayar, sure, cokme

- DMM 37UX: ExposureTime 1 kare gecikmeli uygulanir. GetHdrImageCore pozlamayi bir kare onden yazar, ilk kareyi atar;
  GrabTriggeredFrame totalFrames sayaciyla kendi karesini bekler. hdrBusy (Interlocked) ile paralel HDR engellenir.
- Pozlamalar geometrik (lo*(hi/lo)^t). Config varsayilan: hdrImageSize 5, 0.0025-0.04 s, fusion 50; Config.cfg da guncellendi.
- Run Info: "HDR: n poz, toplam X ms (cekim + birlestirme)". Olcum: ~520 ms cekim + ~340 ms birlestirme.
- getImage/getHdrImage: alan bir kez okunup Clone + GC.KeepAlive (cvextern AV cokmesi); paint kopyayi using ile tutar.

### v0.7.2 (2026-12-04) - HDR Trig (OpenCV), Live varsayilan kapali

- Camera.GetHdrImage: StartMeasurement.MilSystem == M_NULL ise FuseHdrOpenCv (OpenCvSharp MergeMertens,
  gri 8 bit -> 32F -> x255 8 bit). MIL hic baslatilmiyor (MilAllocate cagrilmiyor) ve bu PC'de kurulu degil.
- FormInitialize.InitTisCameras: deviceTrigger: true (acilista Cam Live kapali).
- DahsBoardForm: Live acikken Trig pasif (UpdateLiveToggleIcon), basilirsa run info uyarisi; Trig gorevi try/catch,
  bitince pBoxCameraImage.Invalidate.
- Dosyalar: Camera.cs, DahsBoardForm.cs, FormInitialize.cs, AssemblyInfo.cs, Config.cfg. Build 0 hata; gercek kamera testi.

### v0.7.1 (2026-12-04) - TIS Trig/Live

- Camera.SetTriggerSwitch: LiveVideoRunning ise LiveStop -> TriggerMode.Switch -> LiveStart (DMM 37UX canli akista VCD set hatasi).
- DahsBoardForm: UpdateLiveToggleIcon (live = online && !deviceTriggerEnable); Trig canlidaysa once DeviceTriggerEnable;
  Trig sonrasi refreshDashBoardImage; tmrPBRefresher SelectedCamera canlida frameCounter degisince Invalidate.
- Test yontemi: SiLite yonetici calistigi icin tiklama testi `Start-Process powershell -Verb RunAs` + UIA (AutomationId = hwnd)
  + PostMessage BM_CLICK (SendMessage MessageBox'ta kilitlenir).

### v0.7.0 (2026-12-04) - TIS USB kamera baslatma

- Kok neden: Camera.Init ve listCameras.Add kodda hic cagrilmiyordu (ILSpy ciktisinda da yok). Config.conf.cameraInfos doluyordu.
- FormInitialize.InitTisCameras (internal static): directShowCam olmayan her CamInfo icin Camera + Init(format "Y800 (WxH)", flipVertical)
  -> listCameras. Form1_Load basinda cagrilir (UpdateErrorInfo Form1.lblRunInfo istedigi icin FormInitialize_Shown'da DEGIL).
- Camera.Init: icCamera.CreateControl() + LiveDisplay=false (forma eklenmeyen ICImagingControl).
- DahsBoardForm.SetCameraSize: listCameras isimleri en basta; SelectedCamera yoksa ilk online kamera secilir.
- Dogrulandi: DMM 37UX178-ML seri 47320454, 3072x2048 Y800, 25 FPS.

### v0.6.0 (2026-12-03) - Shift_Z

- DahsBoardForm: public lblShiftZ (kodla eklenir, AddShiftZLabel), X/Y/Z/RZ 25 px aralik, sag kenar hizali.
- DataExport: lblShiftRZ yazilan 3 yerde once lblShiftZ = zValue (robot listesi yolunda list3[0].tZ).

### v0.5.5 (2026-12-03) - Referans kopyalama simgesi

- btnSaveAsReference (mevcut kopyalama: DeepCloneReference + CopyReferenceDataFiles) Text bos, icons8_Save_100px
  (DFF0FE dolgu calisma aninda seffaf), Edit'in yanina; cbSelectReference -35 px, Refresh/Edit -35 px.
- DisabledLook.Attach: SaveAs, Edit, Del. Form1 yetki switch'inde SaveAs da Edit/Del ile birlikte.
- Not: BackColor atamak UseVisualStyleBackColor'u false yapar (zemin koyulasti) -> atama yapma.

### v0.5.4 - Anahtar kutulari kaldirildi

- Kucuk kontrollerde Region yuvarlatma tirtikli gorunuyor (kullanici begenmedi): toggle dugmeleri Flat + BorderSize 0 + zemin rengi.
  Kural: ~30 px alti kutularda Region ile yuvarlatma yapma; ya kutuyu kaldir ya keskin birak. ComboBox yuvarlatilmaz.

### v0.5.3 - Yuvarlak koseler

- Rounded.cs: Apply(control, radius, border func, corners, width) -> BorderStyle None, Region (SizeChanged'de yenilenir),
  Paint'te AA kenar. ApplyGroupBox: Clear + yuvarlak kenar + baslik. Olculer Card 8 / Button 6 / Small 4.
- Form1.ApplyRoundedCorners (pnlMenu + menu dugmeleri: secili = FlatStyle.Flat -> Theme.Accent 2px), DahsBoardForm.ApplyRoundedCorners.
- pnlMain BorderStyle None. Not: pnlMenu.Controls'a Button disi kontrol EKLEME (Form1'de foreach (Button ...) cast var).

### v0.5.2 - Ana ekran duzenleme

- DahsBoardForm.SetResultBar(text, ResultKind{Idle,Go,NoGo,NotFound}): InvokeRequired ise BeginInvoke. Update/ResetResultBar ve
  StartMeasurement.ShowResult bunu kullanir. Bekleme metni "Olcum bekleniyor" ("<<!>>" ile karsilastiran kod yok).
- PolishDashboard: sekmeler Theme.Accent/Raised (StyleResultTabs, click'lerde LimeGreen yerine), referans detay yazilari 12pt
  ve anahtar ortasina hizali, Trig/>>/Save As Theme.Raised, combobox Flat + Theme.Sunken.

### v0.5.1 - Durum paneli yeniden cizim

- Form1: label2-6 ve pnlProfinet*/pnlDlServerReady gizli (Handle once olusturulur, Invoke calissin);
  BackColorChanged -> panel1.Invalidate; panel1.Paint'te DURUM basligi + 4 satir karti. Haberlesme: son 2 sn yesil gorulduyse Bagli.
  DL Server cift tik panel1.DoubleClick ile korunur. 500 ms Timer yeniler.

### v0.5.0 - Sayac cubugu, durum paneli, exe bilgileri

- DahsBoardForm.LayoutCycleInfo: degerler Segoe UI 15.75, basliklar 14.25; genislikler TextRenderer ile olculur,
  Toplam/Go/NoGo "999999" sigar; grup bosluklari pnlCycleInfo genisligine dagitilir (eski yerlesim tasiyordu).
- Form1.StyleStatusPanel: label2 "Haberlesme", label5 "Cihaz Hazir", label4+pnlProfinetMakeHome gizli;
  LED paneller Region ile hap sekli + Paint'te cerceve; tooltip aciklamalari.
- AssemblyInfo: Title/Product/Trademark "Akim Vision", Company "Akim Metal".
- KARAR: AssemblyName/namespace SiLite kalir - Config.cfg ikili (SiLite tur adlari iceriyor); SQL GSV_* ve SSH gsv dis sistem.

### v0.4.0 - Tema paletleri, PLC arka planda, uygulama simgesi

- Theme.cs: renkler artik property; `Palettes` (lacivert, grafit, grafit-mavi, komur), static ctor exe yanindaki
  tema.txt'yi okur, varsayilan grafit-mavi. RoyalBlue -> `Theme.Accent`. BrandBlue sabitleri duruyor.
- Communication ctor: InitProfiNet Task.Run ile; Thread.Sleep(1000) yalniz seri port acilinca.
  InitProfiNet Interlocked kilitli (Form1 yeniden baglanma dongusuyle cakismasin), govde InitProfiNetCore.
- AkimVision.ico (16-256, PNG girdili) + csproj ApplicationIcon; Form1.Icon = ExtractAssociatedIcon.
- FormInitialize: DWMWA_WINDOW_CORNER_PREFERENCE=ROUND + DWMWA_BORDER_COLOR; basarisizsa eski Region.
- docs/tasarim/: tema ve acilis ekrani goruntuleri + README.
- Olcum: ana pencere ~1 sn'de (onceden ~23 sn, PLC zaman asimi).

### v0.3.3 - Baslik hizasi, sifirlama simgesi, pencere surukleme

- BrandHeader: surum etiketi sag ust, baslik + alt yazi logonun sagindaki sutunda ortali; Cursor = SizeAll.
- btnResetCounters: Text bos, Paint'te yay + ok ucu cizilir (font glifi kayiyordu).
- Form1: FormBorderStyle None oldugu icin surukleme yoktu; brandHeader/Form1/pnlInfo/panel1 MouseDown ->
  ReleaseCapture + WM_NCLBUTTONDOWN(HTCAPTION).
- Not: program aciksa MSBuild exe'yi kopyalayamaz (MSB3027); once SiLite kapatilmali.

### v0.3.2 - Baslik alt yazisi

- BrandHeader: "OLCUM SISTEMLERI" yerine "Endustriyel goruntu isleme / ve olcum sistemleri" (acilis ekraniyla ayni metin), surum etiketi 2. satirin saginda.

### v0.3.1 - Alt cubuk CPU/RAM kaldirildi

- Form1_Load: updateFreeRam BackgroundWorker baslatilmiyor; `HideOldCpuRamIndicators` 8 kontrolu gizler,
  lblRunInfo genisler. updateFreeRam_DoWork/UpdateRamSize/UpdateCpuUsage kodda duruyor (kullanilmiyor).
- Build 0 hata. Ekran goruntusu: PrintWindow ile (pencere onde olmasa da) alinabiliyor.

### v0.3.0 - Baslik paneli, sayac sifirlama, pasif dugmeler

- `BrandHeader.cs` (yeni Control, OnPaint): logo, "Akim Vision", surum, CPU (Processor/_Total),
  GPU (WMI Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine, engtype_3D, kart basina toplam),
  RAM (PerformanceInfo), KAYNAK (GetGuiResources USER/GDI). Olcumler ThreadPool'da, 1.5 sn.
  7000 uyari / 8500 kritik -> Run Info + Logs\kaynak_log.txt. Form1 ctor'da pBoxLogo yerine eklenir.
  "PerformanceCounter 'GPU Engine'" bu PC'de "Kategori yok" verdi; WMI calisiyor.
- 10000'de kapanma: Windows USERProcessHandleQuota (10000). Kodda kapatan satir yok.
  Sonuc formlari (DisposeTrackedFormResults) ve adim formlari (ClearProgramStepForms) serbest birakiliyor.
  DIKKAT: program adim formlari (FormPosition vb.) ayni zamanda Feature nesnesi; pnlProg.Controls.Clear()
  sonrasi ayni nesneler geri ekleniyor -> onlari Dispose ETME.
- DahsBoardForm: `btnResetCounters` (kodla eklenir, pnlCycleInfo sag uc), etiketler sola kaydirildi.
- `DisabledLook.cs`: BackgroundImage'li Button pasifken gri/%30 resim; NewReferenceForm ctor'da ApplyTree.
- Acilis logosu: yuksek kaliteli kure-A (573x438, seffaf), oran korunarak cizilir.
- Build 0 hata. Baslik + sayac cubugu ekran goruntusuyle dogrulandi.

### v0.2.0 - Yeni acilis ekrani

- AKM Vision (buslu5757) `gsvapp/splash.py` tasarimi WinForms'a uyarlandi: 560x380, yuvarlak kose,
  #22252b->#15171b gecis, AKM ikonu (`Resources/AkimVision_Ikon.png`, AKM'nin `assets/logo.png`),
  "Akim Vision", alt yazi, sag ustte surum, mavi gecisli cubuk + adim metni. Tumu OnPaint (Theme etkilemez).
- Yukleme adimlari `Program.Main`'den `FormInitialize_Shown`'a tasindi (sira ayni).
  `Form1_Load` icinden `FormInitialize.Report(yuzde, metin)` ile ilerleme bildirilir.
  `DisableProcessWindowsGhosting` eklendi. DoEvents kullanilmaz (yalniz Refresh).
- Degisen: FormInitialize.cs/.Designer.cs, Program.cs, Form1.cs, AssemblyInfo.cs (0.2.0.0), Resources.resx/.Designer.cs, SiLite.csproj
- Build: 0 hata. Gercek acilista ekran goruntusu alindi. Olcum: ~20 sn "PLC baglantisi kuruluyor" (Communication.CreateAsSingleton).

### AI hafiza sistemi kuruldu

- Eklenenler: `CLAUDE.md`, `.ai/`, `.gitignore`
- Kaynak: https://github.com/omeryilmaz92/AI_Kit
- Proje bilgileri OKUBENI.txt ve DEGISIKLIKLER_2026-12-01.txt'den dolduruldu.
- Git deposu olusturuldu (bin/obj/.vs haric).
- Build/Test: calistirilmadi (kod degismedi)


