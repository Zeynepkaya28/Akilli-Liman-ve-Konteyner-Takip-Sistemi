namespace AkilliLiman.UI.Moduller
{
    partial class KapiModulu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.stackAraclar = new DevExpress.Utils.Layout.StackPanel();
            this.btnYukle = new DevExpress.XtraEditors.SimpleButton();
            this.btnOrnek = new DevExpress.XtraEditors.SimpleButton();
            this.btnAnaliz = new DevExpress.XtraEditors.SimpleButton();
            this.btnGiris = new DevExpress.XtraEditors.SimpleButton();
            this.progress = new DevExpress.XtraWaitForm.ProgressPanel();
            this.splitContainer = new DevExpress.XtraEditors.SplitContainerControl();
            this.picFoto = new DevExpress.XtraEditors.PictureEdit();
            this.pnlSonuc = new DevExpress.XtraEditors.PanelControl();
            this.grpHasar = new DevExpress.XtraEditors.GroupControl();
            this.gridHasar = new DevExpress.XtraGrid.GridControl();
            this.gvHasar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.memoNot = new DevExpress.XtraEditors.MemoEdit();
            this.lblGenel = new DevExpress.XtraEditors.LabelControl();
            this.lblEslesme = new DevExpress.XtraEditors.LabelControl();
            this.lblNoDurum = new DevExpress.XtraEditors.LabelControl();
            this.lblNo = new DevExpress.XtraEditors.LabelControl();
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.stackAraclar.SuspendLayout();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFoto.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSonuc)).BeginInit();
            this.pnlSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpHasar)).BeginInit();
            this.grpHasar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHasar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvHasar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoNot.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // stackAraclar
            //
            this.stackAraclar.Controls.Add(this.btnYukle);
            this.stackAraclar.Controls.Add(this.btnOrnek);
            this.stackAraclar.Controls.Add(this.btnAnaliz);
            this.stackAraclar.Controls.Add(this.btnGiris);
            this.stackAraclar.Controls.Add(this.progress);
            this.stackAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stackAraclar.Location = new System.Drawing.Point(0, 0);
            this.stackAraclar.Name = "stackAraclar";
            this.stackAraclar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.stackAraclar.Size = new System.Drawing.Size(1140, 56);
            this.stackAraclar.TabIndex = 0;
            //
            // btnYukle
            //
            this.btnYukle.Name = "btnYukle";
            this.btnYukle.Size = new System.Drawing.Size(160, 36);
            this.btnYukle.TabIndex = 0;
            this.btnYukle.Text = "Fotoğraf Yükle";
            this.btnYukle.Click += new System.EventHandler(this.btnYukle_Click);
            //
            // btnOrnek
            //
            this.btnOrnek.Name = "btnOrnek";
            this.btnOrnek.Size = new System.Drawing.Size(220, 36);
            this.btnOrnek.TabIndex = 1;
            this.btnOrnek.Text = "Örnek Kamera Görüntüsü";
            this.btnOrnek.Click += new System.EventHandler(this.btnOrnek_Click);
            //
            // btnAnaliz
            //
            this.btnAnaliz.Name = "btnAnaliz";
            this.btnAnaliz.Size = new System.Drawing.Size(220, 36);
            this.btnAnaliz.TabIndex = 2;
            this.btnAnaliz.Text = "AI ile Analiz Et (OCR + Hasar)";
            this.btnAnaliz.Click += new System.EventHandler(this.btnAnaliz_Click);
            //
            // btnGiris
            //
            this.btnGiris.Enabled = false;
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(180, 36);
            this.btnGiris.TabIndex = 3;
            this.btnGiris.Text = "Kapı Girişini Kaydet";
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            //
            // progress
            //
            this.progress.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.progress.Appearance.Options.UseBackColor = true;
            this.progress.Caption = "Görüntü analiz ediliyor";
            this.progress.Description = "Numara okunuyor, hasar aranıyor...";
            this.progress.Name = "progress";
            this.progress.Size = new System.Drawing.Size(260, 40);
            this.progress.TabIndex = 4;
            this.progress.Visible = false;
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.Panel2;
            this.splitContainer.Location = new System.Drawing.Point(0, 56);
            this.splitContainer.Name = "splitContainer";
            //
            // splitContainer.Panel1
            //
            this.splitContainer.Panel1.Controls.Add(this.picFoto);
            this.splitContainer.Panel1.Text = "Panel1";
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.pnlSonuc);
            this.splitContainer.Panel2.Text = "Panel2";
            this.splitContainer.Size = new System.Drawing.Size(1140, 705);
            this.splitContainer.SplitterPosition = 460;
            this.splitContainer.TabIndex = 1;
            //
            // picFoto
            //
            this.picFoto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picFoto.Location = new System.Drawing.Point(0, 0);
            this.picFoto.Name = "picFoto";
            this.picFoto.Properties.NullText = "Kapı kamerasından bir konteyner fotoğrafı yükleyin ya da \"Örnek Kamera Görüntüsü\" oluşturun";
            this.picFoto.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picFoto.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            this.picFoto.Size = new System.Drawing.Size(670, 705);
            this.picFoto.TabIndex = 0;
            //
            // pnlSonuc
            //
            this.pnlSonuc.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlSonuc.Controls.Add(this.grpHasar);
            this.pnlSonuc.Controls.Add(this.memoNot);
            this.pnlSonuc.Controls.Add(this.lblGenel);
            this.pnlSonuc.Controls.Add(this.lblEslesme);
            this.pnlSonuc.Controls.Add(this.lblNoDurum);
            this.pnlSonuc.Controls.Add(this.lblNo);
            this.pnlSonuc.Controls.Add(this.lblBaslik);
            this.pnlSonuc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSonuc.Location = new System.Drawing.Point(0, 0);
            this.pnlSonuc.Name = "pnlSonuc";
            this.pnlSonuc.Padding = new System.Windows.Forms.Padding(12, 8, 12, 12);
            this.pnlSonuc.Size = new System.Drawing.Size(460, 705);
            this.pnlSonuc.TabIndex = 0;
            //
            // grpHasar
            //
            this.grpHasar.Controls.Add(this.gridHasar);
            this.grpHasar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHasar.Name = "grpHasar";
            this.grpHasar.TabIndex = 5;
            this.grpHasar.Text = "Tespit edilen hasarlar";
            //
            // gridHasar
            //
            this.gridHasar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHasar.MainView = this.gvHasar;
            this.gridHasar.Name = "gridHasar";
            this.gridHasar.TabIndex = 0;
            this.gridHasar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvHasar});
            //
            // gvHasar
            //
            this.gvHasar.GridControl = this.gridHasar;
            this.gvHasar.Name = "gvHasar";
            //
            // memoNot
            //
            this.memoNot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.memoNot.Name = "memoNot";
            this.memoNot.Properties.NullValuePrompt = "Model notları burada görünür.";
            this.memoNot.Properties.ReadOnly = true;
            this.memoNot.Size = new System.Drawing.Size(436, 90);
            this.memoNot.TabIndex = 6;
            //
            // lblGenel
            //
            this.lblGenel.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblGenel.Appearance.Options.UseFont = true;
            this.lblGenel.Appearance.Options.UseTextOptions = true;
            this.lblGenel.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblGenel.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblGenel.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGenel.Name = "lblGenel";
            this.lblGenel.Padding = new System.Windows.Forms.Padding(0, 6, 0, 10);
            this.lblGenel.TabIndex = 4;
            //
            // lblEslesme
            //
            this.lblEslesme.Appearance.Options.UseTextOptions = true;
            this.lblEslesme.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblEslesme.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblEslesme.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEslesme.Name = "lblEslesme";
            this.lblEslesme.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblEslesme.TabIndex = 3;
            //
            // lblNoDurum
            //
            this.lblNoDurum.Appearance.Options.UseTextOptions = true;
            this.lblNoDurum.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblNoDurum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblNoDurum.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNoDurum.Name = "lblNoDurum";
            this.lblNoDurum.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblNoDurum.TabIndex = 2;
            this.lblNoDurum.Text = "Henüz analiz yapılmadı.";
            //
            // lblNo
            //
            this.lblNo.Appearance.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold);
            this.lblNo.Appearance.Options.UseFont = true;
            this.lblNo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblNo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNo.Name = "lblNo";
            this.lblNo.TabIndex = 1;
            this.lblNo.Text = "— — — —";
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Görüntü AI Sonucu";
            //
            // KapiModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.stackAraclar);
            this.Name = "KapiModulu";
            this.Size = new System.Drawing.Size(1140, 761);
            this.stackAraclar.ResumeLayout(false);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picFoto.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSonuc)).EndInit();
            this.pnlSonuc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpHasar)).EndInit();
            this.grpHasar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHasar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvHasar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoNot.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.Utils.Layout.StackPanel stackAraclar;
        private DevExpress.XtraEditors.SimpleButton btnYukle;
        private DevExpress.XtraEditors.SimpleButton btnOrnek;
        private DevExpress.XtraEditors.SimpleButton btnAnaliz;
        private DevExpress.XtraEditors.SimpleButton btnGiris;
        private DevExpress.XtraWaitForm.ProgressPanel progress;
        private DevExpress.XtraEditors.SplitContainerControl splitContainer;
        private DevExpress.XtraEditors.PictureEdit picFoto;
        private DevExpress.XtraEditors.PanelControl pnlSonuc;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblNo;
        private DevExpress.XtraEditors.LabelControl lblNoDurum;
        private DevExpress.XtraEditors.LabelControl lblEslesme;
        private DevExpress.XtraEditors.LabelControl lblGenel;
        private DevExpress.XtraEditors.GroupControl grpHasar;
        private DevExpress.XtraGrid.GridControl gridHasar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvHasar;
        private DevExpress.XtraEditors.MemoEdit memoNot;
    }
}
