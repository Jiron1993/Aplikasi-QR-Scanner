#nullable enable

using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Media;
using QRApp.Models;
using QRApp.Services;
using QRCoder;
using OpenCvSharp;

namespace QRApp.Forms;

public partial class MainForm : Form
{
    // ── Services ──────────────────────────────────────────────────────────
    private readonly QRReaderService _qrReader;
    private readonly QRGeneratorService _qrGenerator;
    private readonly CameraService _camera;

    // ── State ─────────────────────────────────────────────────────────────
    private int _totalDetected = 0;
    private DateTime _lastDecodeTime = DateTime.MinValue;
    private const int DecodeIntervalMs = 150;

    private CancellationTokenSource? _videoCts;
    private bool _isProcessingVideo = false;

    // ── Constructor ───────────────────────────────────────────────────────
    public MainForm()
    {
        InitializeComponent();

        _qrReader = new QRReaderService();
        _qrGenerator = new QRGeneratorService();
        _camera = new CameraService();

        // Sambung event kamera
        _camera.FrameAvailable += OnFrameAvailable;

        // Event handlers UI
        btnStartCamera.Click += BtnStartCamera_Click;
        btnStopCamera.Click += BtnStopCamera_Click;
        btnLoadImage.Click += BtnLoadImage_Click;
        btnLoadVideo.Click += BtnLoadVideo_Click;
        btnCopy.Click += BtnCopy_Click;
        btnOpenUrl.Click += BtnOpenUrl_Click;
        btnGenerate.Click += BtnGenerate_Click;
        btnSaveQR.Click += BtnSaveQR_Click;
        btnCopyQR.Click += BtnCopyQR_Click;
        lstHistory.SelectedIndexChanged += LstHistory_SelectedIndexChanged;

        FormClosing += MainForm_FormClosing;
        Load += MainForm_Load;

        UpdateStatus("Idle");
    }

    // ══════════════════════════════════════════════════════════════════════
    // CAMERA HANDLERS
    // ══════════════════════════════════════════════════════════════════════

