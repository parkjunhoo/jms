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
        private readonly ContactRepository _repo;
        private readonly DataTable _groupTable;
        private bool _edit = false;
        private int _groupId = -1;

        public string NewGroupName { get; private set; }

        public ContactGroupAdd(ContactRepository repo, bool edit = false, string groupName = "", int groupId = -1)
        {
            InitializeComponent();
            _repo = repo;
            _groupTable = _repo.GetGroups();
            _edit = edit;

            if (edit) 
            {
                this.Name = "연락처 그륩 수정";
                simpleButton2.Text = "수정";
                textEdit1.Text = groupName;
                _groupId = groupId;
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            string groupName = textEdit1.Text.Trim();

            if (string.IsNullOrEmpty(groupName))
            {
                XtraMessageBox.Show("그룹 이름을 입력하세요.", "경고",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 중복 검사 (단, 자기 자신은 제외)
            bool exists = _groupTable.AsEnumerable()
                .Any(r =>
                    string.Equals(r["GroupName"].ToString(), groupName, StringComparison.OrdinalIgnoreCase)
                    && Convert.ToInt32(r["Id"]) != _groupId);

            if (exists)
            {
                XtraMessageBox.Show("이미 존재하는 그룹명입니다.", "경고",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_edit)
                {
                    // ✅ 수정 로직
                    _repo.UpdateGroup(_groupId, groupName);
                    this.NewGroupName = groupName;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // ✅ 추가 로직
                    _repo.InsertGroup(groupName);
                    this.NewGroupName = groupName;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"그룹 저장 중 오류 발생: {ex.Message}",
                    "에러", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
