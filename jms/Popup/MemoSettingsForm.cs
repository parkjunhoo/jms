using DevExpress.XtraEditors;
using System;
using System.Drawing;

namespace jms.Page
{
    public partial class MemoSettingsForm : XtraForm
    {
        public Color SelectedBackgroundColor { get; private set; }
        public Color SelectedFontColor { get; private set; }
        public Font SelectedFont { get; private set; }

        public MemoSettingsForm(Color initBgColor, Font initFont, Color initFontColor)
        {
            InitializeComponent();

            // 초기값 세팅
            colorEditBackground.Color = initBgColor;
            colorEditFont.Color = initFontColor;
            spinEditFontSize.Value = (decimal)initFont.Size;

            // 현재 폰트 저장 (폰트 패밀리 유지)
            SelectedFont = initFont;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            SelectedBackgroundColor = colorEditBackground.Color;
            SelectedFontColor = colorEditFont.Color;

            // 기존 폰트 패밀리 + 새 크기 적용
            SelectedFont = new Font(
                SelectedFont.FontFamily,
                (float)spinEditFontSize.Value,
                SelectedFont.Style
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
