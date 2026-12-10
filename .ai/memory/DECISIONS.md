# Akim Vision (SiLite) - Teknik Kararlar

Yeni teknik kararlar en uste eklenir.

### 2026-12-10 - Acik kaynak yapay zeka: ONNX Runtime + PatchCore + PaddleOCR

- Baglam: Anomali ve OCR araclari arayuzde vardi ama calismiyordu (anomali: Python/localhost:5000 stub; OCR: Tesseract, tessdata yok). Kullanici acik kaynak yapay zeka ve SiLite icinden ogretme istedi (anomali, nesne sayma, OCR).
- Secenekler: Python sunucusu (eski yol) | OpenCV DNN | ONNX Runtime (C#). Anomali: PatchCore | egitimli siniflandirici. OCR: Tesseract | PaddleOCR. Algilama: Ultralytics YOLO | RT-DETR/D-FINE/YOLOX | ornekle eslestirme.
- Karar: ONNX Runtime 1.20.1 CPU, C# icinden (bin'de zaten vardi; Python ve MIL gerekmez). Anomali: PatchCore + ResNet18 (torchvision BSD, 11 MB; yalniz iyi parca ile, egitim yok, saniyede ogretme). OCR: PaddleOCR PP-OCRv4 (Apache-2.0). Nesne algilama icin Ultralytics YOLO KULLANILMAYACAK (AGPL-3.0, kapali ticari urunle uyumsuz); egitimli dedektor gerekirse Apache-2.0 modeller (RT-DETR, D-FINE, YOLOX).
- Sonuc: Modeller bin\x64\Debug\Models\ai (git'te); tools\ai\export_models.py ile yeniden uretilir. GPU (DirectML) gerekirse sonra eklenir; su an CPU yeterli (anomali ~20 ms, OCR ~200 ms).
- Geri alma kosulu: Uretim PC'sinde CPU sureleri yetmezse Microsoft.ML.OnnxRuntime.DirectML; dogruluk yetmezse WideResNet50 omurga (dosya ~100 MB, git sinirina dikkat).

## Karar Kaydi Sablonu

### YYYY-MM-DD - Karar basligi

- Baglam: TODO
- Secenekler: TODO
- Karar: TODO
- Sonuc: TODO
- Geri alma kosulu: TODO


