namespace AkilliLiman.UI.Moduller
{
    partial class KonteynerModulu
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
            this.btnYeni = new DevExpress.XtraEditors.SimpleButton();
            this.btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnHareket = new DevExpress.XtraEditors.SimpleButton();
            this.btnYerlesim = new DevExpress.XtraEditors.SimpleButton();
            this.btnExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.chkTumu = new DevExpress.XtraEditors.CheckEdit();
            this.splitContainer = new DevExpress.XtraEditors.SplitContainerControl();
            this.gridKonteyner = new DevExpress.XtraGrid.GridControl();
            this.gvKonteyner = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.grpHareket = new DevExpress.XtraEditors.GroupControl();
            this.gridHareket = new DevExpress.XtraGrid.GridControl();
            this.gvHareket = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.stackAraclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkTumu.Properties)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKonteyner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvKonteyner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpHareket)).BeginInit();
            this.grpHareket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHareket)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvHareket)).BeginInit();
            this.SuspendLayout();
            //
            // stackAraclar
            //
            this.stackAraclar.Controls.Add(this.btnYeni);
            this.stackAraclar.Controls.Add(this.btnDuzenle);
            this.stackAraclar.Controls.Add(this.btnSil);
            this.stackAraclar.Controls.Add(this.btnHareket);
            this.stackAraclar.Controls.Add(this.btnYerlesim);
            this.stackAraclar.Controls.Add(this.btnExcel);
            this.stackAraclar.Controls.Add(this.btnYenile);
            this.stackAraclar.Controls.Add(this.chkTumu);
            this.stackAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stackAraclar.Location = new System.Drawing.Point(0, 0);
            this.stackAraclar.Name = "stackAraclar";
            this.stackAraclar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.stackAraclar.Size = new System.Drawing.Size(1140, 52);
            this.stackAraclar.TabIndex = 0;
            //
            // btnYeni
            //
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(110, 34);
            this.btnYeni.TabIndex = 0;
            this.btnYeni.Text = "Yeni";
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            //
            // btnDuzenle
            //
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.Size = new System.Drawing.Size(110, 34);
            this.btnDuzenle.TabIndex = 1;
            this.btnDuzenle.Text = "Düzenle";
            this.btnDuzenle.Click += new System.EventHandler(this.btnDuzenle_Click);
            //
            // btnSil
            //
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 34);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // btnHareket
            //
            this.btnHareket.Name = "btnHareket";
            this.btnHareket.Size = new System.Drawing.Size(150, 34);
            this.btnHareket.TabIndex = 3;
            this.btnHareket.Text = "Hareket Kaydet";
            this.btnHareket.Click += new System.EventHandler(this.btnHareket_Click);
            //
            // btnYerlesim
            //
            this.btnYerlesim.Name = "btnYerlesim";
            this.btnYerlesim.Size = new System.Drawing.Size(180, 34);
            this.btnYerlesim.TabIndex = 4;
            this.btnYerlesim.Text = "AI Yerleşim Önerisi";
            this.btnYerlesim.Click += new System.EventHandler(this.btnYerlesim_Click);
            //
            // btnExcel
            //
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(110, 34);
            this.btnExcel.TabIndex = 5;
            this.btnExcel.Text = "Excel";
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            //
            // btnYenile
            //
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(110, 34);
            this.btnYenile.TabIndex = 6;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            //
            // chkTumu
            //
            this.chkTumu.Name = "chkTumu";
            this.chkTumu.Properties.Caption = "Teslim edilen / yüklenenleri de göster";
            this.chkTumu.Size = new System.Drawing.Size(250, 22);
            this.chkTumu.TabIndex = 7;
            this.chkTumu.CheckedChanged += new System.EventHandler(this.chkTumu_CheckedChanged);
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Horizontal = false;
            this.splitContainer.Location = new System.Drawing.Point(0, 52);
            this.splitContainer.Name = "splitContainer";
            //
            // splitContainer.Panel1
            //
            this.splitContainer.Panel1.Controls.Add(this.gridKonteyner);
            this.splitContainer.Panel1.Text = "Panel1";
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.grpHareket);
            this.splitContainer.Panel2.Text = "Panel2";
            this.splitContainer.Size = new System.Drawing.Size(1140, 709);
            this.splitContainer.SplitterPosition = 470;
            this.splitContainer.TabIndex = 1;
            //
            // gridKonteyner
            //
            this.gridKonteyner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridKonteyner.Location = new System.Drawing.Point(0, 0);
            this.gridKonteyner.MainView = this.gvKonteyner;
            this.gridKonteyner.Name = "gridKonteyner";
            this.gridKonteyner.Size = new System.Drawing.Size(1140, 470);
            this.gridKonteyner.TabIndex = 0;
            this.gridKonteyner.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvKonteyner});
            //
            // gvKonteyner
            //
            this.gvKonteyner.GridControl = this.gridKonteyner;
            this.gvKonteyner.Name = "gvKonteyner";
            this.gvKonteyner.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.gvKonteyner_RowCellStyle);
            this.gvKonteyner.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvKonteyner_FocusedRowChanged);
            this.gvKonteyner.DoubleClick += new System.EventHandler(this.gvKonteyner_DoubleClick);
            //
            // grpHareket
            //
            this.grpHareket.Controls.Add(this.gridHareket);
            this.grpHareket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHareket.Location = new System.Drawing.Point(0, 0);
            this.grpHareket.Name = "grpHareket";
            this.grpHareket.Size = new System.Drawing.Size(1140, 229);
            this.grpHareket.TabIndex = 0;
            this.grpHareket.Text = "Hareket Geçmişi";
            //
            // gridHareket
            //
            this.gridHareket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHareket.Location = new System.Drawing.Point(2, 23);
            this.gridHareket.MainView = this.gvHareket;
            this.gridHareket.Name = "gridHareket";
            this.gridHareket.Size = new System.Drawing.Size(1136, 204);
            this.gridHareket.TabIndex = 0;
            this.gridHareket.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvHareket});
            //
            // gvHareket
            //
            this.gvHareket.GridControl = this.gridHareket;
            this.gvHareket.Name = "gvHareket";
            //
            // KonteynerModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.stackAraclar);
            this.Name = "KonteynerModulu";
            this.Size = new System.Drawing.Size(1140, 761);
            this.stackAraclar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chkTumu.Properties)).EndInit();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridKonteyner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvKonteyner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpHareket)).EndInit();
            this.grpHareket.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHareket)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvHareket)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.Utils.Layout.StackPanel stackAraclar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnHareket;
        private DevExpress.XtraEditors.SimpleButton btnYerlesim;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.CheckEdit chkTumu;
        private DevExpress.XtraEditors.SplitContainerControl splitContainer;
        private DevExpress.XtraGrid.GridControl gridKonteyner;
        private DevExpress.XtraGrid.Views.Grid.GridView gvKonteyner;
        private DevExpress.XtraEditors.GroupControl grpHareket;
        private DevExpress.XtraGrid.GridControl gridHareket;
        private DevExpress.XtraGrid.Views.Grid.GridView gvHareket;
    }
}
