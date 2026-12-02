using System;
using System.Collections.Generic;
using OpenCvSharp;
using ZXing.Common;

namespace SiLite
{
    /// <summary>
    /// Fallback Data Matrix reader for codes the ZXing detector cannot locate
    /// (tight quiet zone, ink spread, low contrast). It finds the code blob,
    /// straightens it, samples the module grid directly and hands the bits to
    /// ZXing's Reed-Solomon Data Matrix decoder, so a wrong read is rejected
    /// by error correction instead of being returned.
    /// </summary>
    internal static class DataMatrixGridDecoder
    {
        // Data Matrix ECC200 symbol sizes as (rows, cols)
        private static readonly int[][] Sizes =
        {
            new[] { 10, 10 }, new[] { 12, 12 }, new[] { 14, 14 }, new[] { 16, 16 }, new[] { 18, 18 },
            new[] { 20, 20 }, new[] { 22, 22 }, new[] { 24, 24 }, new[] { 26, 26 }, new[] { 32, 32 },
            new[] { 36, 36 }, new[] { 40, 40 }, new[] { 44, 44 }, new[] { 48, 48 }, new[] { 52, 52 },
            new[] { 8, 18 }, new[] { 8, 32 }, new[] { 12, 26 }, new[] { 12, 36 }, new[] { 16, 36 }, new[] { 16, 48 }
        };

        private const double MinFinderRatio = 0.85;

        public static string Decode(Mat gray, Action<string> log = null)
        {
            if (gray == null || gray.Empty() || gray.Type() != MatType.CV_8UC1)
            {
                return null;
            }

            string text = SampleAndDecode(gray, log, "roi");
            if (text != null)
            {
                return text;
            }

            RotatedRect blob;
            if (!FindCodeBlob(gray, out blob))
            {
                log?.Invoke("grid: kod bölgesi bulunamadı");
                return null;
            }

            float angle = blob.Angle;
            while (angle > 45f) angle -= 90f;
            while (angle < -45f) angle += 90f;
            log?.Invoke("grid: blob " + (int)blob.Size.Width + "x" + (int)blob.Size.Height + " açı=" + angle.ToString("0.0"));

            // try the straightened blob with both rotation signs (OpenCV angle conventions differ across versions)
            var angles = Math.Abs(angle) < 0.5f ? new[] { 0f } : new[] { angle, -angle };
            foreach (float a in angles)
            {
                using (Mat straight = Straighten(gray, blob, a))
                {
                    if (straight == null)
                    {
                        continue;
                    }
                    text = SampleAndDecode(straight, log, "açı " + a.ToString("0.0"));
                    if (text != null)
                    {
                        return text;
                    }
                }
            }
            return null;
        }

        private static bool FindCodeBlob(Mat gray, out RotatedRect best)
        {
            best = default(RotatedRect);
            using (Mat bin = new Mat())
            using (Mat closed = new Mat())
            {
                Cv2.Threshold(gray, bin, 0, 255, ThresholdTypes.Otsu | ThresholdTypes.BinaryInv);
                int k = Math.Max(3, (Math.Min(gray.Width, gray.Height) / 30) | 1);
                using (Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(k, k)))
                {
                    Cv2.MorphologyEx(bin, closed, MorphTypes.Close, kernel);
                }
                Point[][] contours;
                HierarchyIndex[] hierarchy;
                Cv2.FindContours(closed, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
                double minArea = gray.Width * gray.Height * 0.02;
                double bestScore = 0;
                bool found = false;
                foreach (Point[] c in contours)
                {
                    double area = Cv2.ContourArea(c);
                    if (area < minArea)
                    {
                        continue;
                    }
                    RotatedRect rr = Cv2.MinAreaRect(c);
                    double w = Math.Max(rr.Size.Width, rr.Size.Height);
                    double h = Math.Min(rr.Size.Width, rr.Size.Height);
                    if (h < 8 || w / h > 4.5)
                    {
                        continue;
                    }
                    double fill = area / (w * h);
                    double score = area * fill;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = rr;
                        found = true;
                    }
                }
                return found;
            }
        }

