namespace jms.Page
{
    partial class MemoSettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private DevExpress.XtraEditors.ColorEdit colorEditBackground;
        private DevExpress.XtraEditors.ColorEdit colorEditFont;
        private DevExpress.XtraEditors.SpinEdit spinEditFontSize;
        private DevExpress.XtraEditors.SimpleButton btnOk;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraEditors.LabelControl lblBackground;
        private DevExpress.XtraEditors.LabelControl lblFontColor;
        private DevExpress.XtraEditors.LabelControl lblFontSize;

        /// <summary> 
        /// 사용 중인 리소스 정리
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.colorEditBackground = new DevExpress.XtraEditors.ColorEdit();
            this.colorEditFont = new DevExpress.XtraEditors.ColorEdit();
            this.spinEditFontSize = new DevExpress.XtraEditors.SpinEdit();
            this.btnOk = new DevExpress.XtraEditors.SimpleButton();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            this.lblBackground = new DevExpress.XtraEditors.LabelControl();
            this.lblFontColor = new DevExpress.XtraEditors.LabelControl();
            this.lblFontSize = new DevExpress.XtraEditors.LabelControl();

            ((System.ComponentModel.ISupportInitialize)(this.colorEditBackground.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorEditFont.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditFontSize.Properties)).BeginInit();
            this.SuspendLayout();

            // 
            // lblBackground
            // 
            this.lblBackground.Location = new System.Drawing.Point(20, 20);
            this.lblBackground.Name = "lblBackground";
            this.lblBackground.Size = new System.Drawing.Size(50, 14);
            this.lblBackground.Text = "배경색:";
            // 
            // colorEditBackground
            // 
            this.colorEditBackground.Location = new System.Drawing.Point(100, 18);
            this.colorEditBackground.Name = "colorEditBackground";
            this.colorEditBackground.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[] {
                    new DevExpress.XtraEditors.Controls.EditorButton(
                        DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.colorEditBackground.Size = new System.Drawing.Size(150, 22);
            // 
            // lblFontColor
            // 
            this.lblFontColor.Location = new System.Drawing.Point(20, 60);
            this.lblFontColor.Name = "lblFontColor";
            this.lblFontColor.Size = new System.Drawing.Size(50, 14);
            this.lblFontColor.Text = "글자색:";
            // 
            // colorEditFont
            // 
            this.colorEditFont.Location = new System.Drawing.Point(100, 58);
            this.colorEditFont.Name = "colorEditFont";
            this.colorEditFont.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[] {
                    new DevExpress.XtraEditors.Controls.EditorButton(
                        DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.colorEditFont.Size = new System.Drawing.Size(150, 22);
            // 
            // lblFontSize
            // 
            this.lblFontSize.Location = new System.Drawing.Point(20, 100);
            this.lblFontSize.Name = "lblFontSize";
            this.lblFontSize.Size = new System.Drawing.Size(60, 14);
            this.lblFontSize.Text = "글자 크기:";
            // 
            // spinEditFontSize
            // 
            this.spinEditFontSize.Location = new System.Drawing.Point(100, 98);
            this.spinEditFontSize.Name = "spinEditFontSize";
            this.spinEditFontSize.Properties.Buttons.AddRange(
                new DevExpress.XtraEditors.Controls.EditorButton[] {
                    new DevExpress.XtraEditors.Controls.EditorButton()});
            this.spinEditFontSize.Properties.IsFloatValue = false;
            this.spinEditFontSize.Properties.MinValue = 6;
            this.spinEditFontSize.Properties.MaxValue = 72;
            this.spinEditFontSize.Size = new System.Drawing.Size(150, 22);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(50, 145);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(80, 28);
            this.btnOk.Text = "확인";
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(150, 145);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 28);
            this.btnCancel.Text = "취소";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // 
            // MemoSettingsForm
            // 
            this.ClientSize = new System.Drawing.Size(280, 200);
            this.Controls.Add(this.lblBackground);
            this.Controls.Add(this.colorEditBackground);
            this.Controls.Add(this.lblFontColor);
            this.Controls.Add(this.colorEditFont);
            this.Controls.Add(this.lblFontSize);
            this.Controls.Add(this.spinEditFontSize);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "MemoSettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "메모 설정";
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            ((System.ComponentModel.ISupportInitialize)(this.colorEditBackground.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorEditFont.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinEditFontSize.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
