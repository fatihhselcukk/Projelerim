"""Akim Vision (SiLite) - yapay zeka model dosyalarini uretir.

Bir kez calistirilir; cikti SiLite_Kaynak/SiLite/bin/x64/Debug/Models/ai/ altina yazilir ve
depoya girer. SiLite calisirken Python GEREKMEZ (modeller C# icinden ONNX Runtime 1.20.1 ile calisir).

Kurulum (Windows):
    py -3.12 -m venv %LOCALAPPDATA%\\AkimVisionAI\\venv
    %LOCALAPPDATA%\\AkimVisionAI\\venv\\Scripts\\pip install torch torchvision --index-url https://download.pytorch.org/whl/cpu
    %LOCALAPPDATA%\\AkimVisionAI\\venv\\Scripts\\pip install onnx onnxscript onnxruntime==1.20.1 rapidocr-onnxruntime
Calistirma:
    %LOCALAPPDATA%\\AkimVisionAI\\venv\\Scripts\\python -I tools\\ai\\export_models.py

Uretilenler:
    patchcore_backbone.onnx  gri goruntu [N,1,256,256] (0..255) -> yama ozellikleri [N,384,32,32]
                             ResNet18 (torchvision, ImageNet agirliklari) layer2 + layer3, 3x3 komsuluk ortalamasi
    knn_min_dist.onnx        query [N,D], bank [M,D] -> her query satirinin banka en yakin Oklid uzakligi [N]
    ocr_det.onnx, ocr_rec.onnx, ocr_cls.onnx   PaddleOCR PP-OCRv4 (Apache-2.0, RapidOCR paketinden kopya)
"""
import os
import shutil
import sys

import numpy as np
import onnx
import torch
import torch.nn as nn
import torch.nn.functional as F
import torchvision

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "SiLite_Kaynak", "SiLite", "bin", "x64", "Debug", "Models", "ai")
OPSET = 17          # ONNX Runtime 1.20.1 opset 21'e kadar okur
IR_VERSION = 8      # ORT 1.20.1 en fazla IR 10 okur; 8 her yerde guvenli
IMG = 256


class PatchCoreBackbone(nn.Module):
    """Gri goruntuden PatchCore yama ozellikleri."""

    def __init__(self):
        super().__init__()
        m = torchvision.models.resnet18(weights=torchvision.models.ResNet18_Weights.IMAGENET1K_V1)
        self.stem = nn.Sequential(m.conv1, m.bn1, m.relu, m.maxpool)
        self.layer1, self.layer2, self.layer3 = m.layer1, m.layer2, m.layer3
        self.register_buffer("mean", torch.tensor([0.485, 0.456, 0.406]).view(1, 3, 1, 1))
        self.register_buffer("std", torch.tensor([0.229, 0.224, 0.225]).view(1, 3, 1, 1))

    def forward(self, image):                       # [N,1,H,W], 0..255
        x = image / 255.0
        x = x.expand(-1, 3, -1, -1)
        x = (x - self.mean) / self.std
        x = self.stem(x)
        x = self.layer1(x)
        f2 = self.layer2(x)                         # [N,128,H/8,W/8]
        f3 = self.layer3(f2)                        # [N,256,H/16,W/16]
        f2 = F.avg_pool2d(f2, 3, 1, 1)              # yerel komsuluk (PatchCore)
        f3 = F.avg_pool2d(f3, 3, 1, 1)
        f3 = F.interpolate(f3, size=f2.shape[-2:], mode="bilinear", align_corners=False)
        return torch.cat([f2, f3], dim=1)           # [N,384,H/8,W/8]


class KnnMinDist(nn.Module):
    def forward(self, query, bank):                 # [N,D], [M,D]
        q2 = (query * query).sum(dim=1, keepdim=True)          # [N,1]
        b2 = (bank * bank).sum(dim=1).unsqueeze(0)             # [1,M]
        d2 = q2 - 2.0 * query @ bank.t() + b2                  # [N,M]
        return torch.sqrt(torch.clamp(d2.min(dim=1).values, min=0.0))


def export(model, args, path, input_names, output_names, dynamic_axes):
    model.eval()
    with torch.no_grad():
        torch.onnx.export(model, args, path, opset_version=OPSET, input_names=input_names,
                          output_names=output_names, dynamic_axes=dynamic_axes, dynamo=False)
    m = onnx.load(path)
    m.ir_version = IR_VERSION
    onnx.checker.check_model(m)
    onnx.save(m, path)
    print("yazildi:", os.path.relpath(path, ROOT), os.path.getsize(path) // 1024, "KB")


def verify():
    import onnxruntime as ort
    print("onnxruntime", ort.__version__)
    s = ort.InferenceSession(os.path.join(OUT, "patchcore_backbone.onnx"), providers=["CPUExecutionProvider"])
    img = (np.random.rand(2, 1, IMG, IMG) * 255).astype(np.float32)
    emb = s.run(None, {"image": img})[0]
    ref = PatchCoreBackbone().eval()(torch.from_numpy(img)).detach().numpy()
    print("backbone", emb.shape, "max fark", float(np.abs(emb - ref).max()))
    k = ort.InferenceSession(os.path.join(OUT, "knn_min_dist.onnx"), providers=["CPUExecutionProvider"])
    q = np.random.rand(50, 384).astype(np.float32)
    b = np.random.rand(300, 384).astype(np.float32)
    d = k.run(None, {"query": q, "bank": b})[0]
    ref = np.sqrt(((q[:, None, :] - b[None, :, :]) ** 2).sum(-1)).min(1)
    print("knn", d.shape, "max fark", float(np.abs(d - ref).max()))


def main():
    os.makedirs(OUT, exist_ok=True)
    export(PatchCoreBackbone(), (torch.zeros(1, 1, IMG, IMG),), os.path.join(OUT, "patchcore_backbone.onnx"),
           ["image"], ["embedding"], {"image": {0: "n"}, "embedding": {0: "n"}})
    export(KnnMinDist(), (torch.zeros(4, 384), torch.zeros(8, 384)), os.path.join(OUT, "knn_min_dist.onnx"),
           ["query", "bank"], ["min_dist"], {"query": {0: "n"}, "bank": {0: "m"}, "min_dist": {0: "n"}})

    import rapidocr_onnxruntime
    src = os.path.join(os.path.dirname(rapidocr_onnxruntime.__file__), "models")
    for name, dst in [("ch_PP-OCRv4_det_infer.onnx", "ocr_det.onnx"),
                      ("ch_PP-OCRv4_rec_infer.onnx", "ocr_rec.onnx"),
                      ("ch_ppocr_mobile_v2.0_cls_infer.onnx", "ocr_cls.onnx")]:
        shutil.copyfile(os.path.join(src, name), os.path.join(OUT, dst))
        print("kopyalandi:", dst)
    verify()


if __name__ == "__main__":
    sys.exit(main())