        private static Mat Straighten(Mat gray, RotatedRect blob, float angle)
        {
            using (Mat rot = Cv2.GetRotationMatrix2D(blob.Center, angle, 1.0))
            {
                Mat rotated = new Mat();
                Cv2.WarpAffine(gray, rotated, rot, gray.Size(), InterpolationFlags.Linear, BorderTypes.Replicate);
                double m00 = rot.At<double>(0, 0), m01 = rot.At<double>(0, 1), m02 = rot.At<double>(0, 2);
                double m10 = rot.At<double>(1, 0), m11 = rot.At<double>(1, 1), m12 = rot.At<double>(1, 2);
                double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
                foreach (Point2f p in blob.Points())
                {
                    double x = m00 * p.X + m01 * p.Y + m02;
                    double y = m10 * p.X + m11 * p.Y + m12;
                    minX = Math.Min(minX, x); maxX = Math.Max(maxX, x);
                    minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
                }
                double margin = Math.Max(4, 0.06 * Math.Max(maxX - minX, maxY - minY));
                int x0 = Math.Max(0, (int)(minX - margin));
                int y0 = Math.Max(0, (int)(minY - margin));
                int x1 = Math.Min(rotated.Width, (int)Math.Ceiling(maxX + margin));
                int y1 = Math.Min(rotated.Height, (int)Math.Ceiling(maxY + margin));
                if (x1 - x0 < 10 || y1 - y0 < 10)
                {
                    rotated.Dispose();
                    return null;
                }
                Mat crop = new Mat(rotated, new Rect(x0, y0, x1 - x0, y1 - y0)).Clone();
                rotated.Dispose();
                return crop;
            }
        }

        private static string SampleAndDecode(Mat gray, Action<string> log, string label)
        {
            int w = gray.Width, h = gray.Height;
            byte[] g = new byte[w * h];
            using (Mat cont = gray.IsContinuous() ? null : gray.Clone())
            {
                System.Runtime.InteropServices.Marshal.Copy((cont ?? gray).Data, g, 0, g.Length);
            }

            int th = Otsu(g);
            int minDark = Math.Max(3, Math.Min(w, h) / 40);
            int x0 = -1, x1 = -1, y0 = -1, y1 = -1;
            for (int x = 0; x < w; x++)
            {
                int c = 0;
                for (int y = 0; y < h; y++) if (g[y * w + x] < th) c++;
                if (c >= minDark) { if (x0 < 0) x0 = x; x1 = x; }
            }
            for (int y = 0; y < h; y++)
            {
                int c = 0;
                for (int x = 0; x < w; x++) if (g[y * w + x] < th) c++;
                if (c >= minDark) { if (y0 < 0) y0 = y; y1 = y; }
            }
            if (x0 < 0 || y0 < 0)
            {
                return null;
            }
            int bw = x1 - x0 + 1, bh = y1 - y0 + 1;
            double aspect = (double)bw / bh;
            var decoder = new ZXing.Datamatrix.Internal.Decoder();

            foreach (int[] size in Sizes)
            {
                for (int flip = 0; flip < (size[0] == size[1] ? 1 : 2); flip++)
                {
                    int rows = flip == 0 ? size[0] : size[1];
                    int cols = flip == 0 ? size[1] : size[0];
                    if (Math.Abs(aspect / ((double)cols / rows) - 1.0) > 0.25)
                    {
                        continue;
                    }
                    double mw = bw / (double)cols, mh = bh / (double)rows;
                    if (mw < 2.5 || mh < 2.5)
                    {
                        continue;
                    }
                    bool[,] m = Sample(g, w, h, th, x0, y0, mw, mh, rows, cols);
                    bool[,] cur = m;
                    for (int k = 0; k < 4; k++)
                    {
                        foreach (bool[,] cand in new[] { cur, Mirror(cur) })
                        {
                            int r = cand.GetLength(0), c = cand.GetLength(1);
                            if (r > c)
                            {
                                continue; // standard orientation of rectangular symbols is landscape
                            }
                            int score = FinderScore(cand);
                            if (score < MinFinderRatio * 2 * (r + c))
                            {
                                continue;
                            }
                            var bm = new BitMatrix(c, r);
                            for (int y = 0; y < r; y++)
                                for (int x = 0; x < c; x++)
                                    if (cand[y, x]) bm[x, y] = true;
                            try
                            {
                                var res = decoder.decode(bm);
                                if (res != null && !string.IsNullOrEmpty(res.Text))
                                {
                                    log?.Invoke("grid OK (" + label + ") " + r + "x" + c + " finder=" + score + "/" + (2 * (r + c)) + " düzeltilen hata=" + res.ErrorsCorrected);
                                    return res.Text;
                                }
                            }
                            catch (Exception)
                            {
                                // checksum / format error: wrong size or orientation, keep trying
                            }
                        }
                        cur = Rotate(cur);
                    }
                }
            }
            log?.Invoke("grid fail (" + label + ") bbox=" + bw + "x" + bh + " otsu=" + th);
            return null;
        }

