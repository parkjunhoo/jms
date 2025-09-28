using DevExpress.XtraEditors;
using DevExpress.XtraGauges.Win.Gauges.Circular;
using DevExpress.XtraGauges.Win.Gauges.Digital;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace jms.Page
{
    public partial class Home : UserControl
    {
        DigitalGauge digitalGauge;
        private MemoRepository memoRepo;   // ← DBHelper 대신 MemoRepository 사용

        public Home()
        {
            InitializeComponent();
            timer1.Start();

            digitalGauge = gaugeControl1.Gauges
                                  .OfType<DigitalGauge>()
                                  .FirstOrDefault();

            memoRepo = new MemoRepository(new DBHelper());   // DB + Memo 초기화
            LoadMemos();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            // 새 메모 추가
            int newId = memoRepo.InsertMemo("새 메모");
            AddMemoPanel(newId, "새 메모");
        }

        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (digitalGauge != null)
                digitalGauge.Text = DateTime.Now.ToString("HH:mm:ss");

            var gauge = gaugeControl2.Gauges.OfType<CircularGauge>().FirstOrDefault();
            if (gauge == null) return;

            DateTime now = DateTime.Now;

            var hourScale = gauge.Scales.OfType<ArcScaleComponent>()
                                .FirstOrDefault(s => s.MaxValue == 12 || s.MaxValue == 24);

            var minuteSecondScales = gauge.Scales.OfType<ArcScaleComponent>()
                                       .Where(s => s.MaxValue == 60)
                                       .OrderByDescending(s => s.RadiusX)
                                       .ToList();

            var minuteScale = minuteSecondScales.ElementAtOrDefault(0);
            var secondScale = minuteSecondScales.ElementAtOrDefault(1) ?? minuteSecondScales.FirstOrDefault();

            if (hourScale != null)
                hourScale.Value = (float)((now.Hour % 12) + now.Minute / 60.0);

            if (minuteScale != null)
                minuteScale.Value = (float)(now.Minute + now.Second / 60.0);

            if (secondScale != null)
                secondScale.Value = now.Second;
        }

        private void LoadMemos()
        {
            memoPanel.Controls.Clear();
            var dt = memoRepo.GetMemos();   // ← 변경

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["Id"]);
                string content = row["Content"].ToString();
                string bgColor = row["BackgroundColor"].ToString();
                string fontName = row["FontName"].ToString();
                int fontSize = Convert.ToInt32(row["FontSize"]);
                string fontColor = row["FontColor"].ToString();

                AddMemoPanel(id, content, bgColor, fontName, fontSize, fontColor);
            }
        }


        private void AddMemoPanel(int id, string content,
            string bgColor = "Black", string fontName = "맑은 고딕", int fontSize = 12, string fontColor = "White")
        {
            PanelControl memo = new PanelControl();
            memo.Height = 160;
            memo.Dock = DockStyle.Top;

            // 본문
            MemoEdit edit = new MemoEdit();
            edit.Text = content;
            edit.Dock = DockStyle.Fill;
            edit.Properties.ScrollBars = ScrollBars.Vertical;
            edit.Font = new Font(fontName, fontSize);
            edit.BackColor = Color.FromName(bgColor);
            edit.ForeColor = Color.FromName(fontColor);
            edit.Tag = id;

            // 자동 저장
            System.Windows.Forms.Timer saveTimer = new System.Windows.Forms.Timer();
            saveTimer.Interval = 500;
            saveTimer.Tick += (s, e) =>
            {
                saveTimer.Stop();
                memoRepo.UpdateMemo(        // ← 변경
                    id,
                    edit.Text,
                    edit.BackColor.Name,
                    edit.Font.Name,
                    (int)edit.Font.Size,
                    edit.ForeColor.Name
                );
            };

            edit.TextChanged += (s, e) =>
            {
                saveTimer.Stop();
                saveTimer.Start();
            };

            // 오른쪽 패널
            PanelControl rightPanel = new PanelControl();
            rightPanel.Dock = DockStyle.Right;
            rightPanel.Width = 40;
            rightPanel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            rightPanel.Appearance.BackColor = Color.FromName(bgColor);
            rightPanel.Appearance.Options.UseBackColor = true;

            // 설정 버튼
            SimpleButton settingsBtn = new SimpleButton();
            settingsBtn.Appearance.BackColor = Color.LightBlue;
            settingsBtn.Appearance.Options.UseBackColor = true;
            settingsBtn.Text = "⚙";  // 이모지 변경 가능
            settingsBtn.Dock = DockStyle.Top;
            settingsBtn.Height = 80;
            settingsBtn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            settingsBtn.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

            settingsBtn.Click += (s, e) =>
            {
                using MemoSettingsForm form = new MemoSettingsForm(
                    edit.BackColor, edit.Font, edit.ForeColor);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // UI 반영
                    edit.BackColor = form.SelectedBackgroundColor;
                    edit.Font = form.SelectedFont;
                    edit.ForeColor = form.SelectedFontColor;
                    rightPanel.Appearance.BackColor = form.SelectedBackgroundColor;

                    // DB 반영
                    memoRepo.UpdateMemo(        // ← 변경
                        id,
                        edit.Text,
                        form.SelectedBackgroundColor.Name,
                        form.SelectedFont.Name,
                        (int)form.SelectedFont.Size,
                        form.SelectedFontColor.Name
                    );
                }
            };

            // 삭제 버튼
            SimpleButton delBtn = new SimpleButton();
            delBtn.Appearance.BackColor = Color.LightCoral;
            delBtn.Appearance.Options.UseBackColor = true;
            delBtn.Text = "❌";
            delBtn.Dock = DockStyle.Fill;
            delBtn.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            delBtn.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

            delBtn.Click += (s, e) =>
            {
                memoRepo.DeleteMemo(id);         // ← 변경
                memoPanel.Controls.Remove(memo); // UI에서 제거
                memo.Dispose();                  // 메모리 해제
            };

            rightPanel.Controls.Add(delBtn);
            rightPanel.Controls.Add(settingsBtn);

            memo.Controls.Add(edit);
            memo.Controls.Add(rightPanel);

            memoPanel.Controls.Add(memo);
            memoPanel.Controls.SetChildIndex(memo, 0);
        }
    }
}
