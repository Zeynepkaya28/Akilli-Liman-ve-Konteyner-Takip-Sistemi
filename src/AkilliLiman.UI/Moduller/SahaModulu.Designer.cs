namespace AkilliLiman.UI.Moduller
{
    partial class SahaModulu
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
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.btnSensor = new DevExpress.XtraEditors.SimpleButton();
            this.btnHareket = new DevExpress.XtraEditors.SimpleButton();
            this.lblOzet = new DevExpress.XtraEditors.LabelControl();
            this.splitContainer = new DevExpress.XtraEditors.SplitContainerControl();
            this.sahaHaritasi = new AkilliLiman.UI.Kontroller.SahaHaritasi();
            this.grpYigin = new DevExpress.XtraEditors.GroupControl();
            this.gridYigin = new DevExpress.XtraGrid.GridControl();
            this.gvYigin = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.stackAraclar.SuspendLayout();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpYigin)).BeginInit();
            this.grpYigin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridYigin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvYigin)).BeginInit();
            this.SuspendLayout();
            //
            // stackAraclar
            //
            this.stackAraclar.Controls.Add(this.btnYenile);
            this.stackAraclar.Controls.Add(this.btnSensor);
            this.stackAraclar.Controls.Add(this.btnHareket);
            this.stackAraclar.Controls.Add(this.lblOzet);
            this.stackAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stackAraclar.Location = new System.Drawing.Point(0, 0);
            this.stackAraclar.Name = "stackAraclar";
            this.stackAraclar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.stackAraclar.Size = new System.Drawing.Size(1140, 52);
            this.stackAraclar.TabIndex = 0;
            //
            // btnYenile
            //
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(110, 34);
            this.btnYenile.TabIndex = 0;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            //
            // btnSensor
            //
            this.btnSensor.Name = "btnSensor";
            this.btnSensor.Size = new System.Drawing.Size(220, 34);
            this.btnSensor.TabIndex = 1;
            this.btnSensor.Text = "IoT Reefer Sensörlerini Oku";
            this.btnSensor.Click += new System.EventHandler(this.btnSensor_Click);
            //
            // btnHareket
            //
            this.btnHareket.Name = "btnHareket";
            this.btnHareket.Size = new System.Drawing.Size(200, 34);
            this.btnHareket.TabIndex = 2;
            this.btnHareket.Text = "Seçili Konteyneri Taşı";
            this.btnHareket.Click += new System.EventHandler(this.btnHareket_Click);
            //
            // lblOzet
            //
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblOzet.Size = new System.Drawing.Size(12, 15);
            this.lblOzet.TabIndex = 3;
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.Panel2;
            this.splitContainer.Location = new System.Drawing.Point(0, 52);
            this.splitContainer.Name = "splitContainer";
            //
            // splitContainer.Panel1
            //
            this.splitContainer.Panel1.Controls.Add(this.sahaHaritasi);
            this.splitContainer.Panel1.Text = "Panel1";
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.grpYigin);
            this.splitContainer.Panel2.Text = "Panel2";
            this.splitContainer.Size = new System.Drawing.Size(1140, 709);
            this.splitContainer.SplitterPosition = 430;
            this.splitContainer.TabIndex = 1;
            //
            // sahaHaritasi
            //
            this.sahaHaritasi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sahaHaritasi.Location = new System.Drawing.Point(0, 0);
            this.sahaHaritasi.Name = "sahaHaritasi";
            this.sahaHaritasi.Size = new System.Drawing.Size(700, 709);
            this.sahaHaritasi.TabIndex = 0;
            this.sahaHaritasi.YiginSecildi += new System.Action<string, int, int>(this.sahaHaritasi_YiginSecildi);
            //
            // grpYigin
            //
            this.grpYigin.Controls.Add(this.gridYigin);
            this.grpYigin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpYigin.Location = new System.Drawing.Point(0, 0);
            this.grpYigin.Name = "grpYigin";
            this.grpYigin.Size = new System.Drawing.Size(430, 709);
            this.grpYigin.TabIndex = 0;
            this.grpYigin.Text = "Yığın içeriği (haritadan bir hücre seçin)";
            //
            // gridYigin
            //
            this.gridYigin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridYigin.Location = new System.Drawing.Point(2, 23);
            this.gridYigin.MainView = this.gvYigin;
            this.gridYigin.Name = "gridYigin";
            this.gridYigin.Size = new System.Drawing.Size(426, 684);
            this.gridYigin.TabIndex = 0;
            this.gridYigin.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvYigin});
            //
            // gvYigin
            //
            this.gvYigin.GridControl = this.gridYigin;
            this.gvYigin.Name = "gvYigin";
            //
            // SahaModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.stackAraclar);
            this.Name = "SahaModulu";
            this.Size = new System.Drawing.Size(1140, 761);
            this.stackAraclar.ResumeLayout(false);
            this.stackAraclar.PerformLayout();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpYigin)).EndInit();
            this.grpYigin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridYigin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvYigin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.Utils.Layout.StackPanel stackAraclar;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnSensor;
        private DevExpress.XtraEditors.SimpleButton btnHareket;
        private DevExpress.XtraEditors.LabelControl lblOzet;
        private DevExpress.XtraEditors.SplitContainerControl splitContainer;
        private AkilliLiman.UI.Kontroller.SahaHaritasi sahaHaritasi;
        private DevExpress.XtraEditors.GroupControl grpYigin;
        private DevExpress.XtraGrid.GridControl gridYigin;
        private DevExpress.XtraGrid.Views.Grid.GridView gvYigin;
    }
}
