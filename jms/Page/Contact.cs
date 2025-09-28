using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.Serialization;
using jms.DB;
using jms.Popup;
using System;
using System.Data;
using System.Windows.Forms;

namespace jms.Page
{
    public partial class Contact : UserControl
    {
        private readonly ContactRepository _repo;
        private AccordionControlElement _clickedElement; // 우클릭 대상 저장


        public Contact()
        {
            InitializeComponent();
            _repo = new ContactRepository(new DBHelper());   // DB + Memo 초기화

            // 이벤트 등록
            accordionControl1.MouseUp += accordionControl1_MouseUp;

            // BarButton 이벤트 등록
            barButtonItemEdit.ItemClick += BarButtonItemEdit_ItemClick;
            barButtonItemDelete.ItemClick += BarButtonItemDelete_ItemClick;

            LoadAccordionGroups();
        }

        private void LoadAccordionGroups()
        {
            accordionControl1.Elements.Clear();

            // 1. "그룹 추가"
            AccordionControlElement addElement = new AccordionControlElement()
            {
                Text = "그룹 추가",
                Style = ElementStyle.Item
            };
            addElement.ImageOptions.Image = Properties.Resources.add_32x32;
            addElement.Click += accordionControlElement1_Click;
            accordionControl1.Elements.Add(addElement);

            // 2. "미지정 그룹"
            AccordionControlElement defaultElement = new AccordionControlElement()
            {
                Text = "미지정",
                Style = ElementStyle.Item
            };
            defaultElement.ImageOptions.Image = Properties.Resources.support_16x16;
            accordionControl1.Elements.Add(defaultElement);

            // 3. DB 그룹들
            DataTable groups = _repo.GetGroups();
            foreach (DataRow row in groups.Rows)
            {
                AccordionControlElement groupElement = new AccordionControlElement()
                {
                    Text = row["GroupName"].ToString(),
                    Tag = row["Id"],   // Tag로 그룹 식별
                    Style = ElementStyle.Item
                };
                groupElement.ImageOptions.Image = Properties.Resources.team_16x16;

                accordionControl1.Elements.Add(groupElement);
            }
        }






        private void accordionControlElement1_Click(object sender, EventArgs e)
        {
            using (ContactGroupAdd gpAddPopUp = new ContactGroupAdd(_repo))
            {
                if (gpAddPopUp.ShowDialog() == DialogResult.OK)
                {
                    // 새 그룹 추가 후 갱신
                    LoadAccordionGroups();
                    XtraMessageBox.Show($"그룹 '{gpAddPopUp.NewGroupName}' 이(가) 추가되었습니다.",
                        "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // 수정 클릭
        private void BarButtonItemEdit_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (_clickedElement == null) return;

            int groupId = Convert.ToInt32(_clickedElement.Tag);
            string groupName = _clickedElement.Text;

            using (ContactGroupAdd editPopup = new ContactGroupAdd(new ContactRepository(new DBHelper()), true, groupName, groupId))
            {
                if (editPopup.ShowDialog() == DialogResult.OK)
                {
                    LoadAccordionGroups();
                    XtraMessageBox.Show("그룹이 수정되었습니다.", "알림",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // 삭제 클릭
        private void BarButtonItemDelete_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (_clickedElement == null) return;

            int groupId = Convert.ToInt32(_clickedElement.Tag);
            string groupName = _clickedElement.Text;

            if (XtraMessageBox.Show($"그룹 '{groupName}'을(를) 삭제하시겠습니까?",
                "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _repo.DeleteGroup(groupId);
                LoadAccordionGroups();
            }
        }


        private void accordionControl1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hitInfo = accordionControl1.CalcHitInfo(e.Location);

                if (hitInfo.IsInElement && hitInfo.ItemInfo?.Element?.Tag != null)
                {
                    _clickedElement = hitInfo.ItemInfo.Element;
                    popupMenu1.ShowPopup(Cursor.Position);
                }
            }
        }

    }
}
