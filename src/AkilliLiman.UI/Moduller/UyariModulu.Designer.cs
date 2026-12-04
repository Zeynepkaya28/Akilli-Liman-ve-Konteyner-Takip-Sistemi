namespace AkilliLiman.UI.Moduller
{
    partial class UyariModulu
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
            this.btnTara = new DevExpress.XtraEditors.SimpleButton();
            this.btnCozuldu = new DevExpress.XtraEditors.SimpleButton();
            this.btnAiYorum = new DevExpress.XtraEditors.SimpleButton();
            this.btnExcel = new DevExpress.XtraEditors.SimpleButton();
            this.chkCozulen = new DevExpress.XtraEditors.CheckEdit();
            this.splitContainer = new DevExpress.XtraEditors.SplitContainerControl();
            this.gridUyari = new DevExpress.XtraGrid.GridControl();
            this.gvUyari = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.grpAi = new DevExpress.XtraEditors.GroupControl();
            this.memoAi = new DevExpress.XtraEditors.MemoEdit();
            this.stackAraclar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkCozulen.Properties)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUyari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvUyari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAi)).BeginInit();
            this.grpAi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoAi.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // stackAraclar
            //
            this.stackAraclar.Controls.Add(this.btnTara);
            this.stackAraclar.Controls.Add(this.btnCozuldu);
            this.stackAraclar.Controls.Add(this.btnAiYorum);
            this.stackAraclar.Controls.Add(this.btnExcel);
            this.stackAraclar.Controls.Add(this.chkCozulen);
            this.stackAraclar.Dock = System.Windows.Forms.DockStyle.Top;
            this.stackAraclar.Location = new System.Drawing.Point(0, 0);
            this.stackAraclar.Name = "stackAraclar";
            this.stackAraclar.Padding = new System.Windows.Forms.Padding(8, 8, 8, 4);
            this.stackAraclar.Size = new System.Drawing.Size(1140, 52);
            this.stackAraclar.TabIndex = 0;
            //
            // btnTara
            //
            this.btnTara.Name = "btnTara";
            this.btnTara.Size = new System.Drawing.Size(210, 34);
            this.btnTara.TabIndex = 0;
            this.btnTara.Text = "Anomali Taraması Çalıştır";
            this.btnTara.Click += new System.EventHandler(this.btnTara_Click);
            //
            // btnCozuldu
            //
            this.btnCozuldu.Name = "btnCozuldu";
            this.btnCozuldu.Size = new System.Drawing.Size(170, 34);
            this.btnCozuldu.TabIndex = 1;
            this.btnCozuldu.Text = "Çözüldü İşaretle";
            this.btnCozuldu.Click += new System.EventHandler(this.btnCozuldu_Click);
            //
            // btnAiYorum
            //
            this.btnAiYorum.Name = "btnAiYorum";
            this.btnAiYorum.Size = new System.Drawing.Size(220, 34);
            this.btnAiYorum.TabIndex = 2;
            this.btnAiYorum.Text = "AI ile Kök Neden ve Aksiyon";
            this.btnAiYorum.Click += new System.EventHandler(this.btnAiYorum_Click);
            //
            // btnExcel
            //
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(100, 34);
            this.btnExcel.TabIndex = 3;
            this.btnExcel.Text = "Excel";
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            //
            // chkCozulen
            //
            this.chkCozulen.Name = "chkCozulen";
            this.chkCozulen.Properties.Caption = "Çözülenleri de göster";
            this.chkCozulen.Size = new System.Drawing.Size(170, 22);
            this.chkCozulen.TabIndex = 4;
            this.chkCozulen.CheckedChanged += new System.EventHandler(this.chkCozulen_CheckedChanged);
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.Panel2;
            this.splitContainer.Horizontal = false;
            this.splitContainer.Location = new System.Drawing.Point(0, 52);
            this.splitContainer.Name = "splitContainer";
            //
            // splitContainer.Panel1
            //
            this.splitContainer.Panel1.Controls.Add(this.gridUyari);
            this.splitContainer.Panel1.Text = "Panel1";
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.grpAi);
            this.splitContainer.Panel2.Text = "Panel2";
            this.splitContainer.Size = new System.Drawing.Size(1140, 709);
            this.splitContainer.SplitterPosition = 260;
            this.splitContainer.TabIndex = 1;
            //
            // gridUyari
            //
            this.gridUyari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUyari.Location = new System.Drawing.Point(0, 0);
            this.gridUyari.MainView = this.gvUyari;
            this.gridUyari.Name = "gridUyari";
            this.gridUyari.Size = new System.Drawing.Size(1140, 439);
            this.gridUyari.TabIndex = 0;
            this.gridUyari.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvUyari});
            //
            // gvUyari
            //
            this.gvUyari.GridControl = this.gridUyari;
            this.gvUyari.Name = "gvUyari";
            this.gvUyari.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.gvUyari_RowCellStyle);
            //
            // grpAi
            //
            this.grpAi.Controls.Add(this.memoAi);
            this.grpAi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAi.Location = new System.Drawing.Point(0, 0);
            this.grpAi.Name = "grpAi";
            this.grpAi.Size = new System.Drawing.Size(1140, 260);
            this.grpAi.TabIndex = 0;
            this.grpAi.Text = "Yapay Zeka Değerlendirmesi";
            //
            // memoAi
            //
            this.memoAi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoAi.Location = new System.Drawing.Point(2, 23);
            this.memoAi.Name = "memoAi";
            this.memoAi.Properties.NullValuePrompt = "Bir uyarı seçip \"AI ile Kök Neden ve Aksiyon\" düğmesine basın.";
            this.memoAi.Properties.ReadOnly = true;
            this.memoAi.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.memoAi.Size = new System.Drawing.Size(1136, 235);
            this.memoAi.TabIndex = 0;
            //
            // UyariModulu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.stackAraclar);
            this.Name = "UyariModulu";
            this.Size = new System.Drawing.Size(1140, 761);
            this.stackAraclar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chkCozulen.Properties)).EndInit();
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridUyari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvUyari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAi)).EndInit();
            this.grpAi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoAi.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.Utils.Layout.StackPanel stackAraclar;
        private DevExpress.XtraEditors.SimpleButton btnTara;
        private DevExpress.XtraEditors.SimpleButton btnCozuldu;
        private DevExpress.XtraEditors.SimpleButton btnAiYorum;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.CheckEdit chkCozulen;
        private DevExpress.XtraEditors.SplitContainerControl splitContainer;
        private DevExpress.XtraGrid.GridControl gridUyari;
        private DevExpress.XtraGrid.Views.Grid.GridView gvUyari;
        private DevExpress.XtraEditors.GroupControl grpAi;
        private DevExpress.XtraEditors.MemoEdit memoAi;
    }
}
