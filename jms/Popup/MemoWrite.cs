using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using DevExpress.XtraWaitForm;
using jms.DB;
using jms.DB.Entity;
using jms.DB.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace jms.Popup
{
    public partial class MemoWrite : XtraForm
    {
        private readonly AppDbContext _db;
        private readonly MemoRepository _memoRepo;

        public MemoWrite()
        {
            InitializeComponent();

            _db = new AppDbContext();
            _memoRepo = new MemoRepository(_db);

            richEditControl1.ActiveViewType = DevExpress.XtraRichEdit.RichEditViewType.Simple;
        }

        private void btn_confirm_Click(object sender, EventArgs e)
        {
            SplashScreenManager.ShowDefaultWaitForm();

            string html = richEditControl1.Document.HtmlText;
            Memo memo = new Memo { Content = html };

            _memoRepo.Insert(memo);

            SplashScreenManager.CloseDefaultWaitForm();

            XtraMessageBox.Show("저장 되었습니다..", "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
