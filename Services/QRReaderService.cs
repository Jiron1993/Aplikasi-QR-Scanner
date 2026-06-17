#nullable enable

using System.Drawing;
using System.Drawing.Imaging;
using QRApp.Models;
using ZXing;
using ZXing.Common;

namespace QRApp.Services;

/// <summary>
/// Service untuk membaca/mendecode QR Code dari Bitmap menggunakan ZXing.Net.
/// </summary>
public class QRReaderService
{
    private readonly BarcodeReader<Bitmap> _reader;

    public QRReaderService()
    {
        _reader = new BarcodeReader<Bitmap>(null, bmp =>
        {
            // Konversi Bitmap ke RGBLuminanceSource
            var bitmapData = bmp.LockBits(
                new Rectangle(0, 0, bmp.Width, bmp.Height),
                ImageLockMode.ReadOnly,
                PixelFormat.Format32bppArgb);

            try
            {
                var bytes = new byte[bitmapData.Height * bitmapData.Stride];
                System.Runtime.InteropServices.Marshal.Copy(
                    bitmapData.Scan0, bytes, 0, bytes.Length);
                return new RGBLuminanceSource(bytes, bmp.Width, bmp.Height,
                    RGBLuminanceSource.BitmapFormat.BGRA32);
            }
            finally
            {
                bmp.UnlockBits(bitmapData);
            }
        }, null)
        {
            AutoRotate = true,
            Options = new DecodingOptions
            {
                TryHarder = true,
                // Fokus hanya QR_CODE untuk performa lebih cepat
                PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE },
                ReturnCodabarStartEnd = false,
                TryInverted = true
            }
        };
    }

    /// <summary>
    /// Mendecode QR Code dari sebuah Bitmap.
    /// Mengembalikan null jika tidak ada QR Code yang terdeteksi.
    /// </summary>
    public QRResult? DecodeFromBitmap(Bitmap bitmap)
    {
        try
        {
            var result = _reader.Decode(bitmap);
            if (result == null) return null;

            // Konversi ResultPoint[] ke PointF[]
            PointF[]? points = null;
            if (result.ResultPoints != null && result.ResultPoints.Length > 0)
            {
                points = result.ResultPoints
                    .Where(p => p != null)
                    .Select(p => new PointF(p.X, p.Y))
                    .ToArray();
            }

            return new QRResult
            {
                Value = result.Text ?? string.Empty,
                Format = result.BarcodeFormat.ToString(),
                ContentType = DetectContentType(result.Text ?? string.Empty),
                DetectedAt = DateTime.Now,
                ResultPoints = points
            };
        }
        catch
        {
            // Gagal decode → kembalikan null
            return null;
        }
    }

    /// <summary>
    /// Mendeteksi tipe konten dari string QR secara otomatis.
    /// </summary>
    private static string DetectContentType(string value)
    {
        if (string.IsNullOrEmpty(value))
            return "Text";

        if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return "URL";

        if (value.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
            return "Email";

        if (value.StartsWith("tel:", StringComparison.OrdinalIgnoreCase))
            return "Phone";

        if (value.StartsWith("WIFI:", StringComparison.OrdinalIgnoreCase))
            return "WiFi";

        if (value.StartsWith("BEGIN:VCARD", StringComparison.OrdinalIgnoreCase))
            return "vCard";

        return "Text";
    }
}
