namespace AkilliLiman.UI.Moduller
{
    partial class PanoModulu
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
            this.bant = new AkilliLiman.UI.Kontroller.KarsilamaBandi();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.tablePanel1 = new DevExpress.Utils.Layout.TablePanel();
            this.kpiSaha = new AkilliLiman.UI.Kontroller.KpiKarti();
            this.kpiDoluluk = new AkilliLiman.UI.Kontroller.KpiKarti();
            this.kpiGemi = new AkilliLiman.UI.Kontroller.KpiKarti();
            this.kpiUyari = new AkilliLiman.UI.Kontroller.KpiKarti();
            this.kpiHareket = new AkilliLiman.UI.Kontroller.KpiKarti();
            this.kpiBekleme = new AkilliLiman.UI.Kontroller.KpiKarti();
            this.kpiReefer = new AkilliLiman.UI.Kontroller.KpiKarti();
            this.kpiAi = new AkilliLiman.UI.Kontroller.KpiKarti();
            this.chartDurum = new DevExpress.XtraCharts.ChartControl();
            this.chartBlok = new DevExpress.XtraCharts.ChartControl();
            this.chartHareket = new DevExpress.XtraCharts.ChartControl();
            this.grpAi = new DevExpress.XtraEditors.GroupControl();
            this.memoAi = new DevExpress.XtraEditors.MemoEdit();
            this.pnlAiAlt = new DevExpress.XtraEditors.PanelControl();
            this.btnAiOzet = new DevExpress.XtraEditors.SimpleButton();
            this.bant.SuspendLayout();
            this.tablePanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDurum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBlok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHareket)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAi)).BeginInit();
            this.grpAi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoAi.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAiAlt)).BeginInit();
            this.pnlAiAlt.SuspendLayout();
            this.SuspendLayout();
            //
            // bant
            //
            this.bant.AltBaslik = "Limanın anlık durumu ve yapay zeka öngörüleri";
            this.bant.Controls.Add(this.btnYenile);
            this.bant.Dock = System.Windows.Forms.DockStyle.Top;
            this.bant.Location = new System.Drawing.Point(0, 0);
            this.bant.Name = "bant";
            this.bant.Size = new System.Drawing.Size(1140, 128);
            this.bant.TabIndex = 0;
            //
            // btnYenile
            //
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.Location = new System.Drawing.Point(1000, 28);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(110, 34);
            this.btnYenile.TabIndex = 0;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            //
            // tablePanel1
            //
            this.tablePanel1.Columns.AddRange(new DevExpress.Utils.Layout.TablePanelColumn[] {
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 25F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 25F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 25F),
            new DevExpress.Utils.Layout.TablePanelColumn(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 25F)});
            this.tablePanel1.Controls.Add(this.kpiSaha);
            this.tablePanel1.Controls.Add(this.kpiDoluluk);
            this.tablePanel1.Controls.Add(this.kpiGemi);
            this.tablePanel1.Controls.Add(this.kpiUyari);
            this.tablePanel1.Controls.Add(this.kpiHareket);
            this.tablePanel1.Controls.Add(this.kpiBekleme);
            this.tablePanel1.Controls.Add(this.kpiReefer);
            this.tablePanel1.Controls.Add(this.kpiAi);
            this.tablePanel1.Controls.Add(this.chartDurum);
            this.tablePanel1.Controls.Add(this.chartBlok);
            this.tablePanel1.Controls.Add(this.chartHareket);
            this.tablePanel1.Controls.Add(this.grpAi);
            this.tablePanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePanel1.Location = new System.Drawing.Point(0, 128);
            this.tablePanel1.Name = "tablePanel1";
            this.tablePanel1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 8);
            this.tablePanel1.Rows.AddRange(new DevExpress.Utils.Layout.TablePanelRow[] {
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 118F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Absolute, 118F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 52F),
            new DevExpress.Utils.Layout.TablePanelRow(DevExpress.Utils.Layout.TablePanelEntityStyle.Relative, 48F)});
            this.tablePanel1.Size = new System.Drawing.Size(1140, 633);
            this.tablePanel1.TabIndex = 1;
            this.tablePanel1.UseSkinIndents = true;
            //
            // kpiSaha
            //
            this.kpiSaha.AltBilgi = "TEU";
            this.kpiSaha.Baslik = "Sahadaki Konteyner";
            this.kpiSaha.IkonYolu = "svgimages/icon builder/shopping_package.svg";
            this.tablePanel1.SetCell(this.kpiSaha, 0, 0);
            this.kpiSaha.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiSaha.Name = "kpiSaha";
            this.kpiSaha.TabIndex = 0;
            this.kpiSaha.Click += new System.EventHandler(this.kpiSaha_Click);
            //
            // kpiDoluluk
            //
            this.kpiDoluluk.AltBilgi = "toplam kapasiteye göre";
            this.kpiDoluluk.Baslik = "Saha Doluluğu";
            this.kpiDoluluk.IkonYolu = "svgimages/icon builder/travel_map.svg";
            this.tablePanel1.SetCell(this.kpiDoluluk, 0, 1);
            this.kpiDoluluk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiDoluluk.Name = "kpiDoluluk";
            this.kpiDoluluk.TabIndex = 1;
            this.kpiDoluluk.Click += new System.EventHandler(this.kpiDoluluk_Click);
            //
            // kpiGemi
            //
            this.kpiGemi.AltBilgi = "48 saat içinde beklenen";
            this.kpiGemi.Baslik = "Rıhtımdaki Gemi";
            this.kpiGemi.IkonYolu = "svgimages/icon builder/travel_ship.svg";
            this.tablePanel1.SetCell(this.kpiGemi, 0, 2);
            this.kpiGemi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiGemi.Name = "kpiGemi";
            this.kpiGemi.TabIndex = 2;
            this.kpiGemi.Click += new System.EventHandler(this.kpiGemi_Click);
            //
            // kpiUyari
            //
            this.kpiUyari.AltBilgi = "kritik";
            this.kpiUyari.Baslik = "Açık Uyarı";
            this.kpiUyari.IkonYolu = "svgimages/icon builder/security_warning.svg";
            this.tablePanel1.SetCell(this.kpiUyari, 0, 3);
            this.kpiUyari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiUyari.Name = "kpiUyari";
            this.kpiUyari.TabIndex = 3;
            this.kpiUyari.Click += new System.EventHandler(this.kpiUyari_Click);
            //
            // kpiHareket
            //
            this.kpiHareket.AltBilgi = "tahliye, yükleme, kapı, saha içi";
            this.kpiHareket.Baslik = "Bugünkü Hareket";
            this.kpiHareket.IkonYolu = "svgimages/outlook inspired/shipmenttransit.svg";
            this.tablePanel1.SetCell(this.kpiHareket, 1, 0);
            this.kpiHareket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiHareket.Name = "kpiHareket";
            this.kpiHareket.TabIndex = 4;
            this.kpiHareket.Click += new System.EventHandler(this.kpiSaha_Click);
            //
            // kpiBekleme
            //
            this.kpiBekleme.AltBilgi = "sahadaki konteynerler";
            this.kpiBekleme.Baslik = "Ortalama Bekleme";
            this.kpiBekleme.IkonYolu = "svgimages/icon builder/actions_clock.svg";
            this.tablePanel1.SetCell(this.kpiBekleme, 1, 1);
            this.kpiBekleme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiBekleme.Name = "kpiBekleme";
            this.kpiBekleme.TabIndex = 5;
            this.kpiBekleme.Click += new System.EventHandler(this.kpiSaha_Click);
            //
            // kpiReefer
            //
            this.kpiReefer.AltBilgi = "prize bağlı soğutmalı";
            this.kpiReefer.Baslik = "Soğuk Zincir";
            this.kpiReefer.IkonYolu = "svgimages/icon builder/weather_temperature.svg";
            this.tablePanel1.SetCell(this.kpiReefer, 1, 2);
            this.kpiReefer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiReefer.Name = "kpiReefer";
            this.kpiReefer.TabIndex = 6;
            this.kpiReefer.Click += new System.EventHandler(this.kpiDoluluk_Click);
            //
            // kpiAi
            //
            this.kpiAi.AltBilgi = "yerel dil modeli";
            this.kpiAi.Baslik = "AI Asistan";
            this.kpiAi.Deger = "—";
            this.kpiAi.IkonYolu = "svgimages/icon builder/business_idea.svg";
            this.tablePanel1.SetCell(this.kpiAi, 1, 3);
            this.kpiAi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiAi.Name = "kpiAi";
            this.kpiAi.TabIndex = 7;
            this.kpiAi.Click += new System.EventHandler(this.kpiAi_Click);
            //
            // chartDurum
            //
            this.tablePanel1.SetCell(this.chartDurum, 2, 0);
            this.tablePanel1.SetColumnSpan(this.chartDurum, 2);
            this.chartDurum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartDurum.Name = "chartDurum";
            this.chartDurum.TabIndex = 8;
            //
            // chartBlok
            //
            this.tablePanel1.SetCell(this.chartBlok, 2, 2);
            this.tablePanel1.SetColumnSpan(this.chartBlok, 2);
            this.chartBlok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartBlok.Name = "chartBlok";
            this.chartBlok.TabIndex = 9;
            //
            // chartHareket
            //
            this.tablePanel1.SetCell(this.chartHareket, 3, 0);
            this.tablePanel1.SetColumnSpan(this.chartHareket, 2);
            this.chartHareket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartHareket.Name = "chartHareket";
            this.chartHareket.TabIndex = 10;
            //
            // grpAi
            //
            this.tablePanel1.SetCell(this.grpAi, 3, 2);
            this.tablePanel1.SetColumnSpan(this.grpAi, 2);
            this.grpAi.Controls.Add(this.memoAi);
            this.grpAi.Controls.Add(this.pnlAiAlt);
            this.grpAi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAi.Name = "grpAi";
            this.grpAi.TabIndex = 11;
            this.grpAi.Text = "Yapay Zeka Öngörüleri";
            //
            // memoAi
            //
            this.memoAi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoAi.Name = "memoAi";
            this.memoAi.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.memoAi.Properties.Appearance.Options.UseFont = true;
            this.memoAi.Properties.ReadOnly = true;
            this.memoAi.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.memoAi.Properties.WordWrap = true;
            this.memoAi.TabIndex = 0;
            //
            // pnlAiAlt
            //
            this.pnlAiAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAiAlt.Controls.Add(this.btnAiOzet);
            this.pnlAiAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAiAlt.Name = "pnlAiAlt";
            this.pnlAiAlt.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.pnlAiAlt.Size = new System.Drawing.Size(500, 44);
            this.pnlAiAlt.TabIndex = 1;
            //
            // btnAiOzet
            //
            this.btnAiOzet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAiOzet.Name = "btnAiOzet";
            this.btnAiOzet.TabIndex = 0;
            this.btnAiOzet.Text = "AI ile Durum Özeti Üret";
            this.btnAiOzet.Click += new System.EventHandler(this.btnAiOzet_Click);
            //
            // PanoModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tablePanel1);
            this.Controls.Add(this.bant);
            this.Name = "PanoModulu";
            this.Size = new System.Drawing.Size(1140, 761);
            this.bant.ResumeLayout(false);
            this.tablePanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDurum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBlok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartHareket)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAi.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAiAlt)).EndInit();
            this.pnlAiAlt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpAi)).EndInit();
            this.grpAi.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AkilliLiman.UI.Kontroller.KarsilamaBandi bant;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.Utils.Layout.TablePanel tablePanel1;
        private AkilliLiman.UI.Kontroller.KpiKarti kpiSaha;
        private AkilliLiman.UI.Kontroller.KpiKarti kpiDoluluk;
        private AkilliLiman.UI.Kontroller.KpiKarti kpiGemi;
        private AkilliLiman.UI.Kontroller.KpiKarti kpiUyari;
        private AkilliLiman.UI.Kontroller.KpiKarti kpiHareket;
        private AkilliLiman.UI.Kontroller.KpiKarti kpiBekleme;
        private AkilliLiman.UI.Kontroller.KpiKarti kpiReefer;
        private AkilliLiman.UI.Kontroller.KpiKarti kpiAi;
        private DevExpress.XtraCharts.ChartControl chartDurum;
        private DevExpress.XtraCharts.ChartControl chartBlok;
        private DevExpress.XtraCharts.ChartControl chartHareket;
        private DevExpress.XtraEditors.GroupControl grpAi;
        private DevExpress.XtraEditors.MemoEdit memoAi;
        private DevExpress.XtraEditors.PanelControl pnlAiAlt;
        private DevExpress.XtraEditors.SimpleButton btnAiOzet;
    }
}
