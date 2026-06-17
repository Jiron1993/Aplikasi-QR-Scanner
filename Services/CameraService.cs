#nullable enable

using System.Drawing;
using OpenCvSharp;
using QRApp.Helpers;

namespace QRApp.Services;

/// <summary>
/// Service untuk capture live video dari webcam menggunakan OpenCvSharp.
/// Frame tersedia via event FrameAvailable pada ~30 FPS.
/// </summary>
public class CameraService : IDisposable
{
    private VideoCapture? _capture;
    private CancellationTokenSource? _cts;
    private Task? _captureTask;
    private bool _disposed;

    /// <summary>Event dipanggil di background thread setiap ada frame baru.</summary>
    public event Action<Bitmap>? FrameAvailable;

    /// <summary>True jika kamera sedang aktif capture.</summary>
    public bool IsRunning { get; private set; }

    /// <summary>
    /// Memulai capture dari kamera dengan index tertentu.
    /// </summary>
    /// <param name="cameraIndex">Index kamera (0 = default webcam).</param>
    /// <returns>True jika kamera berhasil dibuka.</returns>
    public bool Start(int cameraIndex = 0)
    {
        if (IsRunning) return true;

        try
        {
            _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);

            if (!_capture.IsOpened())
            {
                _capture.Dispose();
                _capture = null;
                return false;
            }

            // Set resolusi dan FPS
            _capture.Set(VideoCaptureProperties.FrameWidth, 640);
            _capture.Set(VideoCaptureProperties.FrameHeight, 480);
            _capture.Set(VideoCaptureProperties.Fps, 30);

            _cts = new CancellationTokenSource();
            IsRunning = true;

            _captureTask = Task.Run(() => CaptureLoop(_cts.Token), _cts.Token);
            return true;
        }
        catch
        {
            _capture?.Dispose();
            _capture = null;
            return false;
        }
    }

    /// <summary>
    /// Menghentikan capture dan melepaskan semua resource kamera.
    /// </summary>
    public void Stop()
    {
        if (!IsRunning) return;

        _cts?.Cancel();
        try
        {
            _captureTask?.Wait(2000); // Tunggu maks 2 detik
        }
        catch (AggregateException) { /* Task dibatalkan, abaikan */ }

        _capture?.Release();
        _capture?.Dispose();
        _capture = null;
        _cts?.Dispose();
        _cts = null;
        IsRunning = false;
    }

    /// <summary>
    /// Loop utama capture di background thread.
    /// Target: 30 FPS untuk preview.
    /// </summary>
    private void CaptureLoop(CancellationToken token)
    {
        const int targetFrameMs = 1000 / 30; // ~33ms per frame

        using var frame = new Mat();

        while (!token.IsCancellationRequested)
        {
            var frameStart = DateTime.UtcNow;

            try
            {
                if (_capture == null || !_capture.Read(frame) || frame.Empty())
                {
                    Thread.Sleep(10);
                    continue;
                }

                // Konversi BGR (OpenCV default) ke Bitmap
                Bitmap bmp = BitmapConverter.MatToBitmap(frame);

                // Raise event ke subscriber (MainForm)
                FrameAvailable?.Invoke(bmp);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                // Skip frame jika terjadi error konversi
                Thread.Sleep(10);
                continue;
            }

            // Throttle agar tidak melampaui 30 FPS
            int elapsed = (int)(DateTime.UtcNow - frameStart).TotalMilliseconds;
            int sleep = targetFrameMs - elapsed;
            if (sleep > 0)
                Thread.Sleep(sleep);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        Stop();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
