namespace AkilliLiman.UI
{
    partial class AnaForm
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
            this.components = new System.ComponentModel.Container();
            this.fluentDesignFormContainer1 = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            this.accordionControl1 = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.grpOperasyon = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmPano = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmKonteyner = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmGemi = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmSaha = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.grpAkilli = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmUyari = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmAsistan = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmKapi = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.grpYonetim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.elmTanimlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.fluentDesignFormControl1 = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this.lblAiDurum = new DevExpress.XtraBars.BarStaticItem();
            this.lblSaat = new DevExpress.XtraBars.BarStaticItem();
            this.skinDropDownButtonItem1 = new DevExpress.XtraBars.SkinDropDownButtonItem();
            this.skinPaletteDropDownButtonItem1 = new DevExpress.XtraBars.SkinPaletteDropDownButtonItem();
            this.timerSaat = new System.Windows.Forms.Timer(this.components);
            this.timerTarama = new System.Windows.Forms.Timer(this.components);
            this.alertControl1 = new DevExpress.XtraBars.Alerter.AlertControl(this.components);
            this.sayfaBasligi = new AkilliLiman.UI.Kontroller.SayfaBasligi();
            this.durumCubugu = new AkilliLiman.UI.Kontroller.DurumCubugu();
            ((System.ComponentModel.ISupportInitialize)(this.accordionControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentDesignFormControl1)).BeginInit();
            this.SuspendLayout();
            //
            // fluentDesignFormContainer1
            //
            this.fluentDesignFormContainer1.Controls.Add(this.sayfaBasligi);
            this.fluentDesignFormContainer1.Controls.Add(this.durumCubugu);
            this.fluentDesignFormContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fluentDesignFormContainer1.Location = new System.Drawing.Point(260, 39);
            this.fluentDesignFormContainer1.Name = "fluentDesignFormContainer1";
            this.fluentDesignFormContainer1.Size = new System.Drawing.Size(1140, 761);
            this.fluentDesignFormContainer1.TabIndex = 0;
            //
            // accordionControl1
            //
            this.accordionControl1.Dock = System.Windows.Forms.DockStyle.Left;
            this.accordionControl1.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.grpOperasyon,
            this.grpAkilli,
            this.grpYonetim});
            this.accordionControl1.Location = new System.Drawing.Point(0, 39);
            this.accordionControl1.Name = "accordionControl1";
            this.accordionControl1.OptionsMinimizing.AllowMinimizeMode = DevExpress.Utils.DefaultBoolean.True;
            this.accordionControl1.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            this.accordionControl1.Size = new System.Drawing.Size(260, 761);
            this.accordionControl1.TabIndex = 1;
            this.accordionControl1.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            this.accordionControl1.ElementClick += new DevExpress.XtraBars.Navigation.ElementClickEventHandler(this.accordionControl1_ElementClick);
            //
            // grpOperasyon
            //
            this.grpOperasyon.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elmPano,
            this.elmKonteyner,
            this.elmGemi,
            this.elmSaha});
            this.grpOperasyon.Expanded = true;
            this.grpOperasyon.Name = "grpOperasyon";
            this.grpOperasyon.Text = "Operasyon";
            //
            // elmPano
            //
            this.elmPano.Name = "elmPano";
            this.elmPano.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmPano.Text = "Ana Pano";
            //
            // elmKonteyner
            //
            this.elmKonteyner.Name = "elmKonteyner";
            this.elmKonteyner.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmKonteyner.Text = "Konteyner Takibi";
            //
            // elmGemi
            //
            this.elmGemi.Name = "elmGemi";
            this.elmGemi.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmGemi.Text = "Gemi ve Rıhtım Planı";
            //
            // elmSaha
            //
            this.elmSaha.Name = "elmSaha";
            this.elmSaha.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmSaha.Text = "Saha Haritası";
            //
            // grpAkilli
            //
            this.grpAkilli.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elmUyari,
            this.elmAsistan,
            this.elmKapi});
            this.grpAkilli.Expanded = true;
            this.grpAkilli.Name = "grpAkilli";
            this.grpAkilli.Text = "Yapay Zeka";
            //
            // elmUyari
            //
            this.elmUyari.Name = "elmUyari";
            this.elmUyari.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmUyari.Text = "Uyarılar ve Anomaliler";
            //
            // elmAsistan
            //
            this.elmAsistan.Name = "elmAsistan";
            this.elmAsistan.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmAsistan.Text = "AI Operasyon Asistanı";
            //
            // elmKapi
            //
            this.elmKapi.Name = "elmKapi";
            this.elmKapi.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmKapi.Text = "Akıllı Kapı (Görüntü AI)";
            //
            // grpYonetim
            //
            this.grpYonetim.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.elmTanimlar});
            this.grpYonetim.Expanded = true;
            this.grpYonetim.Name = "grpYonetim";
            this.grpYonetim.Text = "Yönetim";
            //
            // elmTanimlar
            //
            this.elmTanimlar.Name = "elmTanimlar";
            this.elmTanimlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.elmTanimlar.Text = "Tanımlar";
            //
            // fluentDesignFormControl1
            //
            this.fluentDesignFormControl1.FluentDesignForm = this;
            this.fluentDesignFormControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.lblAiDurum,
            this.lblSaat,
            this.skinDropDownButtonItem1,
            this.skinPaletteDropDownButtonItem1});
            this.fluentDesignFormControl1.Location = new System.Drawing.Point(0, 0);
            this.fluentDesignFormControl1.Name = "fluentDesignFormControl1";
            this.fluentDesignFormControl1.Size = new System.Drawing.Size(1400, 39);
            this.fluentDesignFormControl1.TabIndex = 2;
            this.fluentDesignFormControl1.TabStop = false;
            this.fluentDesignFormControl1.TitleItemLinks.Add(this.lblAiDurum);
            this.fluentDesignFormControl1.TitleItemLinks.Add(this.lblSaat);
            this.fluentDesignFormControl1.TitleItemLinks.Add(this.skinDropDownButtonItem1);
            this.fluentDesignFormControl1.TitleItemLinks.Add(this.skinPaletteDropDownButtonItem1);
            //
            // lblAiDurum
            //
            this.lblAiDurum.Caption = "AI: kontrol ediliyor...";
            this.lblAiDurum.Id = 0;
            this.lblAiDurum.Name = "lblAiDurum";
            this.lblAiDurum.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.lblAiDurum_ItemClick);
            //
            // lblSaat
            //
            this.lblSaat.Caption = "00:00";
            this.lblSaat.Id = 1;
            this.lblSaat.Name = "lblSaat";
            //
            // skinDropDownButtonItem1
            //
            this.skinDropDownButtonItem1.Hint = "Tema";
            this.skinDropDownButtonItem1.Id = 2;
            this.skinDropDownButtonItem1.Name = "skinDropDownButtonItem1";
            //
            // skinPaletteDropDownButtonItem1
            //
            this.skinPaletteDropDownButtonItem1.Hint = "Renk paleti";
            this.skinPaletteDropDownButtonItem1.Id = 3;
            this.skinPaletteDropDownButtonItem1.Name = "skinPaletteDropDownButtonItem1";
            //
            // timerSaat
            //
            this.timerSaat.Interval = 30000;
            this.timerSaat.Tick += new System.EventHandler(this.timerSaat_Tick);
            //
            // timerTarama
            //
            this.timerTarama.Interval = 120000;
            this.timerTarama.Tick += new System.EventHandler(this.timerTarama_Tick);
            //
            // alertControl1
            //
            this.alertControl1.AutoFormDelay = 9000;
            this.alertControl1.FormMaxCount = 3;
            this.alertControl1.ShowPinButton = false;
            this.alertControl1.AlertClick += new DevExpress.XtraBars.Alerter.AlertClickEventHandler(this.alertControl1_AlertClick);
            //
            // sayfaBasligi
            //
            this.sayfaBasligi.Dock = System.Windows.Forms.DockStyle.Top;
            this.sayfaBasligi.Location = new System.Drawing.Point(0, 0);
            this.sayfaBasligi.Name = "sayfaBasligi";
            this.sayfaBasligi.Size = new System.Drawing.Size(1140, 78);
            this.sayfaBasligi.TabIndex = 0;
            //
            // durumCubugu
            //
            this.durumCubugu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.durumCubugu.Location = new System.Drawing.Point(0, 733);
            this.durumCubugu.Name = "durumCubugu";
            this.durumCubugu.Size = new System.Drawing.Size(1140, 28);
            this.durumCubugu.TabIndex = 1;
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.ControlContainer = this.fluentDesignFormContainer1;
            this.Controls.Add(this.fluentDesignFormContainer1);
            this.Controls.Add(this.accordionControl1);
            this.Controls.Add(this.fluentDesignFormControl1);
            this.FluentDesignFormControl = this.fluentDesignFormControl1;
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "AnaForm";
            this.NavigationControl = this.accordionControl1;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Akıllı Liman ve Konteyner Takip Otomasyonu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.accordionControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fluentDesignFormControl1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer fluentDesignFormContainer1;
        private DevExpress.XtraBars.Navigation.AccordionControl accordionControl1;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl fluentDesignFormControl1;
        private DevExpress.XtraBars.Navigation.AccordionControlElement grpOperasyon;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmPano;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmKonteyner;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmGemi;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmSaha;
        private DevExpress.XtraBars.Navigation.AccordionControlElement grpAkilli;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmUyari;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmAsistan;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmKapi;
        private DevExpress.XtraBars.Navigation.AccordionControlElement grpYonetim;
        private DevExpress.XtraBars.Navigation.AccordionControlElement elmTanimlar;
        private DevExpress.XtraBars.BarStaticItem lblAiDurum;
        private DevExpress.XtraBars.BarStaticItem lblSaat;
        private DevExpress.XtraBars.SkinDropDownButtonItem skinDropDownButtonItem1;
        private DevExpress.XtraBars.SkinPaletteDropDownButtonItem skinPaletteDropDownButtonItem1;
        private System.Windows.Forms.Timer timerSaat;
        private System.Windows.Forms.Timer timerTarama;
        private DevExpress.XtraBars.Alerter.AlertControl alertControl1;
        private AkilliLiman.UI.Kontroller.SayfaBasligi sayfaBasligi;
        private AkilliLiman.UI.Kontroller.DurumCubugu durumCubugu;
    }
}
