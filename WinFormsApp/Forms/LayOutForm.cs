
using WinFormsApp;

namespace WinFormsApp.Forms
{
    public partial class LayOutForm : Form
    {
        public LayOutForm()
        {
            InitializeComponent();

            // این فرم، میزبان فرم های فرزند خواهد بود
            IsMdiContainer = true;

            // اتصال رویدادهای مربوط به بخش ترم ها
            ایجادترمToolStripMenuItem.Click += ایجادترمToolStripMenuItem_Click;
            مشاهدهترمهاToolStripMenuItem.Click += مشاهدهترمهاToolStripMenuItem_Click;
        }

        private void ثبتنامدانشجوToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Program.ShowChildForm<RegisterUserForm>(this);
        }

        private void مشاهدهدانشجویانToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Program.ShowChildForm<UserListForm>(this);
        }

        private void ایجادترمToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Program.ShowChildForm<AddTermForm>(this);
        }

        private void مشاهدهترمهاToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Program.ShowChildForm<TermListForm>(this);
        }
    }
}

