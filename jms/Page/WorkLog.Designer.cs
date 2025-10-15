namespace jms.Page
{
    partial class WorkLog
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WorkLog));
            spreadsheetControl1 = new DevExpress.XtraSpreadsheet.SpreadsheetControl();
            tableLayoutPanel1 = new TableLayoutPanel();
            stackPanel1 = new DevExpress.Utils.Layout.StackPanel();
            btn_makeTimeLog = new DevExpress.XtraEditors.SimpleButton();
            btn_apply = new DevExpress.XtraEditors.SimpleButton();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)stackPanel1).BeginInit();
            stackPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // spreadsheetControl1
            // 
            spreadsheetControl1.Dock = DockStyle.Fill;
            spreadsheetControl1.Location = new Point(3, 53);
            spreadsheetControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            spreadsheetControl1.Name = "spreadsheetControl1";
            spreadsheetControl1.ReadOnly = true;
            spreadsheetControl1.Size = new Size(1018, 712);
            spreadsheetControl1.TabIndex = 0;
            spreadsheetControl1.Text = "spreadsheetControl1";
            spreadsheetControl1.KeyDown += spreadsheetControl1_KeyDown;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(spreadsheetControl1, 0, 1);
            tableLayoutPanel1.Controls.Add(stackPanel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1024, 768);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // stackPanel1
            // 
            stackPanel1.Controls.Add(btn_makeTimeLog);
            stackPanel1.Controls.Add(btn_apply);
            stackPanel1.Dock = DockStyle.Fill;
            stackPanel1.Location = new Point(3, 3);
            stackPanel1.Name = "stackPanel1";
            stackPanel1.Size = new Size(1018, 44);
            stackPanel1.TabIndex = 1;
            stackPanel1.UseSkinIndents = true;
            // 
            // btn_makeTimeLog
            // 
            btn_makeTimeLog.ImageOptions.Image = (Image)resources.GetObject("btn_makeTimeLog.ImageOptions.Image");
            btn_makeTimeLog.Location = new Point(15, 4);
            btn_makeTimeLog.Name = "btn_makeTimeLog";
            btn_makeTimeLog.Size = new Size(214, 36);
            btn_makeTimeLog.TabIndex = 1;
            btn_makeTimeLog.Text = "참고용 시간 생성";
            btn_makeTimeLog.Click += btn_makeTimeLog_Click;
            // 
            // btn_apply
            // 
            btn_apply.ImageOptions.Image = (Image)resources.GetObject("simpleButton1.ImageOptions.Image");
            btn_apply.Location = new Point(241, 4);
            btn_apply.Margin = new Padding(10, 3, 10, 3);
            btn_apply.Name = "btn_apply";
            btn_apply.Size = new Size(171, 36);
            btn_apply.TabIndex = 2;
            btn_apply.Text = "엑셀 적용";
            btn_apply.Click += btn_apply_Click;
            // 
            // WorkLog
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(33, 33, 33);
            Controls.Add(tableLayoutPanel1);
            Name = "WorkLog";
            Size = new Size(1024, 768);
            Load += WorkLog_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)stackPanel1).EndInit();
            stackPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraSpreadsheet.SpreadsheetControl spreadsheetControl1;
        private TableLayoutPanel tableLayoutPanel1;
        private DevExpress.Utils.Layout.StackPanel stackPanel1;
        private DevExpress.XtraEditors.SimpleButton btn_makeTimeLog;
        private DevExpress.XtraEditors.SimpleButton btn_apply;
    }
}
