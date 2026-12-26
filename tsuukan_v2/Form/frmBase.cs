using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tsuukan_v2.Forms;

namespace tsuukan_v2.Form
{
    public partial class frmBase : CtrlLib.MainForm
    {
        #region 初期化
        public frmBase()
        {
            InitializeComponent();
            Initialize("TODO", "通函システム");
        }

        private void frmBase_Load(object sender, EventArgs e)
        {
            FormBorderStyle = FormBorderStyle.None;
            timerLoadDateTime = new System.Windows.Forms.Timer();
            timerLoadDateTime.Tick += (_sender, _e) =>
            {
                lbl_DateTimeNow.Text = DateTime.Now.ToString("yyyy年MM月dd日(ddd) HH:mm");
            };
            timerLoadDateTime.Start();

            SetChildForm(new frmMain());
        }

        #endregion

        #region 関数
        public void SetChildForm(System.Windows.Forms.Form childForm)
        {
            childForm.TopLevel = false;
            panelBase.Controls.Clear();
            panelBase.Controls.Add(childForm);
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.Show();
        }
        #endregion

        private void menuHome_MouseEnter(object sender, EventArgs e)
        {
            PictureBox icon = (PictureBox)sender;
            icon.BackColor = Color.FromArgb(3, 70, 158);
        }

        private void menuHome_MouseLeave(object sender, EventArgs e)
        {
            PictureBox icon = (PictureBox)sender;
            icon.BackColor = Color.FromArgb(7, 40, 85);
        }

        private void menuHome_Click(object sender, EventArgs e)
        {
            SetChildForm(new frmMain());
        }

        private void menuCalendar_Click(object sender, EventArgs e)
        {
            SetChildForm(new frmCalendar());
        }

        private void menuPerson_Click(object sender, EventArgs e)
        {
            SetChildForm(new frmTanto());
        }

        private void menuClose_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
