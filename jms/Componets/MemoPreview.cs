using DevExpress.XtraRichEdit.API.Layout;
using DevExpress.XtraRichEdit.API.Native;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace jms.Componets
{
    public partial class MemoPreview : UserControl
    {
        public MemoPreview()
        {
            InitializeComponent();

            AdjustRichEditHeight();
        }

        private void AdjustRichEditHeight()
        {
            double height = 0.0;
            DevExpress.XtraRichEdit.DocumentLayoutUnit oldUnit = richEditControl1.LayoutUnit;
            if (richEditControl1.LayoutUnit != DevExpress.XtraRichEdit.DocumentLayoutUnit.Pixel) richEditControl1.LayoutUnit = DevExpress.XtraRichEdit.DocumentLayoutUnit.Pixel;
            System.Drawing.Rectangle rect = richEditControl1.GetLayoutPhysicalBoundsFromPosition(richEditControl1.Document.CreatePosition(richEditControl1.Document.Range.End.ToInt() - 1));
            height = rect.Y + rect.Height;
            if (richEditControl1.LayoutUnit != oldUnit) richEditControl1.LayoutUnit = oldUnit;

            this.Height = (int)height;
        }

        public void SetMemo (string memo)
        {
            richEditControl1.Document.HtmlText = memo;
            AdjustRichEditHeight();
        }

    }
}
