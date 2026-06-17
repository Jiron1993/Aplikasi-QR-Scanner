#nullable enable

using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using OpenCvSharp;

namespace QRApp.Helpers;

/// <summary>
/// Helper untuk konversi antara OpenCvSharp.Mat dan System.Drawing.Bitmap.
/// </summary>
public static class BitmapConverter
{
    /// <summary>
    /// Mengkonversi OpenCvSharp.Mat ke System.Drawing.Bitmap.
    /// Mendukung format BGR (CV_8UC3) dan BGRA (CV_8UC4).
    /// </summary>
    public static System.Drawing.Bitmap MatToBitmap(Mat mat)
    {
        ArgumentNullException.ThrowIfNull(mat);

        if (mat.Empty())
            throw new ArgumentException("Mat kosong tidak dapat dikonversi.", nameof(mat));

        // Tentukan PixelFormat berdasarkan jumlah channel
        PixelFormat pixelFormat = mat.Channels() switch
        {
            1 => PixelFormat.Format8bppIndexed,
            3 => PixelFormat.Format24bppRgb,
            4 => PixelFormat.Format32bppArgb,
            _ => throw new NotSupportedException($"Jumlah channel {mat.Channels()} tidak didukung.")
        };

        var bitmap = new System.Drawing.Bitmap(mat.Width, mat.Height, pixelFormat);

        // Konversi grayscale ke palette jika perlu
        if (mat.Channels() == 1)
        {
            var palette = bitmap.Palette;
            for (int i = 0; i < 256; i++)
                palette.Entries[i] = Color.FromArgb(i, i, i);
            bitmap.Palette = palette;
        }

        var bitmapData = bitmap.LockBits(
            new Rectangle(0, 0, bitmap.Width, bitmap.Height),
            ImageLockMode.WriteOnly,
            pixelFormat);

        try
        {
            // Salin data dari Mat ke Bitmap
            int stride = bitmapData.Stride;
            int height = mat.Height;
            int matStep = (int)mat.Step();

            unsafe
            {
                byte* src = (byte*)mat.DataPointer;
                byte* dst = (byte*)bitmapData.Scan0;

                for (int y = 0; y < height; y++)
                {
                    Buffer.MemoryCopy(src + y * matStep, dst + y * stride, stride, matStep);
                }
            }
        }
        finally
        {
            bitmap.UnlockBits(bitmapData);
        }

        return bitmap;
    }

    /// <summary>
    /// Mengkonversi System.Drawing.Bitmap ke OpenCvSharp.Mat (format BGR).
    /// </summary>
    public static Mat BitmapToMat(System.Drawing.Bitmap bitmap)
    {
        ArgumentNullException.ThrowIfNull(bitmap);

        // Pastikan format 24bpp RGB untuk konversi sederhana
        System.Drawing.Bitmap src = bitmap;
        bool needDispose = false;

        if (bitmap.PixelFormat != PixelFormat.Format24bppRgb)
        {
            src = new System.Drawing.Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format24bppRgb);
            using var g = Graphics.FromImage(src);
            g.DrawImage(bitmap, 0, 0);
            needDispose = true;
        }

        var bitmapData = src.LockBits(
            new Rectangle(0, 0, src.Width, src.Height),
            ImageLockMode.ReadOnly,
            PixelFormat.Format24bppRgb);

        Mat mat;
        try
        {
            mat = new Mat(src.Height, src.Width, MatType.CV_8UC3);
            int stride = bitmapData.Stride;
            int matStep = (int)mat.Step();

            unsafe
            {
                byte* dstPtr = (byte*)mat.DataPointer;
                byte* srcPtr = (byte*)bitmapData.Scan0;

                for (int y = 0; y < src.Height; y++)
                {
                    Buffer.MemoryCopy(srcPtr + y * stride, dstPtr + y * matStep, matStep, matStep);
                }
            }
        }
        finally
        {
            src.UnlockBits(bitmapData);
            if (needDispose) src.Dispose();
        }

        return mat;
    }
}
