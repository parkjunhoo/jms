using DevExpress.Spreadsheet;
using DevExpress.XtraEditors;
using System.IO;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;


namespace jms.Page
{
    public partial class WorkLog : UserControl
    {

        [DllImport("ole32.dll", CharSet = CharSet.Unicode)]
        private static extern int CLSIDFromProgID([MarshalAs(UnmanagedType.LPWStr)] string progId, out Guid clsid);

        [DllImport("oleaut32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        private static extern void GetActiveObject(ref Guid rclsid, IntPtr reserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

        static Excel.Application GetRunningExcel()
        {
            Guid clsid;
            CLSIDFromProgID("Excel.Application", out clsid);

            object obj;
            GetActiveObject(ref clsid, IntPtr.Zero, out obj);

            return (Excel.Application)obj;
        }



        public class TimeLog()
        {
            public TimeSpan 퍼블릭하우스단속;
            public TimeSpan 퍼블릭하우스개방;

            public TimeSpan 기사대기실단속;
            public TimeSpan 기사대기실개방;

            public TimeSpan 관리팀단속;
            public TimeSpan 관리팀개방;

            public TimeSpan 클럽하우스단속;
            public TimeSpan 클럽하우스개방;

            public TimeSpan 골프연습장단속;
            public TimeSpan 골프연습장개방;

            ///

            public TimeSpan 그늘집순찰시작;
            public TimeSpan 그늘집순찰종료;

            public TimeSpan 업장단속시작;
            public TimeSpan 업장단속종료;

            public TimeSpan 진입로차단시작;
            public TimeSpan 진입로차단종료;


            public TimeSpan 주차단속시작;
            public TimeSpan 주차단속종료;


            public TimeSpan 업장개방시작;
            public TimeSpan 업장개방종료;

        }
        string basePath = AppDomain.CurrentDomain.BaseDirectory;

        public WorkLog()
        {
            InitializeComponent();
            spreadsheetControl1.Options.Behavior.Save = DevExpress.XtraSpreadsheet.DocumentCapability.Hidden;
            spreadsheetControl1.Options.Behavior.SaveButtonAlwaysEnabled = false;
        }

        private void WorkLog_Load(object sender, EventArgs e)
        {
            string excelPath = Path.Combine(basePath, "temp", "골프장야간업무일지.xlsx");

            spreadsheetControl1.LoadDocument(excelPath, DocumentFormat.Xlsx);
        }

        private void spreadsheetControl1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        private TimeLog makeOpenCloseTime()
        {
            Random rand = new Random();
            int rand3 = rand.Next(-3, 4); // -3 ~ +3
            int rand5 = rand.Next(-5, 6); // -5 ~ +5
            int rand7 = rand.Next(-7, 8); // -7 ~ +7

            int rand2p = rand.Next(0, 2);
            int rand5p = rand.Next(0, 6);
            int rand7p = rand.Next(0, 8);

            TimeLog tl = new TimeLog();

            // 업장 단속 시간
            tl.기사대기실단속 = new TimeSpan(21, 0, 0).Add(TimeSpan.FromMinutes(rand7));
            tl.관리팀단속 = tl.기사대기실단속.Add(TimeSpan.FromMinutes(3 + rand2p));
            tl.클럽하우스단속 = tl.관리팀단속.Add(TimeSpan.FromMinutes(16 + rand3));
            tl.퍼블릭하우스단속 = tl.클럽하우스단속.Add(TimeSpan.FromMinutes(6 + rand3));




            // 업장 개방 시간
            tl.퍼블릭하우스개방 = new TimeSpan(3, 13, 0).Add(TimeSpan.FromMinutes(rand5p));
            tl.관리팀개방 = tl.퍼블릭하우스개방.Add(TimeSpan.FromMinutes(5 + rand2p));
            tl.클럽하우스개방 = tl.관리팀개방.Add(TimeSpan.FromMinutes(1 + rand2p));



            //순찰 일지
            tl.그늘집순찰시작 = new TimeSpan(20, 0, 0).Add(TimeSpan.FromMinutes(rand7p));
            tl.그늘집순찰종료 = tl.그늘집순찰시작.Add(TimeSpan.FromMinutes(37 + rand7p));

            tl.업장단속시작 = tl.기사대기실단속;
            tl.업장단속종료 = tl.퍼블릭하우스단속.Add(TimeSpan.FromMinutes(5 + rand2p));

            tl.진입로차단시작 = new TimeSpan(22, 0, 0).Add(TimeSpan.FromMinutes(rand7));
            tl.진입로차단종료 = tl.진입로차단시작.Add(TimeSpan.FromMinutes(11 + rand5p));

            tl.주차단속시작 = new TimeSpan(23, 10, 0).Add(TimeSpan.FromMinutes(rand7p));
            tl.주차단속종료 = tl.주차단속시작.Add(TimeSpan.FromMinutes(12 + rand5p));

            tl.업장개방시작 = tl.퍼블릭하우스개방;
            tl.업장개방종료 = tl.업장개방시작.Add(TimeSpan.FromMinutes(28 + rand5p));
            return tl;
        }

        private void btn_makeTimeLog_Click(object sender, EventArgs e)
        {
            Worksheet worksheet = spreadsheetControl1.Document.Worksheets[0];

            TimeLog tl = makeOpenCloseTime();
            worksheet.Cells["E3"].Value = tl.퍼블릭하우스단속.ToString(@"h\:mm");
            worksheet.Cells["E4"].Value = tl.기사대기실단속.ToString(@"h\:mm");
            worksheet.Cells["E5"].Value = tl.관리팀단속.ToString(@"h\:mm");
            worksheet.Cells["E6"].Value = tl.클럽하우스단속.ToString(@"h\:mm");

            worksheet.Cells["G3"].Value = tl.퍼블릭하우스개방.ToString(@"h\:mm");
            worksheet.Cells["G5"].Value = tl.관리팀개방.ToString(@"h\:mm");
            worksheet.Cells["G6"].Value = tl.클럽하우스개방.ToString(@"h\:mm");


            worksheet.Cells["C17"].Value = tl.그늘집순찰시작.ToString(@"h\:mm");
            worksheet.Cells["C18"].Value = tl.업장단속시작.ToString(@"h\:mm");
            worksheet.Cells["C19"].Value = tl.진입로차단시작.ToString(@"h\:mm");
            worksheet.Cells["C20"].Value = tl.주차단속시작.ToString(@"h\:mm");
            worksheet.Cells["C21"].Value = tl.업장개방시작.ToString(@"h\:mm");

            worksheet.Cells["E17"].Value = tl.그늘집순찰종료.ToString(@"h\:mm");
            worksheet.Cells["E18"].Value = tl.업장단속종료.ToString(@"h\:mm");
            worksheet.Cells["E19"].Value = tl.진입로차단종료.ToString(@"h\:mm");
            worksheet.Cells["E20"].Value = tl.주차단속종료.ToString(@"h\:mm");
            worksheet.Cells["E21"].Value = tl.업장개방종료.ToString(@"h\:mm");


        }

        private void btn_apply_Click(object sender, EventArgs e)
        {
            DialogResult result = XtraMessageBox.Show("저장하시겠습니까?", "확인",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }


            Excel.Application excelApp = GetRunningExcel();

            Excel.Workbook targetWb = null;
            Excel.Worksheet targetWs = null;

            foreach (Excel.Workbook wb in excelApp.Workbooks)
            {
                foreach (Excel.Worksheet ws in wb.Worksheets)
                {
                    targetWb = wb;
                    targetWs = ws;
                    break;
                }
                if (targetWs != null)
                {
                    break;
                }
            }

            if (targetWs != null)
            {
                targetWs.Range["A1"].Value = "dd";
            }
            else
            {
                XtraMessageBox.Show("업무 일지가 열려있지 않습니다.", "알림", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


    }
}
