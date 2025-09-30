using jms.DB;
using jms.Form;
using Microsoft.EntityFrameworkCore;

namespace jms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            using (var db = new AppDbContext())
            {
                db.Database.Migrate();  // 앱 시작 시 테이블 자동 생성/업데이트
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}