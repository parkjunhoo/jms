using DevExpress.XtraEditors;
using DevExpress.XtraGauges.Win.Gauges.Circular;
using DevExpress.XtraGauges.Win.Gauges.Digital;
using jms.Componets;
using jms.DB;
using jms.DB.Entity;
using jms.DB.Repository;
using jms.Popup;
using System.Data;

namespace jms.Page
{
    public partial class Home : UserControl
    {
        MemoRepository _memoRepo;

        DigitalGauge digitalGauge;
        public Home()
        {
            InitializeComponent();

            _memoRepo = new MemoRepository(new AppDbContext());

            digitalGauge = gaugeControl1.Gauges
                                  .OfType<DigitalGauge>()
                                  .FirstOrDefault();

            timer1.Start();

            LoadMemo();
        }

        //이벤트핸들러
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

        private void btn_memoAdd_Click(object sender, EventArgs e)
        {
            /*using (var db = new AppDbContext())
            {
                var repo = new MemoRepository(db);
                repo.Insert(new Memo());
            }*/
            new MemoWrite().ShowDialog();

        }


        //함수
        private void LoadMemo()
        {
            var memoList = _memoRepo.SelectAll();

            p_memoList.Controls.Clear();

            int yOffset = 0; // UserControl 위치 조절용

            foreach (var memo in memoList)
            {
                MemoPreview p = new MemoPreview();
                p.SetMemo(memo.Content);

                p.Top = yOffset;
                p.Left = 0;

                p_memoList.Controls.Add(p);

                yOffset += p.Height + 15; // 5px 간격
            }


        }

    }
}
