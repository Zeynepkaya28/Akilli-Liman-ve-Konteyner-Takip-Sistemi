namespace AkilliLiman.UI.Moduller
{
    partial class AsistanModulu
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
            this.pnlUst = new DevExpress.XtraEditors.PanelControl();
            this.btnModelIndir = new DevExpress.XtraEditors.SimpleButton();
            this.tglAjan = new DevExpress.XtraEditors.ToggleSwitch();
            this.btnRapor = new DevExpress.XtraEditors.SimpleButton();
            this.btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            this.lblDurum = new DevExpress.XtraEditors.LabelControl();
            this.grpHizli = new DevExpress.XtraEditors.GroupControl();
            this.stackHizli = new DevExpress.Utils.Layout.StackPanel();
            this.btnS1 = new DevExpress.XtraEditors.SimpleButton();
            this.btnS2 = new DevExpress.XtraEditors.SimpleButton();
            this.btnS3 = new DevExpress.XtraEditors.SimpleButton();
            this.btnS4 = new DevExpress.XtraEditors.SimpleButton();
            this.btnS5 = new DevExpress.XtraEditors.SimpleButton();
            this.btnS6 = new DevExpress.XtraEditors.SimpleButton();
            this.pnlAlt = new DevExpress.XtraEditors.PanelControl();
            this.memoSoru = new DevExpress.XtraEditors.MemoEdit();
            this.btnGonder = new DevExpress.XtraEditors.SimpleButton();
            this.sohbet = new AkilliLiman.UI.Kontroller.SohbetPaneli();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tglAjan.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpHizli)).BeginInit();
            this.grpHizli.SuspendLayout();
            this.stackHizli.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).BeginInit();
            this.pnlAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoSoru.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // pnlUst
            //
            this.pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlUst.Controls.Add(this.btnModelIndir);
            this.pnlUst.Controls.Add(this.tglAjan);
            this.pnlUst.Controls.Add(this.btnRapor);
            this.pnlUst.Controls.Add(this.btnTemizle);
            this.pnlUst.Controls.Add(this.lblDurum);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1140, 52);
            this.pnlUst.TabIndex = 0;
            //
            // btnModelIndir
            //
            this.btnModelIndir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModelIndir.Location = new System.Drawing.Point(620, 9);
            this.btnModelIndir.Name = "btnModelIndir";
            this.btnModelIndir.Size = new System.Drawing.Size(176, 34);
            this.btnModelIndir.TabIndex = 4;
            this.btnModelIndir.Text = "Modeli İndir";
            this.btnModelIndir.Visible = false;
            this.btnModelIndir.Click += new System.EventHandler(this.btnModelIndir_Click);
            //
            // tglAjan
            //
            this.tglAjan.EditValue = true;
            this.tglAjan.Location = new System.Drawing.Point(14, 13);
            this.tglAjan.Name = "tglAjan";
            this.tglAjan.Properties.OffText = "Ajan Modu kapalı (yalnızca sohbet)";
            this.tglAjan.Properties.OnText = "Ajan Modu açık (araç kullanır, işlem yapar)";
            this.tglAjan.Size = new System.Drawing.Size(330, 24);
            this.tglAjan.TabIndex = 0;
            this.tglAjan.Toggled += new System.EventHandler(this.tglAjan_Toggled);
            //
            // btnRapor
            //
            this.btnRapor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRapor.Location = new System.Drawing.Point(806, 9);
            this.btnRapor.Name = "btnRapor";
            this.btnRapor.Size = new System.Drawing.Size(190, 34);
            this.btnRapor.TabIndex = 2;
            this.btnRapor.Text = "Vardiya Devir Raporu";
            this.btnRapor.Click += new System.EventHandler(this.btnRapor_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTemizle.Location = new System.Drawing.Point(1004, 9);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(120, 34);
            this.btnTemizle.TabIndex = 3;
            this.btnTemizle.Text = "Yeni Sohbet";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // lblDurum
            //
            this.lblDurum.Location = new System.Drawing.Point(356, 17);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(160, 15);
            this.lblDurum.TabIndex = 1;
            this.lblDurum.Text = "Model durumu kontrol ediliyor...";
            //
            // grpHizli
            //
            this.grpHizli.Controls.Add(this.stackHizli);
            this.grpHizli.Dock = System.Windows.Forms.DockStyle.Right;
            this.grpHizli.Location = new System.Drawing.Point(870, 52);
            this.grpHizli.Name = "grpHizli";
            this.grpHizli.Size = new System.Drawing.Size(270, 619);
            this.grpHizli.TabIndex = 1;
            this.grpHizli.Text = "Hızlı Sorular";
            //
            // stackHizli
            //
            this.stackHizli.Controls.Add(this.btnS1);
            this.stackHizli.Controls.Add(this.btnS2);
            this.stackHizli.Controls.Add(this.btnS3);
            this.stackHizli.Controls.Add(this.btnS4);
            this.stackHizli.Controls.Add(this.btnS5);
            this.stackHizli.Controls.Add(this.btnS6);
            this.stackHizli.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stackHizli.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.TopDown;
            this.stackHizli.Location = new System.Drawing.Point(2, 23);
            this.stackHizli.Name = "stackHizli";
            this.stackHizli.Padding = new System.Windows.Forms.Padding(6);
            this.stackHizli.Size = new System.Drawing.Size(266, 594);
            this.stackHizli.TabIndex = 0;
            //
            // btnS1
            //
            this.btnS1.Name = "btnS1";
            this.btnS1.Size = new System.Drawing.Size(248, 48);
            this.btnS1.TabIndex = 0;
            this.btnS1.Text = "Soru 1";
            this.btnS1.Click += new System.EventHandler(this.HizliSoru_Click);
            //
            // btnS2
            //
            this.btnS2.Name = "btnS2";
            this.btnS2.Size = new System.Drawing.Size(248, 48);
            this.btnS2.TabIndex = 1;
            this.btnS2.Text = "Soru 2";
            this.btnS2.Click += new System.EventHandler(this.HizliSoru_Click);
            //
            // btnS3
            //
            this.btnS3.Name = "btnS3";
            this.btnS3.Size = new System.Drawing.Size(248, 48);
            this.btnS3.TabIndex = 2;
            this.btnS3.Text = "Soru 3";
            this.btnS3.Click += new System.EventHandler(this.HizliSoru_Click);
            //
            // btnS4
            //
            this.btnS4.Name = "btnS4";
            this.btnS4.Size = new System.Drawing.Size(248, 48);
            this.btnS4.TabIndex = 3;
            this.btnS4.Text = "Soru 4";
            this.btnS4.Click += new System.EventHandler(this.HizliSoru_Click);
            //
            // btnS5
            //
            this.btnS5.Name = "btnS5";
            this.btnS5.Size = new System.Drawing.Size(248, 48);
            this.btnS5.TabIndex = 4;
            this.btnS5.Text = "Soru 5";
            this.btnS5.Click += new System.EventHandler(this.HizliSoru_Click);
            //
            // btnS6
            //
            this.btnS6.Name = "btnS6";
            this.btnS6.Size = new System.Drawing.Size(248, 48);
            this.btnS6.TabIndex = 5;
            this.btnS6.Text = "Soru 6";
            this.btnS6.Click += new System.EventHandler(this.HizliSoru_Click);
            //
            // pnlAlt
            //
            this.pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAlt.Controls.Add(this.memoSoru);
            this.pnlAlt.Controls.Add(this.btnGonder);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 671);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Padding = new System.Windows.Forms.Padding(8);
            this.pnlAlt.Size = new System.Drawing.Size(1140, 90);
            this.pnlAlt.TabIndex = 2;
            //
            // memoSoru
            //
            this.memoSoru.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoSoru.Location = new System.Drawing.Point(8, 8);
            this.memoSoru.Name = "memoSoru";
            this.memoSoru.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.memoSoru.Properties.Appearance.Options.UseFont = true;
            this.memoSoru.Properties.NullValuePrompt = "Sorunuzu yazın... (ör. ANKU1234560 nerede?  •  Marmara Ekspres ne zaman yanaşır?)  —  Enter: gönder, Shift+Enter: yeni satır";
            this.memoSoru.Size = new System.Drawing.Size(1004, 74);
            this.memoSoru.TabIndex = 0;
            this.memoSoru.KeyDown += new System.Windows.Forms.KeyEventHandler(this.memoSoru_KeyDown);
            //
            // btnGonder
            //
            this.btnGonder.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnGonder.Location = new System.Drawing.Point(1012, 8);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(120, 74);
            this.btnGonder.TabIndex = 1;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            //
            // sohbet
            //
            this.sohbet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sohbet.Location = new System.Drawing.Point(0, 52);
            this.sohbet.Name = "sohbet";
            this.sohbet.Size = new System.Drawing.Size(870, 619);
            this.sohbet.TabIndex = 3;
            //
            // AsistanModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.sohbet);
            this.Controls.Add(this.grpHizli);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.Name = "AsistanModulu";
            this.Size = new System.Drawing.Size(1140, 761);
            ((System.ComponentModel.ISupportInitialize)(this.tglAjan.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpHizli)).EndInit();
            this.grpHizli.ResumeLayout(false);
            this.stackHizli.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoSoru.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.ToggleSwitch tglAjan;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.SimpleButton btnModelIndir;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
        private DevExpress.XtraEditors.SimpleButton btnRapor;
        private DevExpress.XtraEditors.GroupControl grpHizli;
        private DevExpress.Utils.Layout.StackPanel stackHizli;
        private DevExpress.XtraEditors.SimpleButton btnS1;
        private DevExpress.XtraEditors.SimpleButton btnS2;
        private DevExpress.XtraEditors.SimpleButton btnS3;
        private DevExpress.XtraEditors.SimpleButton btnS4;
        private DevExpress.XtraEditors.SimpleButton btnS5;
        private DevExpress.XtraEditors.SimpleButton btnS6;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.MemoEdit memoSoru;
        private DevExpress.XtraEditors.SimpleButton btnGonder;
        private AkilliLiman.UI.Kontroller.SohbetPaneli sohbet;
    }
}
