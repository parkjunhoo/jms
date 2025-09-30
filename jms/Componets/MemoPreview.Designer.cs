namespace jms.Componets
{
    partial class MemoPreview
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
            richEditControl1 = new DevExpress.XtraRichEdit.RichEditControl();
            SuspendLayout();
            // 
            // richEditControl1
            // 
            richEditControl1.ActiveViewType = DevExpress.XtraRichEdit.RichEditViewType.Simple;
            richEditControl1.Dock = DockStyle.Fill;
            richEditControl1.LayoutUnit = DevExpress.XtraRichEdit.DocumentLayoutUnit.Pixel;
            richEditControl1.Location = new Point(0, 0);
            richEditControl1.Name = "richEditControl1";
            richEditControl1.Options.Annotations.ShowAllAuthors = false;
            richEditControl1.Options.Behavior.ShowPopupMenu = DevExpress.XtraRichEdit.DocumentCapability.Disabled;
            richEditControl1.Options.DocumentSaveOptions.CurrentFormat = DevExpress.XtraRichEdit.DocumentFormat.PlainText;
            richEditControl1.Options.HorizontalRuler.ShowLeftIndent = false;
            richEditControl1.Options.HorizontalRuler.ShowRightIndent = false;
            richEditControl1.Options.HorizontalRuler.ShowTabs = false;
            richEditControl1.Options.HorizontalRuler.Visibility = DevExpress.XtraRichEdit.RichEditRulerVisibility.Hidden;
            richEditControl1.Options.Hyperlinks.ShowToolTip = false;
            richEditControl1.Options.VerticalRuler.Visibility = DevExpress.XtraRichEdit.RichEditRulerVisibility.Hidden;
            richEditControl1.ReadOnly = true;
            richEditControl1.Size = new Size(594, 121);
            richEditControl1.TabIndex = 0;
            // 
            // MemoPreview
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(richEditControl1);
            Name = "MemoPreview";
            Size = new Size(594, 121);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraRichEdit.RichEditControl richEditControl1;
    }
}
