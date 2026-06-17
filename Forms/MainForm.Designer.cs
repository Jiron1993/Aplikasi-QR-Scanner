#nullable disable

namespace QRApp.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    // ── Toolbar
    private System.Windows.Forms.ToolStrip toolStrip;
    private System.Windows.Forms.ToolStripButton btnStartCamera;
    private System.Windows.Forms.ToolStripButton btnStopCamera;
    private System.Windows.Forms.ToolStripButton btnLoadImage;
    private System.Windows.Forms.ToolStripButton btnLoadVideo;
    private System.Windows.Forms.ToolStripSeparator toolStripSep1;
    private System.Windows.Forms.ToolStripLabel lblStatus;

    // ── Layout
    private System.Windows.Forms.SplitContainer splitMain;

    // ── Panel Kiri
    private System.Windows.Forms.PictureBox picPreview;

    // ── Panel Kanan
    private System.Windows.Forms.Panel panelRight;

    // GroupBox Hasil Decode
    private System.Windows.Forms.GroupBox grpDecode;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label lblQRType;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label lblQRValue;
    private System.Windows.Forms.TextBox txtResult;
    private System.Windows.Forms.Button btnCopy;
    private System.Windows.Forms.Button btnOpenUrl;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.ListBox lstHistory;

    // GroupBox Generate QR
    private System.Windows.Forms.GroupBox grpGenerate;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.TextBox txtGenerateInput;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.ComboBox cmbSize;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.ComboBox cmbErrorCorrection;
    private System.Windows.Forms.Button btnGenerate;
    private System.Windows.Forms.PictureBox picQRPreview;
    private System.Windows.Forms.Button btnSaveQR;
    private System.Windows.Forms.Button btnCopyQR;

    // StatusStrip
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel tsslMode;
    private System.Windows.Forms.ToolStripStatusLabel tsslCount;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        // ─────────────────────────────────────────────────────
        // TOOLBAR
        // ─────────────────────────────────────────────────────
        this.toolStrip = new System.Windows.Forms.ToolStrip();
        this.btnStartCamera = new System.Windows.Forms.ToolStripButton();
        this.btnStopCamera = new System.Windows.Forms.ToolStripButton();
        this.btnLoadImage = new System.Windows.Forms.ToolStripButton();
        this.btnLoadVideo = new System.Windows.Forms.ToolStripButton();
        this.toolStripSep1 = new System.Windows.Forms.ToolStripSeparator();
        this.lblStatus = new System.Windows.Forms.ToolStripLabel();

        this.toolStrip.SuspendLayout();
        this.toolStrip.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);

        this.btnStartCamera.Text = "📷  Start Camera";
        this.btnStartCamera.Name = "btnStartCamera";
        this.btnStartCamera.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.btnStartCamera.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

        this.btnStopCamera.Text = "⏹  Stop Camera";
        this.btnStopCamera.Name = "btnStopCamera";
        this.btnStopCamera.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.btnStopCamera.Enabled = false;
        this.btnStopCamera.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

        this.btnLoadImage.Text = "🖼️  Load Image";
        this.btnLoadImage.Name = "btnLoadImage";
        this.btnLoadImage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.btnLoadImage.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

        this.btnLoadVideo.Text = "🎬  Load Video";
        this.btnLoadVideo.Name = "btnLoadVideo";
        this.btnLoadVideo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.btnLoadVideo.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

        // lblStatus: AutoSize=true agar tidak terpotong
        this.lblStatus.Text = "Status: Idle";
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.AutoSize = true;
        this.lblStatus.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnStartCamera,
            this.btnStopCamera,
            new System.Windows.Forms.ToolStripSeparator(),
            this.btnLoadImage,
            this.btnLoadVideo,
            this.toolStripSep1,
            this.lblStatus
        });
        this.toolStrip.ResumeLayout(false);
        this.toolStrip.PerformLayout();

        // ─────────────────────────────────────────────────────
        // SPLIT CONTAINER
        // ─────────────────────────────────────────────────────
        this.splitMain = new System.Windows.Forms.SplitContainer();
        this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;

        // ─────────────────────────────────────────────────────
        // PICTUREBOX PREVIEW (Panel Kiri)
        // ─────────────────────────────────────────────────────
        this.picPreview = new System.Windows.Forms.PictureBox();
        this.picPreview.Dock = System.Windows.Forms.DockStyle.Fill;
        this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picPreview.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);

        // ─────────────────────────────────────────────────────
        // PANEL KANAN
        // ─────────────────────────────────────────────────────
        this.panelRight = new System.Windows.Forms.Panel();
        this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelRight.AutoScroll = true;
        this.panelRight.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);

        // ─────────────────────────────────────────────────────
        // GROUPBOX: HASIL DECODE
        // ─────────────────────────────────────────────────────
        this.grpDecode = new System.Windows.Forms.GroupBox();
        this.grpDecode.Text = "Hasil Decode";
        this.grpDecode.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpDecode.Height = 390;
        this.grpDecode.Padding = new System.Windows.Forms.Padding(10, 6, 10, 8);
        this.grpDecode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        // Baris 1 — Tipe
        this.label1 = new System.Windows.Forms.Label();
        this.label1.Text = "Tipe:";
        this.label1.AutoSize = true;
        this.label1.Location = new System.Drawing.Point(12, 28);
        this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.lblQRType = new System.Windows.Forms.Label();
        this.lblQRType.Text = "-";
        this.lblQRType.AutoSize = true;
        this.lblQRType.Location = new System.Drawing.Point(72, 28);
        this.lblQRType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblQRType.ForeColor = System.Drawing.Color.DodgerBlue;

        // Baris 2 — Nilai
        this.label2 = new System.Windows.Forms.Label();
        this.label2.Text = "Nilai:";
        this.label2.AutoSize = true;
        this.label2.Location = new System.Drawing.Point(12, 56);
        this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.lblQRValue = new System.Windows.Forms.Label();
        this.lblQRValue.Text = "-";
        this.lblQRValue.Location = new System.Drawing.Point(72, 56);
        this.lblQRValue.Size = new System.Drawing.Size(280, 32);
        this.lblQRValue.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblQRValue.AutoEllipsis = true;
        this.lblQRValue.Anchor = System.Windows.Forms.AnchorStyles.Left
                                     | System.Windows.Forms.AnchorStyles.Right
                                     | System.Windows.Forms.AnchorStyles.Top;

        // TextBox hasil lengkap
        this.txtResult = new System.Windows.Forms.TextBox();
        this.txtResult.Location = new System.Drawing.Point(12, 90);
        this.txtResult.Size = new System.Drawing.Size(340, 88);
        this.txtResult.Multiline = true;
        this.txtResult.ReadOnly = true;
        this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtResult.BackColor = System.Drawing.Color.FromArgb(246, 246, 246);
        this.txtResult.Font = new System.Drawing.Font("Consolas", 8.5F);
        this.txtResult.Anchor = System.Windows.Forms.AnchorStyles.Left
                                   | System.Windows.Forms.AnchorStyles.Right
                                   | System.Windows.Forms.AnchorStyles.Top;

        // Tombol Copy & URL
        this.btnCopy = new System.Windows.Forms.Button();
        this.btnCopy.Text = "📋  Copy";
        this.btnCopy.Location = new System.Drawing.Point(12, 185);
        this.btnCopy.Size = new System.Drawing.Size(100, 40);
        this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.btnOpenUrl = new System.Windows.Forms.Button();
        this.btnOpenUrl.Text = "🔗  Buka URL";
        this.btnOpenUrl.Location = new System.Drawing.Point(120, 185);
        this.btnOpenUrl.Size = new System.Drawing.Size(120, 40);
        this.btnOpenUrl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOpenUrl.Visible = false;
        this.btnOpenUrl.Font = new System.Drawing.Font("Segoe UI", 9F);

        // Label riwayat
        this.label3 = new System.Windows.Forms.Label();
        this.label3.Text = "Riwayat Scan (20 terakhir):";
        this.label3.AutoSize = true;
        this.label3.Location = new System.Drawing.Point(12, 230);
        this.label3.Font = new System.Drawing.Font("Segoe UI", 8.5F);

        // ListBox history
        this.lstHistory = new System.Windows.Forms.ListBox();
        this.lstHistory.Location = new System.Drawing.Point(12, 260);
        this.lstHistory.Size = new System.Drawing.Size(340, 126);
        this.lstHistory.Font = new System.Drawing.Font("Consolas", 8F);
        this.lstHistory.HorizontalScrollbar = true;
        this.lstHistory.Anchor = System.Windows.Forms.AnchorStyles.Left
                                        | System.Windows.Forms.AnchorStyles.Right
                                        | System.Windows.Forms.AnchorStyles.Top;

        this.grpDecode.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.label1, this.lblQRType,
            this.label2, this.lblQRValue,
            this.txtResult,
            this.btnCopy, this.btnOpenUrl,
            this.label3, this.lstHistory
        });

        // ─────────────────────────────────────────────────────
        // GROUPBOX: GENERATE QR  (ditambahkan SETELAH grpDecode
        // agar tampil DI BAWAH — WinForms Dock=Top stacks
        // last-added lowest)
        // ─────────────────────────────────────────────────────
        this.grpGenerate = new System.Windows.Forms.GroupBox();
        this.grpGenerate.Text = "Generate QR Code";
        this.grpGenerate.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpGenerate.Height = 376;
        this.grpGenerate.Padding = new System.Windows.Forms.Padding(10, 6, 10, 8);
        this.grpGenerate.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.grpGenerate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        // ── Baris 1: label4 (kiri) + txtGenerateInput (kanan) — INLINE ──
        // Label di kiri dengan lebar fixed, textbox mengisi sisa ruang
        this.label4 = new System.Windows.Forms.Label();
        this.label4.Text = "Teks / URL:";
        this.label4.Location = new System.Drawing.Point(12, 32);
        this.label4.Size = new System.Drawing.Size(88, 22);
        this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.label4.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.txtGenerateInput = new System.Windows.Forms.TextBox();
        this.txtGenerateInput.Location = new System.Drawing.Point(104, 30);
        this.txtGenerateInput.Size = new System.Drawing.Size(248, 24);
        this.txtGenerateInput.PlaceholderText = "Masukkan teks atau URL...";
        this.txtGenerateInput.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.txtGenerateInput.Anchor = System.Windows.Forms.AnchorStyles.Left
                                              | System.Windows.Forms.AnchorStyles.Right
                                              | System.Windows.Forms.AnchorStyles.Top;

        // ── Baris 2: label5 (kiri) + cmbSize (kanan) — INLINE ──
        this.label5 = new System.Windows.Forms.Label();
        this.label5.Text = "Ukuran:";
        this.label5.Location = new System.Drawing.Point(12, 70);
        this.label5.Size = new System.Drawing.Size(88, 24);
        this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.label5.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.cmbSize = new System.Windows.Forms.ComboBox();
        this.cmbSize.Location = new System.Drawing.Point(104, 70);
        this.cmbSize.Size = new System.Drawing.Size(130, 24);
        this.cmbSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbSize.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbSize.Items.AddRange(new object[] { "150x150", "250x250", "350x350", "500x500" });
        this.cmbSize.SelectedIndex = 1;

        // ── Baris 3: label6 (kiri) + cmbErrorCorrection (kanan) — INLINE ──
        this.label6 = new System.Windows.Forms.Label();
        this.label6.Text = "Error Correction:";
        this.label6.Location = new System.Drawing.Point(12, 108);
        this.label6.Size = new System.Drawing.Size(118, 24);
        this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.label6.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.cmbErrorCorrection = new System.Windows.Forms.ComboBox();
        this.cmbErrorCorrection.Location = new System.Drawing.Point(134, 108);
        this.cmbErrorCorrection.Size = new System.Drawing.Size(74, 24);
        this.cmbErrorCorrection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbErrorCorrection.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbErrorCorrection.Items.AddRange(new object[] { "L", "M", "Q", "H" });
        this.cmbErrorCorrection.SelectedIndex = 1;

        // ── Baris 4: tombol Generate ──
        this.btnGenerate = new System.Windows.Forms.Button();
        this.btnGenerate.Text = "🔳  Generate QR";
        this.btnGenerate.Location = new System.Drawing.Point(12, 146);
        this.btnGenerate.Size = new System.Drawing.Size(148, 34);
        this.btnGenerate.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
        this.btnGenerate.ForeColor = System.Drawing.Color.White;
        this.btnGenerate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        // ── Baris 5: preview QR (kiri) + tombol aksi (kanan) ──
        this.picQRPreview = new System.Windows.Forms.PictureBox();
        this.picQRPreview.Location = new System.Drawing.Point(12, 194);
        this.picQRPreview.Size = new System.Drawing.Size(164, 164);
        this.picQRPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picQRPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picQRPreview.BackColor = System.Drawing.Color.White;

        // Tombol Simpan (lebar cukup untuk teks penuh)
        this.btnSaveQR = new System.Windows.Forms.Button();
        this.btnSaveQR.Text = "💾  Simpan PNG";
        this.btnSaveQR.Location = new System.Drawing.Point(188, 194);
        this.btnSaveQR.Size = new System.Drawing.Size(168, 34);
        this.btnSaveQR.Enabled = false;
        this.btnSaveQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSaveQR.Font = new System.Drawing.Font("Segoe UI", 9F);

        // Tombol Copy ke Clipboard (lebar cukup untuk teks penuh)
        this.btnCopyQR = new System.Windows.Forms.Button();
        this.btnCopyQR.Text = "📋  Copy ke Clipboard";
        this.btnCopyQR.Location = new System.Drawing.Point(188, 238);
        this.btnCopyQR.Size = new System.Drawing.Size(168, 34);
        this.btnCopyQR.Enabled = false;
        this.btnCopyQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCopyQR.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.grpGenerate.Controls.AddRange(new System.Windows.Forms.Control[] {
            this.label4, this.txtGenerateInput,
            this.label5, this.cmbSize,
            this.label6, this.cmbErrorCorrection,
            this.btnGenerate,
            this.picQRPreview,
            this.btnSaveQR, this.btnCopyQR
        });

        // ─────────────────────────────────────────────────────
        // STATUS STRIP
        // ─────────────────────────────────────────────────────
        this.statusStrip = new System.Windows.Forms.StatusStrip();

        this.tsslMode = new System.Windows.Forms.ToolStripStatusLabel();
        this.tsslMode.Text = "Mode: Idle";
        this.tsslMode.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
        this.tsslMode.Padding = new System.Windows.Forms.Padding(4, 0, 8, 0);

        this.tsslCount = new System.Windows.Forms.ToolStripStatusLabel();
        this.tsslCount.Text = "QR Terdeteksi: 0";
        this.tsslCount.Spring = true;
        this.tsslCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.tsslCount.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);

        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslMode, this.tsslCount
        });

        // ─────────────────────────────────────────────────────
        // RAKIT HIERARKI
        // Urutan Controls.Add menentukan posisi Dock=Top:
        //   - Ditambahkan TERAKHIR  → tampil paling ATAS
        //   - Ditambahkan PERTAMA   → tampil paling BAWAH
        // Kita ingin: grpDecode (atas) → grpGenerate (bawah)
        // Jadi: tambah grpGenerate dulu, grpDecode terakhir.
        // ─────────────────────────────────────────────────────
        this.panelRight.Controls.Add(this.grpGenerate);   // ditambah pertama → posisi bawah
        this.panelRight.Controls.Add(this.grpDecode);     // ditambah terakhir → posisi atas

        this.splitMain.Panel1.Controls.Add(this.picPreview);
        this.splitMain.Panel2.Controls.Add(this.panelRight);

        // ─────────────────────────────────────────────────────
        // MAIN FORM  (lebih lebar: 1100 × 720)
        // ─────────────────────────────────────────────────────
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1100, 720);
        this.MinimumSize = new System.Drawing.Size(920, 580);
        this.Text = "QR Code Reader & Generator";
        this.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.Controls.Add(this.splitMain);
        this.Controls.Add(this.toolStrip);
        this.Controls.Add(this.statusStrip);

        this.toolStrip.BringToFront();
        this.statusStrip.SendToBack();
    }
}