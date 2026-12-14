using System.IO.Compression;
using System.IO.MemoryMappedFiles;
using ICSharpCode.Decompiler;

namespace DebugToVS.Core;

/// <summary>
/// "Tek dosya" (PublishSingleFile) yayınlanmış .NET uygulamalarının içindeki DLL ve dosyaları çıkarır.
/// </summary>
public static class BundleExtractor
{
    public static bool IsBundle(string exePath)
    {
        try
        {
            if (new FileInfo(exePath).Length < 1024) return false;
            using var mmf = MemoryMappedFile.CreateFromFile(exePath, FileMode.Open, null, 0, MemoryMappedFileAccess.Read);
            using var view = mmf.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read);
            return SingleFileBundle.IsBundle(view, out _);
        }
        catch { return false; }
    }

    /// <summary>Paketin içeriğini %LOCALAPPDATA%\DebugToVS\paketler\ altına çıkarır.</summary>
    public static (string Folder, int Count) Extract(string exePath)
    {
        var fi = new FileInfo(exePath);
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DebugToVS", "paketler",
            $"{Path.GetFileNameWithoutExtension(exePath)}_{fi.LastWriteTimeUtc:yyyyMMddHHmmss}_{fi.Length}");

        SingleFileBundle.Header header;
        using (var mmf = MemoryMappedFile.CreateFromFile(exePath, FileMode.Open, null, 0, MemoryMappedFileAccess.Read))
        using (var view = mmf.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read))
        {
            if (!SingleFileBundle.IsBundle(view, out long headerOffset))
                throw new InvalidOperationException("Tek dosya paketi değil.");
            header = SingleFileBundle.ReadManifest(view, headerOffset);
        }

        Directory.CreateDirectory(folder);
        using var fs = new FileStream(exePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        int count = 0;
        foreach (var entry in header.Entries)
        {
            string rel = entry.RelativePath.Replace('/', Path.DirectorySeparatorChar);
            string dest = Path.GetFullPath(Path.Combine(folder, rel));
            if (!dest.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) continue; // güvenlik: klasör dışına yazma
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);

            fs.Position = entry.Offset;
            using var outFile = File.Create(dest);
            if (entry.CompressedSize == 0)
            {
                CopyBytes(fs, outFile, entry.Size);
            }
            else
            {
                using var slice = new MemoryStream();
                CopyBytes(fs, slice, entry.CompressedSize);
                slice.Position = 0;
                using var deflate = new DeflateStream(slice, CompressionMode.Decompress);
                deflate.CopyTo(outFile);
            }
            count++;
        }
        return (folder, count);
    }

    static void CopyBytes(Stream src, Stream dst, long count)
    {
        var buf = new byte[81920];
        while (count > 0)
        {
            int n = src.Read(buf, 0, (int)Math.Min(buf.Length, count));
            if (n <= 0) throw new EndOfStreamException();
            dst.Write(buf, 0, n);
            count -= n;
        }
    }
}
