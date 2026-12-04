namespace AkilliLiman.UI.Formlar
{
    partial class ModelIndirForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
            this.progressBar = new DevExpress.XtraEditors.ProgressBarControl();
            this.lblDurum = new DevExpress.XtraEditors.LabelControl();
            this.btnBaslat = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.progressBar.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Location = new System.Drawing.Point(20, 18);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(200, 21);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yapay Zeka Modeli İndir";
            //
            // lblAciklama
            //
            this.lblAciklama.Appearance.Options.UseTextOptions = true;
            this.lblAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAciklama.Location = new System.Drawing.Point(20, 48);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(480, 52);
            this.lblAciklama.TabIndex = 1;
            this.lblAciklama.Text = "Açıklama";
            //
            // progressBar
            //
            this.progressBar.Location = new System.Drawing.Point(20, 110);
            this.progressBar.Name = "progressBar";
            this.progressBar.Properties.ShowTitle = true;
            this.progressBar.Size = new System.Drawing.Size(480, 24);
            this.progressBar.TabIndex = 2;
            //
            // lblDurum
            //
            this.lblDurum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDurum.Location = new System.Drawing.Point(20, 142);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(480, 16);
            this.lblDurum.TabIndex = 3;
            this.lblDurum.Text = "Hazır";
            //
            // btnBaslat
            //
            this.btnBaslat.Location = new System.Drawing.Point(258, 172);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(118, 34);
            this.btnBaslat.TabIndex = 4;
            this.btnBaslat.Text = "İndir";
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            //
            // btnIptal
            //
            this.btnIptal.Location = new System.Drawing.Point(382, 172);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(118, 34);
            this.btnIptal.TabIndex = 5;
            this.btnIptal.Text = "Kapat";
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            //
            // ModelIndirForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(520, 222);
            this.Controls.Add(this.btnIptal);
            this.Controls.Add(this.btnBaslat);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModelIndirForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Model İndir";
            ((System.ComponentModel.ISupportInitialize)(this.progressBar.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.ProgressBarControl progressBar;
        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.SimpleButton btnBaslat;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
