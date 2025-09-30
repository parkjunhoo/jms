using DevExpress.XtraEditors;
using jms.DB;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace jms.Popup
{
    public partial class ContactGroupAdd : XtraForm
    {
        private readonly DataTable _groupTable;
        private bool _edit = false;
        private int _groupId = -1;

        public string NewGroupName { get; private set; }

        public ContactGroupAdd()
        {
            InitializeComponent();
        }
    }
}
