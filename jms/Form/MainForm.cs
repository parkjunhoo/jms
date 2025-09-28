using jms.Page;
using jms.DB;

namespace jms.Form
{
    public partial class MainForm
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            p_main.Controls.Clear();
            LoadPage(new Contact());
        }

        private void LoadPage(UserControl page)
        {
            p_main.Controls.Clear();
            page.Dock = DockStyle.Fill;
            p_main.Controls.Add(page);
            page.Visible = true;
        }

    }
}
