#nullable enable

using System.Drawing;
using QRCoder;

namespace QRApp.Services;

/// <summary>
/// Service untuk menggenerate QR Code menggunakan library QRCoder.
/// </summary>
public class QRGeneratorService
{
    /// <summary>
    /// Menggenerate QR Code dari teks/konten yang diberikan.
    /// </summary>
    /// <param name="content">Teks atau URL yang akan di-encode.</param>
    /// <param name="size">Ukuran output gambar dalam pixel (default 250).</param>
    /// <param name="eccLevel">Level error correction (default M).</param>
    /// <returns>Bitmap berisi gambar QR Code.</returns>
    public Bitmap GenerateQR(
        string content,
        int size = 250,
        QRCodeGenerator.ECCLevel eccLevel = QRCodeGenerator.ECCLevel.M)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content, nameof(content));

        using var generator = new QRCodeGenerator();
        using var qrData = generator.CreateQrCode(content, eccLevel);
        using var qrCode = new QRCode(qrData);

        // pixelsPerModule dihitung agar output mendekati ukuran yang diinginkan
        // QR Code minimal 21 modul; kalkulasi pixelsPerModule dinamis
        int modules = (qrData.ModuleMatrix?.Count ?? 21);
        int pixelsPerModule = Math.Max(1, size / modules);

        Bitmap bmp = qrCode.GetGraphic(pixelsPerModule, Color.Black, Color.White, true);

        // Resize ke ukuran persis jika berbeda dari target
        if (bmp.Width != size || bmp.Height != size)
        {
            var resized = new Bitmap(size, size);
            using var g = Graphics.FromImage(resized);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.DrawImage(bmp, 0, 0, size, size);
            bmp.Dispose();
            return resized;
        }

        return bmp;
    }

    /// <summary>
    /// Menyimpan Bitmap QR Code ke file PNG.
    /// </summary>
    /// <param name="qrBitmap">Bitmap QR Code hasil generate.</param>
    /// <param name="filePath">Path file tujuan (harus berekstensi .png).</param>
    public void SaveToFile(Bitmap qrBitmap, string filePath)
    {
        ArgumentNullException.ThrowIfNull(qrBitmap);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath, nameof(filePath));

        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        qrBitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
    }
}
