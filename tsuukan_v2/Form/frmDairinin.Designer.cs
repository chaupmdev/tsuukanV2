namespace tsuukan_v2.Forms
{
    partial class frmDairinin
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
            this.btn_back = new CtrlLib.MyControls.BaseButton();
            this.btn_next = new CtrlLib.MyControls.BaseButton();
            this.lbl_DateTimeNow = new CtrlLib.MyControls.Label();
            this.lbl_close = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_person6 = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_person5 = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_person4 = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_person3 = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_person2 = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_person1 = new tsuukan_v2.Controls.RoundedLabel();
            this.SuspendLayout();
            // 
            // btn_back
            // 
            this.btn_back.Caption = null;
            this.btn_back.Font = new System.Drawing.Font("ＭＳ ゴシック", 90F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.btn_back.Location = new System.Drawing.Point(451, 463);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(208, 139);
            this.btn_back.TabIndex = 15;
            this.btn_back.Text = "◀";
            this.btn_back.UseVisualStyleBackColor = true;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click_1);
            // 
            // btn_next
            // 
            this.btn_next.Caption = null;
            this.btn_next.Font = new System.Drawing.Font("ＭＳ ゴシック", 90F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.btn_next.Location = new System.Drawing.Point(701, 463);
            this.btn_next.Name = "btn_next";
            this.btn_next.Size = new System.Drawing.Size(208, 139);
            this.btn_next.TabIndex = 16;
            this.btn_next.Text = "▶";
            this.btn_next.UseVisualStyleBackColor = true;
            this.btn_next.Click += new System.EventHandler(this.btn_next_Click_1);
            // 
            // lbl_DateTimeNow
            // 
            this.lbl_DateTimeNow.BackColor = System.Drawing.Color.Transparent;
            this.lbl_DateTimeNow.Font = new System.Drawing.Font("Yu Gothic UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DateTimeNow.ForeColor = System.Drawing.SystemColors.Control;
            this.lbl_DateTimeNow.Location = new System.Drawing.Point(985, 0);
            this.lbl_DateTimeNow.Name = "lbl_DateTimeNow";
            this.lbl_DateTimeNow.Size = new System.Drawing.Size(362, 52);
            this.lbl_DateTimeNow.TabIndex = 3;
            this.lbl_DateTimeNow.Text = "2026年12月07日(月) 11:44";
            this.lbl_DateTimeNow.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_close
            // 
            this.lbl_close.BackColor = System.Drawing.Color.White;
            this.lbl_close.BorderRadius = 15;
            this.lbl_close.Font = new System.Drawing.Font("ＭＳ ゴシック", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lbl_close.Location = new System.Drawing.Point(1068, 463);
            this.lbl_close.Name = "lbl_close";
            this.lbl_close.Size = new System.Drawing.Size(255, 139);
            this.lbl_close.TabIndex = 17;
            this.lbl_close.Text = "閉じる";
            this.lbl_close.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_close.Click += new System.EventHandler(this.lbl_close_Click);
            // 
            // lbl_person6
            // 
            this.lbl_person6.BackColor = System.Drawing.Color.White;
            this.lbl_person6.BorderRadius = 15;
            this.lbl_person6.Font = new System.Drawing.Font("ＭＳ ゴシック", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lbl_person6.Location = new System.Drawing.Point(923, 247);
            this.lbl_person6.Name = "lbl_person6";
            this.lbl_person6.Size = new System.Drawing.Size(400, 188);
            this.lbl_person6.TabIndex = 14;
            this.lbl_person6.Text = "名前6";
            this.lbl_person6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_person6.Click += new System.EventHandler(this.lbl_person6_Click);
            // 
            // lbl_person5
            // 
            this.lbl_person5.BackColor = System.Drawing.Color.White;
            this.lbl_person5.BorderRadius = 15;
            this.lbl_person5.Font = new System.Drawing.Font("ＭＳ ゴシック", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lbl_person5.Location = new System.Drawing.Point(479, 247);
            this.lbl_person5.Name = "lbl_person5";
            this.lbl_person5.Size = new System.Drawing.Size(400, 188);
            this.lbl_person5.TabIndex = 13;
            this.lbl_person5.Text = "名前5";
            this.lbl_person5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_person5.Click += new System.EventHandler(this.lbl_person5_Click);
            // 
            // lbl_person4
            // 
            this.lbl_person4.BackColor = System.Drawing.Color.White;
            this.lbl_person4.BorderRadius = 15;
            this.lbl_person4.Font = new System.Drawing.Font("ＭＳ ゴシック", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lbl_person4.Location = new System.Drawing.Point(27, 247);
            this.lbl_person4.Name = "lbl_person4";
            this.lbl_person4.Size = new System.Drawing.Size(403, 188);
            this.lbl_person4.TabIndex = 12;
            this.lbl_person4.Text = "名前4";
            this.lbl_person4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_person4.Click += new System.EventHandler(this.lbl_person4_Click);
            // 
            // lbl_person3
            // 
            this.lbl_person3.BackColor = System.Drawing.Color.White;
            this.lbl_person3.BorderRadius = 15;
            this.lbl_person3.Font = new System.Drawing.Font("ＭＳ ゴシック", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lbl_person3.Location = new System.Drawing.Point(920, 24);
            this.lbl_person3.Name = "lbl_person3";
            this.lbl_person3.Size = new System.Drawing.Size(403, 195);
            this.lbl_person3.TabIndex = 11;
            this.lbl_person3.Text = "名前3";
            this.lbl_person3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_person3.Click += new System.EventHandler(this.lbl_person3_Click);
            // 
            // lbl_person2
            // 
            this.lbl_person2.BackColor = System.Drawing.Color.White;
            this.lbl_person2.BorderRadius = 15;
            this.lbl_person2.Font = new System.Drawing.Font("ＭＳ ゴシック", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lbl_person2.Location = new System.Drawing.Point(476, 24);
            this.lbl_person2.Name = "lbl_person2";
            this.lbl_person2.Size = new System.Drawing.Size(403, 195);
            this.lbl_person2.TabIndex = 10;
            this.lbl_person2.Text = "名前2";
            this.lbl_person2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_person2.Click += new System.EventHandler(this.lbl_person2_Click);
            // 
            // lbl_person1
            // 
            this.lbl_person1.BackColor = System.Drawing.Color.White;
            this.lbl_person1.BorderRadius = 15;
            this.lbl_person1.Font = new System.Drawing.Font("ＭＳ ゴシック", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lbl_person1.Location = new System.Drawing.Point(27, 24);
            this.lbl_person1.Name = "lbl_person1";
            this.lbl_person1.Size = new System.Drawing.Size(403, 195);
            this.lbl_person1.TabIndex = 9;
            this.lbl_person1.Text = "名前1";
            this.lbl_person1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_person1.Click += new System.EventHandler(this.lbl_person1_Click);
            // 
            // frmDairinin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1350, 641);
            this.Controls.Add(this.lbl_close);
            this.Controls.Add(this.btn_next);
            this.Controls.Add(this.btn_back);
            this.Controls.Add(this.lbl_person6);
            this.Controls.Add(this.lbl_person5);
            this.Controls.Add(this.lbl_person4);
            this.Controls.Add(this.lbl_person3);
            this.Controls.Add(this.lbl_person2);
            this.Controls.Add(this.lbl_person1);
            this.Name = "frmDairinin";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.RoundedLabel lbl_person1;
        private Controls.RoundedLabel lbl_person2;
        private Controls.RoundedLabel lbl_person3;
        private Controls.RoundedLabel lbl_person4;
        private Controls.RoundedLabel lbl_person5;
        private Controls.RoundedLabel lbl_person6;
        private CtrlLib.MyControls.BaseButton btn_back;
        private CtrlLib.MyControls.BaseButton btn_next;
        private Controls.RoundedLabel lbl_close;
        private CtrlLib.MyControls.Label lbl_DateTimeNow;
    }
}