#nullable enable

namespace QRApp.Models;

/// <summary>
/// Menyimpan hasil decode QR Code beserta metadata.
/// </summary>
public class QRResult
{
    /// <summary>Nilai/teks yang terkandung dalam QR Code.</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>Format barcode: QR_CODE, DATA_MATRIX, dll.</summary>
    public string Format { get; set; } = string.Empty;

    /// <summary>Tipe konten: URL, Email, Phone, WiFi, vCard, Text.</summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>Waktu deteksi QR Code.</summary>
    public DateTime DetectedAt { get; set; }

    /// <summary>Koordinat sudut-sudut QR Code dalam gambar sumber.</summary>
    public System.Drawing.PointF[]? ResultPoints { get; set; }
}