        private static bool[,] Sample(byte[] g, int w, int h, int th, int x0, int y0, double mw, double mh, int rows, int cols)
        {
            var m = new bool[rows, cols];
            int rx = Math.Max(1, (int)(mw * 0.2)), ry = Math.Max(1, (int)(mh * 0.2));
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    int cx = (int)(x0 + (c + 0.5) * mw), cy = (int)(y0 + (r + 0.5) * mh);
                    int dark = 0, total = 0;
                    for (int yy = cy - ry; yy <= cy + ry; yy++)
                    {
                        if (yy < 0 || yy >= h) continue;
                        for (int xx = cx - rx; xx <= cx + rx; xx++)
                        {
                            if (xx < 0 || xx >= w) continue;
                            total++;
                            if (g[yy * w + xx] < th) dark++;
                        }
                    }
                    m[r, c] = dark * 2 > total;
                }
            }
            return m;
        }

        // standard orientation: solid left column + bottom row, alternating top row + right column
        private static int FinderScore(bool[,] m)
        {
            int rows = m.GetLength(0), cols = m.GetLength(1), s = 0;
            for (int r = 0; r < rows; r++)
            {
                if (m[r, 0]) s++;
                if (m[r, cols - 1] == ((rows - 1 - r) % 2 == 0)) s++;
            }
            for (int c = 0; c < cols; c++)
            {
                if (m[rows - 1, c]) s++;
                if (m[0, c] == (c % 2 == 0)) s++;
            }
            return s;
        }

        private static bool[,] Rotate(bool[,] m)
        {
            int rows = m.GetLength(0), cols = m.GetLength(1);
            var r = new bool[cols, rows];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    r[x, rows - 1 - y] = m[y, x];
            return r;
        }

        private static bool[,] Mirror(bool[,] m)
        {
            int rows = m.GetLength(0), cols = m.GetLength(1);
            var r = new bool[rows, cols];
            for (int y = 0; y < rows; y++)
                for (int x = 0; x < cols; x++)
                    r[y, cols - 1 - x] = m[y, x];
            return r;
        }

        private static int Otsu(byte[] g)
        {
            var hist = new int[256];
            foreach (byte b in g) hist[b]++;
            long total = g.Length, sum = 0;
            for (int i = 0; i < 256; i++) sum += (long)i * hist[i];
            long sumB = 0, wB = 0;
            double best = -1;
            int th = 128;
            for (int t = 0; t < 256; t++)
            {
                wB += hist[t];
                if (wB == 0) continue;
                long wF = total - wB;
                if (wF == 0) break;
                sumB += (long)t * hist[t];
                double mB = (double)sumB / wB, mF = (double)(sum - sumB) / wF;
                double v = (double)wB * wF * (mB - mF) * (mB - mF);
                if (v > best) { best = v; th = t + 1; }
            }
            return th;
        }
    }
}
