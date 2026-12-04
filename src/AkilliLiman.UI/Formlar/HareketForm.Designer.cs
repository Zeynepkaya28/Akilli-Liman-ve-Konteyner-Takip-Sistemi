namespace AkilliLiman.UI.Formlar
{
    partial class HareketForm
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
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.lblKonteyner = new DevExpress.XtraEditors.LabelControl();
            this.cmbTip = new DevExpress.XtraEditors.ImageComboBoxEdit();
            this.dtTarih = new DevExpress.XtraEditors.DateEdit();
            this.cmbBlok = new DevExpress.XtraEditors.ComboBoxEdit();
            this.spnBay = new DevExpress.XtraEditors.SpinEdit();
            this.spnSira = new DevExpress.XtraEditors.SpinEdit();
            this.lkpZiyaret = new DevExpress.XtraEditors.LookUpEdit();
            this.cmbEkipman = new DevExpress.XtraEditors.ComboBoxEdit();
            this.txtOperator = new DevExpress.XtraEditors.TextEdit();
            this.memoAciklama = new DevExpress.XtraEditors.MemoEdit();
            this.btnOneri = new DevExpress.XtraEditors.SimpleButton();
            this.gridOneri = new DevExpress.XtraGrid.GridControl();
            this.gvOneri = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lciKonteyner = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTip = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciTarih = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBlok = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciBay = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciSira = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciZiyaret = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciEkipman = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciOperator = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciAciklama = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciOneriBtn = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciOneri = new DevExpress.XtraLayout.LayoutControlItem();
            this.bosluk = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lciKaydet = new DevExpress.XtraLayout.LayoutControlItem();
            this.lciIptal = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTip.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTarih.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTarih.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbBlok.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnBay.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSira.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpZiyaret.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEkipman.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOperator.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAciklama.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridOneri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvOneri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciKonteyner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTarih)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBlok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSira)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciZiyaret)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEkipman)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciOperator)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAciklama)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciOneriBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciOneri)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bosluk)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciKaydet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIptal)).BeginInit();
            this.SuspendLayout();
            //
            // layoutControl1
            //
            this.layoutControl1.Controls.Add(this.lblKonteyner);
            this.layoutControl1.Controls.Add(this.cmbTip);
            this.layoutControl1.Controls.Add(this.dtTarih);
            this.layoutControl1.Controls.Add(this.cmbBlok);
            this.layoutControl1.Controls.Add(this.spnBay);
            this.layoutControl1.Controls.Add(this.spnSira);
            this.layoutControl1.Controls.Add(this.lkpZiyaret);
            this.layoutControl1.Controls.Add(this.cmbEkipman);
            this.layoutControl1.Controls.Add(this.txtOperator);
            this.layoutControl1.Controls.Add(this.memoAciklama);
            this.layoutControl1.Controls.Add(this.btnOneri);
            this.layoutControl1.Controls.Add(this.gridOneri);
            this.layoutControl1.Controls.Add(this.btnKaydet);
            this.layoutControl1.Controls.Add(this.btnIptal);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(720, 700);
            this.layoutControl1.TabIndex = 0;
            //
            // lblKonteyner
            //
            this.lblKonteyner.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblKonteyner.Appearance.Options.UseFont = true;
            this.lblKonteyner.Location = new System.Drawing.Point(12, 12);
            this.lblKonteyner.Name = "lblKonteyner";
            this.lblKonteyner.Size = new System.Drawing.Size(696, 20);
            this.lblKonteyner.StyleController = this.layoutControl1;
            this.lblKonteyner.TabIndex = 0;
            this.lblKonteyner.Text = "Konteyner";
            //
            // cmbTip
            //
            this.cmbTip.Location = new System.Drawing.Point(132, 36);
            this.cmbTip.Name = "cmbTip";
            this.cmbTip.Size = new System.Drawing.Size(576, 20);
            this.cmbTip.StyleController = this.layoutControl1;
            this.cmbTip.TabIndex = 1;
            this.cmbTip.SelectedIndexChanged += new System.EventHandler(this.cmbTip_SelectedIndexChanged);
            //
            // dtTarih
            //
            this.dtTarih.EditValue = null;
            this.dtTarih.Location = new System.Drawing.Point(132, 60);
            this.dtTarih.Name = "dtTarih";
            this.dtTarih.Size = new System.Drawing.Size(576, 20);
            this.dtTarih.StyleController = this.layoutControl1;
            this.dtTarih.TabIndex = 2;
            //
            // cmbBlok
            //
            this.cmbBlok.Location = new System.Drawing.Point(132, 84);
            this.cmbBlok.Name = "cmbBlok";
            this.cmbBlok.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cmbBlok.Size = new System.Drawing.Size(180, 20);
            this.cmbBlok.StyleController = this.layoutControl1;
            this.cmbBlok.TabIndex = 3;
            this.cmbBlok.SelectedIndexChanged += new System.EventHandler(this.cmbBlok_SelectedIndexChanged);
            //
            // spnBay
            //
            this.spnBay.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spnBay.Location = new System.Drawing.Point(368, 84);
            this.spnBay.Name = "spnBay";
            this.spnBay.Properties.IsFloatValue = false;
            this.spnBay.Properties.MaxValue = new decimal(new int[] { 10, 0, 0, 0 });
            this.spnBay.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spnBay.Size = new System.Drawing.Size(120, 20);
            this.spnBay.StyleController = this.layoutControl1;
            this.spnBay.TabIndex = 4;
            //
            // spnSira
            //
            this.spnSira.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spnSira.Location = new System.Drawing.Point(544, 84);
            this.spnSira.Name = "spnSira";
            this.spnSira.Properties.IsFloatValue = false;
            this.spnSira.Properties.MaxValue = new decimal(new int[] { 6, 0, 0, 0 });
            this.spnSira.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.spnSira.Size = new System.Drawing.Size(164, 20);
            this.spnSira.StyleController = this.layoutControl1;
            this.spnSira.TabIndex = 5;
            //
            // lkpZiyaret
            //
            this.lkpZiyaret.Location = new System.Drawing.Point(132, 108);
            this.lkpZiyaret.Name = "lkpZiyaret";
            this.lkpZiyaret.Size = new System.Drawing.Size(576, 20);
            this.lkpZiyaret.StyleController = this.layoutControl1;
            this.lkpZiyaret.TabIndex = 6;
            //
            // cmbEkipman
            //
            this.cmbEkipman.Location = new System.Drawing.Point(132, 132);
            this.cmbEkipman.Name = "cmbEkipman";
            this.cmbEkipman.Properties.Items.AddRange(new object[] {
            "STS-01",
            "STS-02",
            "STS-03",
            "RTG-01",
            "RTG-02",
            "RTG-03",
            "RS-01",
            "RS-02"});
            this.cmbEkipman.Size = new System.Drawing.Size(576, 20);
            this.cmbEkipman.StyleController = this.layoutControl1;
            this.cmbEkipman.TabIndex = 7;
            //
            // txtOperator
            //
            this.txtOperator.Location = new System.Drawing.Point(132, 156);
            this.txtOperator.Name = "txtOperator";
            this.txtOperator.Properties.MaxLength = 50;
            this.txtOperator.Size = new System.Drawing.Size(576, 20);
            this.txtOperator.StyleController = this.layoutControl1;
            this.txtOperator.TabIndex = 8;
            //
            // memoAciklama
            //
            this.memoAciklama.Location = new System.Drawing.Point(132, 180);
            this.memoAciklama.Name = "memoAciklama";
            this.memoAciklama.Properties.MaxLength = 300;
            this.memoAciklama.Size = new System.Drawing.Size(576, 50);
            this.memoAciklama.StyleController = this.layoutControl1;
            this.memoAciklama.TabIndex = 9;
            //
            // btnOneri
            //
            this.btnOneri.Location = new System.Drawing.Point(12, 234);
            this.btnOneri.Name = "btnOneri";
            this.btnOneri.Size = new System.Drawing.Size(696, 34);
            this.btnOneri.StyleController = this.layoutControl1;
            this.btnOneri.TabIndex = 10;
            this.btnOneri.Text = "AI Yerleşim Önerisi Al (rehandle, ağırlık, gruplama ve güvenlik kurallarına göre)";
            this.btnOneri.Click += new System.EventHandler(this.btnOneri_Click);
            //
            // gridOneri
            //
            this.gridOneri.Location = new System.Drawing.Point(12, 288);
            this.gridOneri.MainView = this.gvOneri;
            this.gridOneri.Name = "gridOneri";
            this.gridOneri.Size = new System.Drawing.Size(696, 340);
            this.gridOneri.TabIndex = 11;
            this.gridOneri.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvOneri});
            //
            // gvOneri
            //
            this.gvOneri.GridControl = this.gridOneri;
            this.gvOneri.Name = "gvOneri";
            this.gvOneri.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvOneri_FocusedRowChanged);
            //
            // btnKaydet
            //
            this.btnKaydet.Location = new System.Drawing.Point(466, 642);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(118, 36);
            this.btnKaydet.StyleController = this.layoutControl1;
            this.btnKaydet.TabIndex = 12;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // btnIptal
            //
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(590, 642);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(118, 36);
            this.btnIptal.StyleController = this.layoutControl1;
            this.btnIptal.TabIndex = 13;
            this.btnIptal.Text = "Vazgeç";
            //
            // Root
            //
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciKonteyner,
            this.lciTip,
            this.lciTarih,
            this.lciBlok,
            this.lciBay,
            this.lciSira,
            this.lciZiyaret,
            this.lciEkipman,
            this.lciOperator,
            this.lciAciklama,
            this.lciOneriBtn,
            this.lciOneri,
            this.bosluk,
            this.lciKaydet,
            this.lciIptal});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(720, 700);
            this.Root.TextVisible = false;
            //
            // lciKonteyner
            //
            this.lciKonteyner.Control = this.lblKonteyner;
            this.lciKonteyner.Location = new System.Drawing.Point(0, 0);
            this.lciKonteyner.Name = "lciKonteyner";
            this.lciKonteyner.Size = new System.Drawing.Size(700, 24);
            this.lciKonteyner.TextSize = new System.Drawing.Size(0, 0);
            this.lciKonteyner.TextVisible = false;
            //
            // lciTip
            //
            this.lciTip.Control = this.cmbTip;
            this.lciTip.Location = new System.Drawing.Point(0, 24);
            this.lciTip.Name = "lciTip";
            this.lciTip.Size = new System.Drawing.Size(700, 24);
            this.lciTip.Text = "Hareket Tipi";
            this.lciTip.TextSize = new System.Drawing.Size(108, 13);
            //
            // lciTarih
            //
            this.lciTarih.Control = this.dtTarih;
            this.lciTarih.Location = new System.Drawing.Point(0, 48);
            this.lciTarih.Name = "lciTarih";
            this.lciTarih.Size = new System.Drawing.Size(700, 24);
            this.lciTarih.Text = "Tarih / Saat";
            this.lciTarih.TextSize = new System.Drawing.Size(108, 13);
            //
            // lciBlok
            //
            this.lciBlok.Control = this.cmbBlok;
            this.lciBlok.Location = new System.Drawing.Point(0, 72);
            this.lciBlok.Name = "lciBlok";
            this.lciBlok.Size = new System.Drawing.Size(304, 24);
            this.lciBlok.Text = "Hedef Blok";
            this.lciBlok.TextSize = new System.Drawing.Size(108, 13);
            //
            // lciBay
            //
            this.lciBay.Control = this.spnBay;
            this.lciBay.Location = new System.Drawing.Point(304, 72);
            this.lciBay.Name = "lciBay";
            this.lciBay.Size = new System.Drawing.Size(176, 24);
            this.lciBay.Text = "Bay";
            this.lciBay.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lciBay.TextSize = new System.Drawing.Size(20, 13);
            this.lciBay.TextToControlDistance = 12;
            //
            // lciSira
            //
            this.lciSira.Control = this.spnSira;
            this.lciSira.Location = new System.Drawing.Point(480, 72);
            this.lciSira.Name = "lciSira";
            this.lciSira.Size = new System.Drawing.Size(220, 24);
            this.lciSira.Text = "Sıra";
            this.lciSira.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lciSira.TextSize = new System.Drawing.Size(22, 13);
            this.lciSira.TextToControlDistance = 12;
            //
            // lciZiyaret
            //
            this.lciZiyaret.Control = this.lkpZiyaret;
            this.lciZiyaret.Location = new System.Drawing.Point(0, 96);
            this.lciZiyaret.Name = "lciZiyaret";
            this.lciZiyaret.Size = new System.Drawing.Size(700, 24);
            this.lciZiyaret.Text = "Yüklenecek Gemi";
            this.lciZiyaret.TextSize = new System.Drawing.Size(108, 13);
            //
            // lciEkipman
            //
            this.lciEkipman.Control = this.cmbEkipman;
            this.lciEkipman.Location = new System.Drawing.Point(0, 120);
            this.lciEkipman.Name = "lciEkipman";
            this.lciEkipman.Size = new System.Drawing.Size(700, 24);
            this.lciEkipman.Text = "Ekipman";
            this.lciEkipman.TextSize = new System.Drawing.Size(108, 13);
            //
            // lciOperator
            //
            this.lciOperator.Control = this.txtOperator;
            this.lciOperator.Location = new System.Drawing.Point(0, 144);
            this.lciOperator.Name = "lciOperator";
            this.lciOperator.Size = new System.Drawing.Size(700, 24);
            this.lciOperator.Text = "Operatör";
            this.lciOperator.TextSize = new System.Drawing.Size(108, 13);
            //
            // lciAciklama
            //
            this.lciAciklama.Control = this.memoAciklama;
            this.lciAciklama.Location = new System.Drawing.Point(0, 168);
            this.lciAciklama.Name = "lciAciklama";
            this.lciAciklama.Size = new System.Drawing.Size(700, 54);
            this.lciAciklama.Text = "Açıklama";
            this.lciAciklama.TextSize = new System.Drawing.Size(108, 13);
            //
            // lciOneriBtn
            //
            this.lciOneriBtn.Control = this.btnOneri;
            this.lciOneriBtn.Location = new System.Drawing.Point(0, 222);
            this.lciOneriBtn.Name = "lciOneriBtn";
            this.lciOneriBtn.Size = new System.Drawing.Size(700, 38);
            this.lciOneriBtn.TextSize = new System.Drawing.Size(0, 0);
            this.lciOneriBtn.TextVisible = false;
            //
            // lciOneri
            //
            this.lciOneri.Control = this.gridOneri;
            this.lciOneri.Location = new System.Drawing.Point(0, 260);
            this.lciOneri.Name = "lciOneri";
            this.lciOneri.Size = new System.Drawing.Size(700, 370);
            this.lciOneri.Text = "Önerilen konumlar (bir satır seçince hedef alanları otomatik dolar)";
            this.lciOneri.TextLocation = DevExpress.Utils.Locations.Top;
            this.lciOneri.TextSize = new System.Drawing.Size(108, 13);
            //
            // bosluk
            //
            this.bosluk.AllowHotTrack = false;
            this.bosluk.Location = new System.Drawing.Point(0, 630);
            this.bosluk.Name = "bosluk";
            this.bosluk.Size = new System.Drawing.Size(454, 40);
            this.bosluk.TextSize = new System.Drawing.Size(0, 0);
            //
            // lciKaydet
            //
            this.lciKaydet.Control = this.btnKaydet;
            this.lciKaydet.Location = new System.Drawing.Point(454, 630);
            this.lciKaydet.Name = "lciKaydet";
            this.lciKaydet.Size = new System.Drawing.Size(123, 40);
            this.lciKaydet.TextSize = new System.Drawing.Size(0, 0);
            this.lciKaydet.TextVisible = false;
            //
            // lciIptal
            //
            this.lciIptal.Control = this.btnIptal;
            this.lciIptal.Location = new System.Drawing.Point(577, 630);
            this.lciIptal.Name = "lciIptal";
            this.lciIptal.Size = new System.Drawing.Size(123, 40);
            this.lciIptal.TextSize = new System.Drawing.Size(0, 0);
            this.lciIptal.TextVisible = false;
            //
            // HareketForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(720, 700);
            this.Controls.Add(this.layoutControl1);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(640, 560);
            this.Name = "HareketForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Konteyner Hareketi";
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cmbTip.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTarih.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTarih.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbBlok.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnBay.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSira.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpZiyaret.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbEkipman.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOperator.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAciklama.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridOneri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvOneri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciKonteyner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTarih)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBlok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciBay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSira)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciZiyaret)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEkipman)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciOperator)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAciklama)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciOneriBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciOneri)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bosluk)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciKaydet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciIptal)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.LabelControl lblKonteyner;
        private DevExpress.XtraEditors.ImageComboBoxEdit cmbTip;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.ComboBoxEdit cmbBlok;
        private DevExpress.XtraEditors.SpinEdit spnBay;
        private DevExpress.XtraEditors.SpinEdit spnSira;
        private DevExpress.XtraEditors.LookUpEdit lkpZiyaret;
        private DevExpress.XtraEditors.ComboBoxEdit cmbEkipman;
        private DevExpress.XtraEditors.TextEdit txtOperator;
        private DevExpress.XtraEditors.MemoEdit memoAciklama;
        private DevExpress.XtraEditors.SimpleButton btnOneri;
        private DevExpress.XtraGrid.GridControl gridOneri;
        private DevExpress.XtraGrid.Views.Grid.GridView gvOneri;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraLayout.LayoutControlItem lciKonteyner;
        private DevExpress.XtraLayout.LayoutControlItem lciTip;
        private DevExpress.XtraLayout.LayoutControlItem lciTarih;
        private DevExpress.XtraLayout.LayoutControlItem lciBlok;
        private DevExpress.XtraLayout.LayoutControlItem lciBay;
        private DevExpress.XtraLayout.LayoutControlItem lciSira;
        private DevExpress.XtraLayout.LayoutControlItem lciZiyaret;
        private DevExpress.XtraLayout.LayoutControlItem lciEkipman;
        private DevExpress.XtraLayout.LayoutControlItem lciOperator;
        private DevExpress.XtraLayout.LayoutControlItem lciAciklama;
        private DevExpress.XtraLayout.LayoutControlItem lciOneriBtn;
        private DevExpress.XtraLayout.LayoutControlItem lciOneri;
        private DevExpress.XtraLayout.EmptySpaceItem bosluk;
        private DevExpress.XtraLayout.LayoutControlItem lciKaydet;
        private DevExpress.XtraLayout.LayoutControlItem lciIptal;
    }
}
