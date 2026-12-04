namespace AkilliLiman.UI.Moduller
{
    partial class GemiModulu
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
            this.components = new System.ComponentModel.Container();
            this.stackAraclar = new DevExpress.Utils.Layout.StackPanel();
            this.btnYeni = new DevExpress.XtraEditors.SimpleButton();
            this.btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnYanasti = new DevExpress.XtraEditors.SimpleButton();
            this.btnAyrildi = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.chkGecmis = new DevExpress.XtraEditors.CheckEdit();
            this.tabControl = new DevExpress.XtraTab.XtraTabControl();
            this.tabListe = new DevExpress.XtraTab.XtraTabPage();
            this.gridZiyaret = new DevExpress.XtraGrid.GridControl();
            this.gvZiyaret = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tabPlan = new DevExpress.XtraTab.XtraTabPage();
            this.scheduler = new DevExpress.XtraScheduler.SchedulerControl();
            this.schedulerStorage = new DevExpress.XtraScheduler.SchedulerDataStorage(this.components);
            this.stackAraclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkGecmis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).BeginInit();
            this.tabControl.SuspendLayout();
            this.tabListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridZiyaret)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvZiyaret)).BeginInit();
            this.tabPlan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.scheduler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerStorage)).BeginInit();
            this.SuspendLayout();
            //
            // stackAraclar
            //
            this.stackAraclar.Controls.Add(this.btnYeni);
            this.stackAraclar.Controls.Add(this.btnDuzenle);
            this.stackAraclar.Controls.Add(this.btnYanasti);
            this.stackAraclar.Controls.Add(this.btnAyrildi);
            this.stackAraclar.Controls.Add(this.btnSil);
            this.stackAraclar.Controls.Add(this.btnExcel);
            this.stackAraclar.Controls.Add(this.btnYenile);
            this.stackAraclar.Controls.Add(this.chkGecmis);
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
            this.btnYeni.Size = new System.Drawing.Size(130, 34);
            this.btnYeni.TabIndex = 0;
            this.btnYeni.Text = "Yeni Ziyaret";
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
            // btnYanasti
            //
            this.btnYanasti.Name = "btnYanasti";
            this.btnYanasti.Size = new System.Drawing.Size(130, 34);
            this.btnYanasti.TabIndex = 2;
            this.btnYanasti.Text = "Rıhtıma Yanaştı";
            this.btnYanasti.Click += new System.EventHandler(this.btnYanasti_Click);
            //
            // btnAyrildi
            //
            this.btnAyrildi.Name = "btnAyrildi";
            this.btnAyrildi.Size = new System.Drawing.Size(130, 34);
            this.btnAyrildi.TabIndex = 3;
            this.btnAyrildi.Text = "Rıhtımdan Ayrıldı";
            this.btnAyrildi.Click += new System.EventHandler(this.btnAyrildi_Click);
            //
            // btnSil
            //
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(100, 34);
            this.btnSil.TabIndex = 4;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // btnExcel
            //
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(100, 34);
            this.btnExcel.TabIndex = 5;
            this.btnExcel.Text = "Excel";
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            //
            // btnYenile
            //
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(100, 34);
            this.btnYenile.TabIndex = 6;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            //
            // chkGecmis
            //
            this.chkGecmis.Name = "chkGecmis";
            this.chkGecmis.Properties.Caption = "Geçmiş seferleri de göster";
            this.chkGecmis.Size = new System.Drawing.Size(190, 22);
            this.chkGecmis.TabIndex = 7;
            this.chkGecmis.CheckedChanged += new System.EventHandler(this.chkGecmis_CheckedChanged);
            //
            // tabControl
            //
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 52);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedTabPage = this.tabListe;
            this.tabControl.Size = new System.Drawing.Size(1140, 709);
            this.tabControl.TabIndex = 1;
            this.tabControl.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tabListe,
            this.tabPlan});
            this.tabControl.SelectedPageChanged += new DevExpress.XtraTab.TabPageChangedEventHandler(this.tabControl_SelectedPageChanged);
            //
            // tabListe
            //
            this.tabListe.Controls.Add(this.gridZiyaret);
            this.tabListe.Name = "tabListe";
            this.tabListe.Size = new System.Drawing.Size(1138, 680);
            this.tabListe.Text = "Gemi Ziyaretleri";
            //
            // gridZiyaret
            //
            this.gridZiyaret.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridZiyaret.Location = new System.Drawing.Point(0, 0);
            this.gridZiyaret.MainView = this.gvZiyaret;
            this.gridZiyaret.Name = "gridZiyaret";
            this.gridZiyaret.Size = new System.Drawing.Size(1138, 680);
            this.gridZiyaret.TabIndex = 0;
            this.gridZiyaret.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvZiyaret});
            //
            // gvZiyaret
            //
            this.gvZiyaret.GridControl = this.gridZiyaret;
            this.gvZiyaret.Name = "gvZiyaret";
            this.gvZiyaret.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.gvZiyaret_RowCellStyle);
            this.gvZiyaret.DoubleClick += new System.EventHandler(this.gvZiyaret_DoubleClick);
            //
            // tabPlan
            //
            this.tabPlan.Controls.Add(this.scheduler);
            this.tabPlan.Name = "tabPlan";
            this.tabPlan.Size = new System.Drawing.Size(1138, 680);
            this.tabPlan.Text = "Rıhtım Planı (Zaman Çizelgesi)";
            //
            // scheduler
            //
            this.scheduler.DataStorage = this.schedulerStorage;
            this.scheduler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scheduler.Location = new System.Drawing.Point(0, 0);
            this.scheduler.Name = "scheduler";
            this.scheduler.Size = new System.Drawing.Size(1138, 680);
            this.scheduler.TabIndex = 0;
            this.scheduler.AppointmentViewInfoCustomizing += new DevExpress.XtraScheduler.AppointmentViewInfoCustomizingEventHandler(this.scheduler_AppointmentViewInfoCustomizing);
            this.scheduler.EditAppointmentFormShowing += new DevExpress.XtraScheduler.AppointmentFormEventHandler(this.scheduler_EditAppointmentFormShowing);
            //
            // GemiModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.stackAraclar);
            this.Name = "GemiModulu";
            this.Size = new System.Drawing.Size(1140, 761);
            this.stackAraclar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chkGecmis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl)).EndInit();
            this.tabControl.ResumeLayout(false);
            this.tabListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridZiyaret)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvZiyaret)).EndInit();
            this.tabPlan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.scheduler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schedulerStorage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.Utils.Layout.StackPanel stackAraclar;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnYanasti;
        private DevExpress.XtraEditors.SimpleButton btnAyrildi;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.CheckEdit chkGecmis;
        private DevExpress.XtraTab.XtraTabControl tabControl;
        private DevExpress.XtraTab.XtraTabPage tabListe;
        private DevExpress.XtraTab.XtraTabPage tabPlan;
        private DevExpress.XtraGrid.GridControl gridZiyaret;
        private DevExpress.XtraGrid.Views.Grid.GridView gvZiyaret;
        private DevExpress.XtraScheduler.SchedulerControl scheduler;
        private DevExpress.XtraScheduler.SchedulerDataStorage schedulerStorage;
    }
}
