using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using tsuukan_v2.Classes;

namespace tsuukan_v2.Forms
{
    public partial class frmDairinin : System.Windows.Forms.Form
    {
        private const int MAX_DISP_BUTTON = 6;
        private List<MSSQL.MST.OBJ.mst_person> personList;

        private int nowPage;
        private string tanto1;
        private string tanto2;
        private DateTime nowDt;

        public string SelectedPersonID { get; private set; }
        public string SelectedPersonName { get; private set; }
        public frmDairinin(string tanto1, string tanto2)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.tanto1 = tanto1;
            this.tanto2 = tanto2;
            this.Load += Form1_Load;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            getPerson();
            UpdateDateTime();
            nowPage = 0;
            setButton(nowPage);
            foreach (Control control in this.Controls)
            {
                if (control is Label label)
                {
                    label.MouseEnter += Label_MouseEnter;
                    label.MouseLeave += Label_MouseLeave;
                }
            }
        }

        private void getPerson()
        {
            personList = MSSQL.MST.mst_person.GetPerson(tanto1, tanto2);
        }

        private void setButton(int page)
        {
            int position = page * MAX_DISP_BUTTON;
            int buttonCount = personList.Count - position;

            Label[] labels  =
            {
                lbl_person1,
                lbl_person2,
                lbl_person3,
                lbl_person4,
                lbl_person5,
                lbl_person6
            };

            if (buttonCount >= MAX_DISP_BUTTON)
            {
                buttonCount = MAX_DISP_BUTTON;
                btn_next.Visible = true;
            }
            else
            {
                btn_next.Visible = false;
            }

            btn_back.Visible = position > 0;

            for (int i = 0; i < MAX_DISP_BUTTON; i++)
            {
                if (i < buttonCount)
                {
                    labels[i].Text =
                        personList[position + i].psn_name;

                    labels[i].Visible = true;
                }
                else
                {
                    labels[i].Text = "";
                    labels[i].Visible = false;
                }
            }
        }
        private void SelectPerson(int index)
        {
            int position = nowPage * MAX_DISP_BUTTON + index;

            if (position >= personList.Count)
                return;

            SelectedPersonID = personList[position].psn_ID;
            SelectedPersonName = personList[position].psn_name;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btn_back_Click_1(object sender, EventArgs e)
        {
            nowPage--;
            setButton(nowPage);
        }

        private void btn_next_Click_1(object sender, EventArgs e)
        {
            nowPage++;
            setButton(nowPage);

        }

        private void lbl_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void UpdateDateTime()
        {
            nowDt = DateTime.Now;

            lbl_DateTimeNow.Text =
                nowDt.ToString("yyyy年MM月dd日(ddd) HH:mm");
        }

        private void lbl_person1_Click(object sender, EventArgs e)
        {
            SelectPerson(0);
        }

        private void lbl_person2_Click(object sender, EventArgs e)
        {
            SelectPerson(1);
        }

        private void lbl_person3_Click(object sender, EventArgs e)
        {
            SelectPerson(2);
        }

        private void lbl_person4_Click(object sender, EventArgs e)
        {
            SelectPerson(3);
        }

        private void lbl_person5_Click(object sender, EventArgs e)
        {
            SelectPerson(4);
        }

        private void lbl_person6_Click(object sender, EventArgs e)
        {
            SelectPerson(5);
        }
        private void Label_MouseEnter(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Color.WhiteSmoke;
        }

        private void Label_MouseLeave(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Color.White;
        }
    }
}
