namespace AkilliLiman.UI.Moduller
{
    partial class TanimlarModulu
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
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.lblBilgi = new DevExpress.XtraEditors.LabelControl();
            this.tabControl = new DevExpress.XtraTab.XtraTabControl();
            this.tabGemi = new DevExpress.XtraTab.XtraTabPage();
            this.gridGemi = new DevExpress.XtraGrid.GridControl();
            this.gvGemi = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tabRihtim = new DevExpress.XtraTab.XtraTabPage();
            this.gridRihtim = new DevExpress.XtraGrid.GridControl();
            this.gvRihtim = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tabMusteri = new DevExpress.XtraTab.XtraTabPage();
            this.gridMusteri = new DevExpress.XtraGrid.GridControl();
            this.gvMusteri = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.stackAraclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabGemi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridGemi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGemi)).BeginInit();
            this.tabRihtim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRihtim)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvRihtim)).BeginInit();
            this.tabMusteri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMusteri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvMusteri)).BeginInit();
            this.SuspendLayout();
            //
            // stackAraclar
            //
            this.stackAraclar.Controls.Add(this.btnKaydet);
            this.stackAraclar.Controls.Add(this.btnSil);
            this.stackAraclar.Controls.Add(this.btnYenile);
            this.stackAraclar.Controls.Add(this.lblBilgi);
            this.stackAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stackAraclar.Location = new System.Drawing.Point(0, 0);
            this.stackAraclar.Name = "stackAraclar";
            this.stackAraclar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.stackAraclar.Size = new System.Drawing.Size(1140, 52);
            this.stackAraclar.TabIndex = 0;
            //
            // btnKaydet
            //
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(150, 34);
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Text = "Değişiklikleri Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // btnSil
            //
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(120, 34);
            this.btnSil.TabIndex = 1;
            this.btnSil.Text = "Seçileni Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // btnYenile
            //
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(150, 34);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Değişiklikleri Geri Al";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            //
            // lblBilgi
            //
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblBilgi.Size = new System.Drawing.Size(420, 15);
            this.lblBilgi.TabIndex = 3;
            this.lblBilgi.Text = "Hücrelere tıklayarak düzenleyin; yeni kayıt için en üstteki boş satırı kullanın.";
            //
            // tabControl
            //
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 52);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedTabPage = this.tabGemi;
            this.tabControl.Size = new System.Drawing.Size(1140, 709);
            this.tabControl.TabIndex = 1;
            this.tabControl.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabGemi,
            this.tabRihtim,
            this.tabMusteri});
            //
            // tabGemi
            //
            this.tabGemi.Controls.Add(this.gridGemi);
            this.tabGemi.Name = "tabGemi";
            this.tabGemi.Size = new System.Drawing.Size(1138, 680);
            this.tabGemi.Text = "Gemiler";
            //
            // gridGemi
            //
            this.gridGemi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridGemi.Location = new System.Drawing.Point(0, 0);
            this.gridGemi.MainView = this.gvGemi;
            this.gridGemi.Name = "gridGemi";
            this.gridGemi.Size = new System.Drawing.Size(1138, 680);
            this.gridGemi.TabIndex = 0;
            this.gridGemi.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvGemi});
            //
            // gvGemi
            //
            this.gvGemi.GridControl = this.gridGemi;
            this.gvGemi.Name = "gvGemi";
            //
            // tabRihtim
            //
            this.tabRihtim.Controls.Add(this.gridRihtim);
            this.tabRihtim.Name = "tabRihtim";
            this.tabRihtim.Size = new System.Drawing.Size(1138, 680);
            this.tabRihtim.Text = "Rıhtımlar";
            //
            // gridRihtim
            //
            this.gridRihtim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRihtim.Location = new System.Drawing.Point(0, 0);
            this.gridRihtim.MainView = this.gvRihtim;
            this.gridRihtim.Name = "gridRihtim";
            this.gridRihtim.Size = new System.Drawing.Size(1138, 680);
            this.gridRihtim.TabIndex = 0;
            this.gridRihtim.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvRihtim});
            //
            // gvRihtim
            //
            this.gvRihtim.GridControl = this.gridRihtim;
            this.gvRihtim.Name = "gvRihtim";
            //
            // tabMusteri
            //
            this.tabMusteri.Controls.Add(this.gridMusteri);
            this.tabMusteri.Name = "tabMusteri";
            this.tabMusteri.Size = new System.Drawing.Size(1138, 680);
            this.tabMusteri.Text = "Müşteriler";
            //
            // gridMusteri
            //
            this.gridMusteri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMusteri.Location = new System.Drawing.Point(0, 0);
            this.gridMusteri.MainView = this.gvMusteri;
            this.gridMusteri.Name = "gridMusteri";
            this.gridMusteri.Size = new System.Drawing.Size(1138, 680);
            this.gridMusteri.TabIndex = 0;
            this.gridMusteri.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvMusteri});
            //
            // gvMusteri
            //
            this.gvMusteri.GridControl = this.gridMusteri;
            this.gvMusteri.Name = "gvMusteri";
            //
            // TanimlarModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.stackAraclar);
            this.Name = "TanimlarModulu";
            this.Size = new System.Drawing.Size(1140, 761);
            this.stackAraclar.ResumeLayout(false);
            this.stackAraclar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabGemi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridGemi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGemi)).EndInit();
            this.tabRihtim.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRihtim)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvRihtim)).EndInit();
            this.tabMusteri.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMusteri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvMusteri)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.Utils.Layout.StackPanel stackAraclar;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraTab.XtraTabControl tabControl;
        private DevExpress.XtraTab.XtraTabPage tabGemi;
        private DevExpress.XtraTab.XtraTabPage tabRihtim;
        private DevExpress.XtraTab.XtraTabPage tabMusteri;
        private DevExpress.XtraGrid.GridControl gridGemi;
        private DevExpress.XtraGrid.Views.Grid.GridView gvGemi;
        private DevExpress.XtraGrid.GridControl gridRihtim;
        private DevExpress.XtraGrid.Views.Grid.GridView gvRihtim;
        private DevExpress.XtraGrid.GridControl gridMusteri;
        private DevExpress.XtraGrid.Views.Grid.GridView gvMusteri;
    }
}
