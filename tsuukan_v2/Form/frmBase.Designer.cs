namespace tsuukan_v2.Form
{
    partial class frmBase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBase));
            this.lbl_DateTimeNow = new CtrlLib.MyControls.Label();
            this.timerLoadDateTime = new System.Windows.Forms.Timer(this.components);
            this.panelBase = new CtrlLib.MyControls.CustomPanel();
            this.menuHome = new System.Windows.Forms.PictureBox();
            this.menuCalendar = new System.Windows.Forms.PictureBox();
            this.menuClose = new System.Windows.Forms.PictureBox();
            this.menuPerson = new System.Windows.Forms.PictureBox();
            this.pnHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menuHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.menuCalendar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.menuClose)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.menuPerson)).BeginInit();
            this.SuspendLayout();
            // 
            // pnHeader
            // 
            this.pnHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.pnHeader.Controls.Add(this.menuClose);
            this.pnHeader.Controls.Add(this.menuPerson);
            this.pnHeader.Controls.Add(this.menuCalendar);
            this.pnHeader.Controls.Add(this.menuHome);
            this.pnHeader.Controls.Add(this.lbl_DateTimeNow);
            this.pnHeader.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.pnHeader.Size = new System.Drawing.Size(1350, 52);
            this.pnHeader.Controls.SetChildIndex(this.lblScreenName, 0);
            this.pnHeader.Controls.SetChildIndex(this.lbl_DateTimeNow, 0);
            this.pnHeader.Controls.SetChildIndex(this.menuHome, 0);
            this.pnHeader.Controls.SetChildIndex(this.menuCalendar, 0);
            this.pnHeader.Controls.SetChildIndex(this.menuPerson, 0);
            this.pnHeader.Controls.SetChildIndex(this.menuClose, 0);
            // 
            // lblScreenName
            // 
            this.lblScreenName.Font = new System.Drawing.Font("ＭＳ ゴシック", 24F);
            this.lblScreenName.Size = new System.Drawing.Size(259, 44);
            this.lblScreenName.Text = "■通函システム";
            // 
            // ucFunction1
            // 
            this.ucFunction1.Location = new System.Drawing.Point(0, 696);
            this.ucFunction1.Size = new System.Drawing.Size(1350, 0);
            // 
            // lbl_DateTimeNow
            // 
            this.lbl_DateTimeNow.BackColor = System.Drawing.Color.Transparent;
            this.lbl_DateTimeNow.Font = new System.Drawing.Font("Yu Gothic UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DateTimeNow.ForeColor = System.Drawing.SystemColors.Control;
            this.lbl_DateTimeNow.Location = new System.Drawing.Point(970, 0);
            this.lbl_DateTimeNow.Name = "lbl_DateTimeNow";
            this.lbl_DateTimeNow.Size = new System.Drawing.Size(362, 52);
            this.lbl_DateTimeNow.TabIndex = 10;
            this.lbl_DateTimeNow.Text = "2026年12月07日(月) 11:44";
            this.lbl_DateTimeNow.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timerLoadDateTime
            // 
            this.timerLoadDateTime.Interval = 1000;
            // 
            // panelBase
            // 
            this.panelBase.Location = new System.Drawing.Point(0, 53);
            this.panelBase.Name = "panelBase";
            this.panelBase.Size = new System.Drawing.Size(1350, 640);
            this.panelBase.TabIndex = 10;
            // 
            // menuHome
            // 
            this.menuHome.Image = ((System.Drawing.Image)(resources.GetObject("menuHome.Image")));
            this.menuHome.Location = new System.Drawing.Point(557, 0);
            this.menuHome.Name = "menuHome";
            this.menuHome.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.menuHome.Size = new System.Drawing.Size(50, 52);
            this.menuHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.menuHome.TabIndex = 0;
            this.menuHome.TabStop = false;
            this.menuHome.Click += new System.EventHandler(this.menuHome_Click);
            this.menuHome.MouseEnter += new System.EventHandler(this.menuHome_MouseEnter);
            this.menuHome.MouseLeave += new System.EventHandler(this.menuHome_MouseLeave);
            // 
            // menuCalendar
            // 
            this.menuCalendar.Image = ((System.Drawing.Image)(resources.GetObject("menuCalendar.Image")));
            this.menuCalendar.Location = new System.Drawing.Point(619, 0);
            this.menuCalendar.Name = "menuCalendar";
            this.menuCalendar.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.menuCalendar.Size = new System.Drawing.Size(50, 52);
            this.menuCalendar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.menuCalendar.TabIndex = 11;
            this.menuCalendar.TabStop = false;
            this.menuCalendar.Click += new System.EventHandler(this.menuCalendar_Click);
            this.menuCalendar.MouseEnter += new System.EventHandler(this.menuHome_MouseEnter);
            this.menuCalendar.MouseLeave += new System.EventHandler(this.menuHome_MouseLeave);
            // 
            // menuClose
            // 
            this.menuClose.Image = ((System.Drawing.Image)(resources.GetObject("menuClose.Image")));
            this.menuClose.Location = new System.Drawing.Point(743, 0);
            this.menuClose.Name = "menuClose";
            this.menuClose.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.menuClose.Size = new System.Drawing.Size(50, 52);
            this.menuClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.menuClose.TabIndex = 13;
            this.menuClose.TabStop = false;
            this.menuClose.Click += new System.EventHandler(this.menuClose_Click);
            this.menuClose.MouseEnter += new System.EventHandler(this.menuHome_MouseEnter);
            this.menuClose.MouseLeave += new System.EventHandler(this.menuHome_MouseLeave);
            // 
            // menuPerson
            // 
            this.menuPerson.Image = ((System.Drawing.Image)(resources.GetObject("menuPerson.Image")));
            this.menuPerson.Location = new System.Drawing.Point(681, 0);
            this.menuPerson.Name = "menuPerson";
            this.menuPerson.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.menuPerson.Size = new System.Drawing.Size(50, 52);
            this.menuPerson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.menuPerson.TabIndex = 12;
            this.menuPerson.TabStop = false;
            this.menuPerson.Click += new System.EventHandler(this.menuPerson_Click);
            this.menuPerson.MouseEnter += new System.EventHandler(this.menuHome_MouseEnter);
            this.menuPerson.MouseLeave += new System.EventHandler(this.menuHome_MouseLeave);
            // 
            // frmBase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1350, 719);
            this.Controls.Add(this.panelBase);
            this.Name = "frmBase";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmBase";
            this.Load += new System.EventHandler(this.frmBase_Load);
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.panelBase, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.menuHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.menuCalendar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.menuClose)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.menuPerson)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CtrlLib.MyControls.Label lbl_DateTimeNow;
        private System.Windows.Forms.Timer timerLoadDateTime;
        private CtrlLib.MyControls.CustomPanel panelBase;
        private System.Windows.Forms.PictureBox menuHome;
        private System.Windows.Forms.PictureBox menuClose;
        private System.Windows.Forms.PictureBox menuPerson;
        private System.Windows.Forms.PictureBox menuCalendar;
    }
}