    /// <summary>Memulai live camera capture.</summary>
    private void BtnStartCamera_Click(object? sender, EventArgs e)
    {
        try
        {
            bool started = _camera.Start(0);
            if (!started)
            {
                MessageBox.Show(
                    "Kamera tidak ditemukan. Pastikan webcam terhubung.",
                    "Error Kamera",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            SetCameraMode(true);
            UpdateStatus("Live Camera aktif");
            SetMode("Live Camera");
        }
        catch (Exception ex)
        {
            UpdateStatus($"Error: {ex.Message}");
        }
    }

    /// <summary>Menghentikan live camera.</summary>
    private void BtnStopCamera_Click(object? sender, EventArgs e)
    {
        _camera.Stop();
        SetCameraMode(false);
        ClearPreview();
        UpdateStatus("Idle");
        SetMode("Idle");
    }

    /// <summary>
    /// Dipanggil dari background thread CameraService setiap ada frame baru.
    /// Thread-safe via Invoke.
    /// </summary>
    private void OnFrameAvailable(Bitmap frameBmp)
    {
        // Decode hanya setiap 150ms untuk hemat CPU
        bool shouldDecode = (DateTime.UtcNow - _lastDecodeTime).TotalMilliseconds >= DecodeIntervalMs;

        QRResult? result = null;
        Bitmap? annotated = null;

        if (shouldDecode)
        {
            _lastDecodeTime = DateTime.UtcNow;
            result = _qrReader.DecodeFromBitmap(frameBmp);

            if (result != null)
            {
                // Gambar bounding box di frame sebelum ditampilkan
                annotated = DrawBoundingBox(frameBmp, result);
            }
        }

        Bitmap displayBmp = annotated ?? (Bitmap)frameBmp.Clone();

        // Update UI di main thread
        this.Invoke(() =>
        {
            // Update preview
            var old = picPreview.Image;
            picPreview.Image = displayBmp;
            old?.Dispose();
            frameBmp.Dispose();

            // Tampilkan hasil jika ada QR baru
            if (result != null)
            {
                ShowResult(result);
                AddToHistory(result);

                // Efek suara beep
                SystemSounds.Beep.Play();
            }
        });
    }

    // ══════════════════════════════════════════════════════════════════════
    // LOAD IMAGE
    // ══════════════════════════════════════════════════════════════════════

    private void BtnLoadImage_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Buka Gambar",
            Filter = "Gambar|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tiff|Semua File|*.*"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            var img = new Bitmap(dlg.FileName);

            // Decode QR dari gambar
            var result = _qrReader.DecodeFromBitmap(img);

            // Gambar bounding box jika ada
            Bitmap display = result != null ? DrawBoundingBox(img, result) : img;

            // Tampilkan di preview
            var old = picPreview.Image;
            picPreview.Image = display;
            old?.Dispose();
            if (result != null) img.Dispose();

            if (result != null)
            {
                ShowResult(result);
                AddToHistory(result);
                UpdateStatus($"QR ditemukan: {result.ContentType}");
            }
            else
            {
                UpdateStatus("Tidak ada QR Code ditemukan dalam gambar.");
            }

            SetMode("Gambar");
        }
        catch (Exception ex)
        {
            UpdateStatus($"Gagal membuka gambar: {ex.Message}");
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    // LOAD VIDEO
    // ══════════════════════════════════════════════════════════════════════

    private void BtnLoadVideo_Click(object? sender, EventArgs e)
    {
        if (_isProcessingVideo)
        {
            // Tombol berfungsi sebagai Stop saat video diproses
            _videoCts?.Cancel();
            return;
        }

        using var dlg = new OpenFileDialog
        {
            Title = "Buka Video",
            Filter = "Video|*.mp4;*.avi;*.mov;*.mkv;*.wmv;*.flv|Semua File|*.*"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        ProcessVideo(dlg.FileName);
    }

    /// <summary>Memproses video di background task, decode QR setiap frame.</summary>
    private void ProcessVideo(string filePath)
    {
        _videoCts = new CancellationTokenSource();
        _isProcessingVideo = true;
        var token = _videoCts.Token;

        // Ubah tombol menjadi Stop
        btnLoadVideo.Text = "⏹ Stop Video";
        btnStartCamera.Enabled = false;
        btnLoadImage.Enabled = false;
        SetMode("Video");
        UpdateStatus("Memproses video...");

        var uniqueResults = new HashSet<string>();

        Task.Run(async () =>
        {
            using var cap = new VideoCapture(filePath);
            if (!cap.IsOpened())
            {
                this.Invoke(() => UpdateStatus("Gagal membuka file video."));
                return;
            }

            int totalFrames = (int)cap.Get(VideoCaptureProperties.FrameCount);
            double fps = cap.Get(VideoCaptureProperties.Fps);
            if (fps <= 0) fps = 25;

            int frameInterval = Math.Max(1, (int)(fps / 10)); // Decode 10x per detik
            int frameIndex = 0;
            var frameTimer = new System.Diagnostics.Stopwatch();

            using var mat = new Mat();

            while (!token.IsCancellationRequested && cap.Read(mat) && !mat.Empty())
            {
                frameTimer.Restart();

                var frameBmp = Helpers.BitmapConverter.MatToBitmap(mat);
                QRResult? result = null;
                Bitmap? display = null;

                // Decode setiap N frame
                if (frameIndex % frameInterval == 0)
                {
                    result = _qrReader.DecodeFromBitmap(frameBmp);
                    if (result != null && uniqueResults.Add(result.Value))
                    {
                        display = DrawBoundingBox(frameBmp, result);
                    }
                }

                int currentFrame = frameIndex;
                var showBmp = display ?? (Bitmap)frameBmp.Clone();

                this.Invoke(() =>
                {
                    var old = picPreview.Image;
                    picPreview.Image = showBmp;
                    old?.Dispose();

                    if (totalFrames > 0)
                        UpdateStatus($"Frame {currentFrame + 1} / {totalFrames}");

                    if (result != null && uniqueResults.Contains(result.Value))
                    {
                        ShowResult(result);
                        AddToHistory(result);
                    }
                });

                frameBmp.Dispose();
                frameIndex++;

                // Throttle ke ~30 FPS untuk UI
                int elapsed = (int)frameTimer.ElapsedMilliseconds;
                int wait = (1000 / 30) - elapsed;
                if (wait > 0)
                    await Task.Delay(wait, token).ContinueWith(_ => { });
            }

            this.Invoke(() =>
            {
                string summary = token.IsCancellationRequested
                    ? "Video dihentikan."
                    : $"Video selesai. {uniqueResults.Count} QR unik ditemukan.";
                UpdateStatus(summary);
                FinishVideoProcessing();
            });
        }, token);
    }

    private void FinishVideoProcessing()
    {
        _isProcessingVideo = false;
        _videoCts?.Dispose();
        _videoCts = null;
        btnLoadVideo.Text = "🎬 Load Video";
        btnStartCamera.Enabled = true;
        btnLoadImage.Enabled = true;
        SetMode("Idle");
    }

    // ══════════════════════════════════════════════════════════════════════
    // GENERATE QR
    // ══════════════════════════════════════════════════════════════════════

    private void BtnGenerate_Click(object? sender, EventArgs e)
    {
        string input = txtGenerateInput.Text.Trim();
        if (string.IsNullOrEmpty(input))
        {
            UpdateStatus("Masukkan teks atau URL yang ingin di-generate.");
            txtGenerateInput.Focus();
            return;
        }

        try
        {
            // Parse ukuran dari ComboBox
            int size = ParseSize(cmbSize.SelectedItem?.ToString() ?? "250x250");

            // Parse ECC level
            var eccLevel = cmbErrorCorrection.SelectedItem?.ToString() switch
            {
                "L" => QRCodeGenerator.ECCLevel.L,
                "Q" => QRCodeGenerator.ECCLevel.Q,
                "H" => QRCodeGenerator.ECCLevel.H,
                _ => QRCodeGenerator.ECCLevel.M
            };

            var qrBmp = _qrGenerator.GenerateQR(input, size, eccLevel);

            // Tampilkan preview (resize ke 150x150 untuk picQRPreview)
            var preview = new Bitmap(qrBmp, new System.Drawing.Size(150, 150));

            var old = picQRPreview.Image;
            picQRPreview.Image = preview;
            old?.Dispose();

            // Simpan bitmap asli sebagai tag untuk digunakan saat Save
            picQRPreview.Tag = qrBmp;

            btnSaveQR.Enabled = true;
            btnCopyQR.Enabled = true;
            UpdateStatus($"QR berhasil digenerate ({size}x{size}px, ECC: {cmbErrorCorrection.SelectedItem})");
        }
        catch (Exception ex)
        {
            UpdateStatus($"Gagal generate QR: {ex.Message}");
        }
    }

    private static int ParseSize(string sizeText)
    {
        // Format: "250x250" → 250
        var parts = sizeText.Split('x');
        return parts.Length > 0 && int.TryParse(parts[0], out int s) ? s : 250;
    }

    // ══════════════════════════════════════════════════════════════════════
    // COPY / URL / SAVE HANDLERS
    // ══════════════════════════════════════════════════════════════════════

    /// <summary>Salin hasil decode ke clipboard.</summary>
    private void BtnCopy_Click(object? sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtResult.Text))
        {
            Clipboard.SetText(txtResult.Text);
            UpdateStatus("Teks disalin ke clipboard.");
        }
    }

    /// <summary>Buka URL di browser default.</summary>
    private void BtnOpenUrl_Click(object? sender, EventArgs e)
    {
        string url = txtResult.Text.Trim();
        if (string.IsNullOrEmpty(url)) return;

        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            UpdateStatus($"Gagal membuka URL: {ex.Message}");
        }
    }

    /// <summary>Salin gambar QR hasil generate ke clipboard.</summary>
    private void BtnCopyQR_Click(object? sender, EventArgs e)
    {
        if (picQRPreview.Tag is Bitmap bmp)
        {
            Clipboard.SetImage(bmp);
            UpdateStatus("Gambar QR disalin ke clipboard.");
        }
    }

    /// <summary>Simpan gambar QR hasil generate ke file PNG.</summary>
    private void BtnSaveQR_Click(object? sender, EventArgs e)
    {
        if (picQRPreview.Tag is not Bitmap qrBmp) return;

        using var dlg = new SaveFileDialog
        {
            Title = "Simpan QR Code",
            Filter = "PNG Image|*.png",
            FileName = "qrcode.png"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            _qrGenerator.SaveToFile(qrBmp, dlg.FileName);
            UpdateStatus($"QR disimpan: {dlg.FileName}");
        }
        catch (Exception ex)
        {
            UpdateStatus($"Gagal menyimpan: {ex.Message}");
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    // HISTORY HANDLER
    // ══════════════════════════════════════════════════════════════════════

    /// <summary>Klik item history → tampilkan detail di panel kanan.</summary>
    private void LstHistory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstHistory.SelectedItem is not string item) return;

        // Cari QRResult dari Tag masing-masing item
        int idx = lstHistory.SelectedIndex;
        if (lstHistory.Items[idx] is string && lstHistory.Tag is List<QRResult> histResults
            && idx < histResults.Count)
        {
            ShowResult(histResults[histResults.Count - 1 - idx]);
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    // HELPER METHODS
    // ══════════════════════════════════════════════════════════════════════

    /// <summary>Tampilkan QRResult di panel kanan.</summary>
    private void ShowResult(QRResult result)
    {
        lblQRType.Text = result.ContentType;
        lblQRValue.Text = result.Value.Length > 60
            ? result.Value[..60] + "…"
            : result.Value;
        txtResult.Text = result.Value;

        // Tampilkan tombol URL hanya jika tipe URL
        btnOpenUrl.Visible = result.ContentType == "URL";

        // Warna label tipe
        lblQRType.ForeColor = result.ContentType switch
        {
            "URL" => System.Drawing.Color.DodgerBlue,
            "Email" => System.Drawing.Color.DarkOrange,
            "Phone" => System.Drawing.Color.Green,
            "WiFi" => System.Drawing.Color.Purple,
            "vCard" => System.Drawing.Color.DarkRed,
            _ => System.Drawing.Color.DimGray
        };

        _totalDetected++;
        tsslCount.Text = $"QR Terdeteksi: {_totalDetected}";
    }

    /// <summary>
    /// Menambahkan hasil scan ke ListBox history.
    /// Mencegah duplikat berturutan dan membatasi 20 item.
    /// </summary>
    private void AddToHistory(QRResult result)
    {
        // Init tag sebagai List jika belum ada
        if (lstHistory.Tag is not List<QRResult> histResults)
        {
            histResults = new List<QRResult>();
            lstHistory.Tag = histResults;
        }

        // Hindari duplikat berturutan
        if (histResults.Count > 0 && histResults[^1].Value == result.Value)
            return;

        histResults.Add(result);

        string display = $"[{result.DetectedAt:HH:mm:ss}] {result.ContentType}: " +
                         $"{(result.Value.Length > 40 ? result.Value[..40] + "…" : result.Value)}";

        lstHistory.Items.Insert(0, display); // Tambah di atas

        // Batas 20 item
        while (lstHistory.Items.Count > 20)
        {
            lstHistory.Items.RemoveAt(lstHistory.Items.Count - 1);
            if (histResults.Count > 20)
                histResults.RemoveAt(0);
        }
    }

    /// <summary>
    /// Menggambar polygon merah di sekitar QR Code berdasarkan ResultPoints.
    /// </summary>
    private static Bitmap DrawBoundingBox(Bitmap source, QRResult result)
    {
        var copy = new Bitmap(source);

        if (result.ResultPoints == null || result.ResultPoints.Length < 2)
            return copy;

        using var g = Graphics.FromImage(copy);
        using var pen = new System.Drawing.Pen(System.Drawing.Color.Red, 3f);

        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        if (result.ResultPoints.Length >= 3)
        {
            g.DrawPolygon(pen, result.ResultPoints);
        }
        else
        {
            // Fallback: gambar garis
            g.DrawLine(pen, result.ResultPoints[0], result.ResultPoints[1]);
        }

        // Label tipe konten
        string label = $" {result.ContentType} ";
        using var brush = new SolidBrush(System.Drawing.Color.FromArgb(200, 255, 0, 0));
        using var textBrush = new SolidBrush(System.Drawing.Color.White);
        using var font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

        var labelPos = new PointF(
            result.ResultPoints.Min(p => p.X),
            result.ResultPoints.Min(p => p.Y) - 22);

        if (labelPos.Y < 0) labelPos = new PointF(labelPos.X, 2);

        var textSize = g.MeasureString(label, font);
        g.FillRectangle(brush, labelPos.X, labelPos.Y, textSize.Width, textSize.Height);
        g.DrawString(label, font, textBrush, labelPos);

        return copy;
    }

    /// <summary>Atur tampilan tombol saat mode kamera aktif/nonaktif.</summary>
    private void SetCameraMode(bool active)
    {
        btnStartCamera.Enabled = !active;
        btnStopCamera.Enabled = active;
        btnLoadImage.Enabled = !active;
        btnLoadVideo.Enabled = !active;
    }

    /// <summary>Update label status di toolbar.</summary>
    private void UpdateStatus(string message)
    {
        if (InvokeRequired)
        {
            Invoke(() => UpdateStatus(message));
            return;
        }
        lblStatus.Text = $"Status: {message}";
    }

    /// <summary>Update mode di status bar bawah.</summary>
    private void SetMode(string mode)
    {
        if (InvokeRequired)
        {
            Invoke(() => SetMode(mode));
            return;
        }
        tsslMode.Text = $"Mode: {mode}";
    }

    /// <summary>Bersihkan PictureBox preview.</summary>
    private void ClearPreview()
    {
        var old = picPreview.Image;
        picPreview.Image = null;
        old?.Dispose();
    }

    /// <summary>Set SplitterDistance setelah form punya ukuran aktual.</summary>
    private void MainForm_Load(object? sender, EventArgs e)
    {
        // Set min size & splitter SETELAH form punya lebar aktual
        splitMain.Panel1MinSize = 300;
        splitMain.Panel2MinSize = 280;
        int target = (int)(ClientSize.Width * 0.60);
        int max = ClientSize.Width - splitMain.Panel2MinSize - splitMain.SplitterWidth;
        splitMain.SplitterDistance = Math.Clamp(target, splitMain.Panel1MinSize, max);
    }

    /// <summary>Cleanup saat form ditutup.</summary>
    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _camera.FrameAvailable -= OnFrameAvailable;
        _videoCts?.Cancel();
        _camera.Dispose();

        // Dispose bitmap QR generate jika ada
        if (picQRPreview.Tag is IDisposable d)
            d.Dispose();
    }
}