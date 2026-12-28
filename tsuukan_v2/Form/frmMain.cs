using CtrlLib;
using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using tsuukan_v2.Classes;

namespace tsuukan_v2.Forms
{
    public partial class frmMain : System.Windows.Forms.Form
    {
        // 通函の回数
        private const int MAX_TSUUKAN = 4;

        // 担当社員
        private string tanto1;
        private string tanto2;
        private string tantoName1;
        private string tantoName2;

        private string[] yoteiTimes = new string[MAX_TSUUKAN + 1];
        private string[] checkPersons = new string[MAX_TSUUKAN + 1];

        // 実績時間
        private string[] checkTimes = new string[MAX_TSUUKAN + 1];

        // 通函の進行状況
        private int lastTsuukan;
        private int nextTsuukan;

        // アラート設定
        private int alertCount1;
        private int alertCount2;
        private int alertCount3;

        // 現在日時
        private DateTime nowDt;

        // Timer
        private System.Windows.Forms.Timer clockTimer;
        private System.Windows.Forms.Timer blinkTimer;
        private System.Windows.Forms.Timer displayTimer;

        private bool blinkState = false;
        private Color originalBackColor;
        private bool isAlertSoundPlaying = false;

        // Font（Timerのたびにnewしない）
        private readonly Font fontNoSchedule =
            new Font("Times New Roman", 60.00f, FontStyle.Bold, GraphicsUnit.Point, 128);

        private readonly Font fontFinished =
            new Font("Times New Roman", 70.25f, FontStyle.Bold, GraphicsUnit.Point, 128);

        private readonly Font fontNextTime =
            new Font("Times New Roman", 200.25f, FontStyle.Bold, GraphicsUnit.Point, 128);

        private bool hasShownNoCalendarAlert = false;
        private bool hasShownNoPatternAlert = false;

        private const string INI_SECTION_SETTING = "SETTING";
        private bool isRefreshing = false;
        private DateTime lastProcessedDate;

        private static readonly string INI_FILE_PATH =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.ini");

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(
            string command,
            string returnValue,
            int returnLength,
            IntPtr winHandle);

        private bool isTantoValid = false;

        public frmMain()
        {
            nowDt = DateTime.Now;

            InitializeComponent();

            alertCount1 = kernel32.IniReadKeyInt(
                INI_FILE_PATH, INI_SECTION_SETTING, "alert1", -5);

            alertCount2 = kernel32.IniReadKeyInt(
                INI_FILE_PATH, INI_SECTION_SETTING, "alert2", 0);

            alertCount3 = kernel32.IniReadKeyInt(
                INI_FILE_PATH, INI_SECTION_SETTING, "alert3", 3);

            originalBackColor = lbl_nextTime.BackColor;

            // 点滅Timer
            blinkTimer = new System.Windows.Forms.Timer();
            blinkTimer.Interval = 500;
            blinkTimer.Tick += (sender, e) =>
            {
                blinkState = !blinkState;
                lbl_nextTime.BackColor =
                    blinkState ? Color.Yellow : Color.Red;
            };

            // 現在日時を更新
            UpdateDateTime();

            // 今日と翌月のカレンダーを作成
            //MSSQL.MST.mst_calender.makeTodayCalendar(nowDt);
            //MSSQL.MST.mst_calender.makeNextMonthCalendar(nowDt);
            lastProcessedDate = nowDt.Date;

            // 初期データを読み込む
            LoadJisseki();
            LoadTanto();
            LoadSchedule();
            screenSet();

            // DBデータを5秒ごとに再読み込み
            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 5000;
            clockTimer.Tick += (sender, e) =>
            {
                if (isRefreshing)
                    return;

                isRefreshing = true;

                try
                {
                    LoadSchedule();
                    LoadJisseki();
                    screenSet();
                }
                finally
                {
                    isRefreshing = false;
                }
            };

            // 画面表示と時刻を1秒ごとに更新
            displayTimer = new System.Windows.Forms.Timer();
            displayTimer.Interval = 1000;
            displayTimer.Tick += (sender, e) =>
            {
                UpdateDateTime();

                // 日付が変わった場合、当日分のデータを読み直す
                if (lastProcessedDate != nowDt.Date)
                {
                    //MSSQL.MST.mst_calender.makeTodayCalendar(nowDt);
                    //MSSQL.MST.mst_calender.makeNextMonthCalendar(nowDt);

                    lastProcessedDate = nowDt.Date;

                    LoadTanto();
                    LoadSchedule();
                    LoadJisseki();
                }

                screenSet();
            };

            clockTimer.Start();
            displayTimer.Start();
        }

        private void LoadTanto()
        {
            // 前日データが残らないように初期化
            tanto1 = null;
            tanto2 = null;
            tantoName1 = null;
            tantoName2 = null;
            isTantoValid = false;

            string dayOfWeek = ((int)nowDt.DayOfWeek).ToString();
            var tanto = MSSQL.MST.mst_tanto.SelectByKey(dayOfWeek);

            if (tanto == null)
            {
                Debug.WriteLine("今日の担当者データが存在しません。");
                return;
            }

            tanto1 = tanto.tnt_tanto1;
            tanto2 = tanto.tnt_tanto2;

            // 担当者1の名前を取得
            if (!string.IsNullOrEmpty(tanto1))
            {
                var person1 = MSSQL.MST.mst_person.SelectByKey(tanto1);
                if (person1 != null)
                {
                    tantoName1 = person1.psn_name;
                    isTantoValid = true;
                }
                    
            }

            // 担当者2の名前を取得
            if (!string.IsNullOrEmpty(tanto2))
            {
                var person2 = MSSQL.MST.mst_person.SelectByKey(tanto2);
                if (person2 != null)
                {
                    tantoName2 = person2.psn_name;
                    isTantoValid = true;
                }
                    
            }
        }

        private void LoadSchedule()
        {
            Array.Clear(yoteiTimes, 0, yoteiTimes.Length);
            lastTsuukan = -1;

            string today = nowDt.ToString("yyyy/MM/dd");
            var calendar = MSSQL.MST.mst_calender.SelectByKey(today);

            if (calendar == null)
            {
                if (!hasShownNoCalendarAlert)
                {
                    hasShownNoCalendarAlert = true;
                    Debug.WriteLine("mst_calendarデータが見つかりません: " + today);
                }

                return;
            }

            hasShownNoCalendarAlert = false;

            string patternID = (calendar.cal_pattern ?? "").Trim();
            var pattern = MSSQL.MST.mst_timePattern.SelectByKey(patternID);

            if (pattern == null)
            {
                if (!hasShownNoPatternAlert)
                {
                    hasShownNoPatternAlert = true;
                    Debug.WriteLine("mst_timePatternデータが見つかりません: " + patternID);
                }

                return;
            }

            hasShownNoPatternAlert = false;

            // 現在の画面は4回分の通函を表示・処理する
            yoteiTimes[0] = pattern.tpt_time1;
            yoteiTimes[1] = pattern.tpt_time2;
            yoteiTimes[2] = pattern.tpt_time3;
            yoteiTimes[3] = pattern.tpt_time4;

            for (int i = 0; i < MAX_TSUUKAN; i++)
            {
                if (!string.IsNullOrWhiteSpace(yoteiTimes[i]))
                    lastTsuukan = i;
            }
        }

        private void LoadJisseki()
        {
            Array.Clear(checkPersons, 0, checkPersons.Length);
            Array.Clear(checkTimes, 0, checkTimes.Length);

            nextTsuukan = 0;

            var jissekiList =
                MSSQL.DAT.dat_jisseki.getByDate(nowDt.ToString("yyyy/MM/dd"));

            if (jissekiList == null || jissekiList.Count == 0)
                return;

            foreach (var jisseki in jissekiList)
            {
                int index = jisseki.jsk_timing;

                if (index < 0 || index >= MAX_TSUUKAN)
                    continue;

                checkPersons[index] = jisseki.jsk_check_person_name ?? "";
                checkTimes[index] = jisseki.jsk_jikko_time ?? "";

                if (jisseki.jsk_overFlg == "1")
                    checkTimes[index] = "☠" + checkTimes[index];

                nextTsuukan = Math.Max(nextTsuukan, index + 1);
            }
        }

        private void screenSet()
        {
            if (lastTsuukan >= 0)
            {
                // 担当者を表示
                lbl_tanto.Text = tantoName1 ?? "";
                lbl_tanto_click.Text = tantoName1 ?? "";

                // 実績確認者を表示
                lbl_check1.Text = checkPersons[0] ?? "";
                lbl_check2.Text = checkPersons[1] ?? "";
                lbl_check3.Text = checkPersons[2] ?? "";
                lbl_check4.Text = checkPersons[3] ?? "";

                // 実績時間を表示
                lbl_checkTime1.Text = checkTimes[0] ?? "";
                lbl_checkTime2.Text = checkTimes[1] ?? "";
                lbl_checkTime3.Text = checkTimes[2] ?? "";
                lbl_checkTime4.Text = checkTimes[3] ?? "";

                // 予定時間を表示
                lbl_time1.Text = yoteiTimes[0] ?? "";
                lbl_time2.Text = yoteiTimes[1] ?? "";
                lbl_time3.Text = yoteiTimes[2] ?? "";
                lbl_time4.Text = yoteiTimes[3] ?? "";
            }

            // 本日の通函予定が存在しない場合
            if (lastTsuukan < 0)
            {
                StopBlink();

                lbl_yoteiMessage.Visible = false;
                lbl_nextTime.Font = fontNoSchedule;
                lbl_nextTime.Text = "本日は通函の予定はありません。";

                lbl_time1.Text = "";
                lbl_time2.Text = "";
                lbl_time3.Text = "";
                lbl_time4.Text = "";

                lbl_check1.Text = "";
                lbl_check2.Text = "";
                lbl_check3.Text = "";
                lbl_check4.Text = "";

                lbl_checkTime1.Text = "";
                lbl_checkTime2.Text = "";
                lbl_checkTime3.Text = "";
                lbl_checkTime4.Text = "";

                lbl_tanto.Text = "";
                lbl_tanto_click.Text = "";

                jissekiMode();
                return;
            }

            // 担当者を表示
            lbl_tanto.Text = tantoName1 ?? "";
            lbl_tanto_click.Text = tantoName1 ?? "";

            // 実績確認者を表示
            lbl_check1.Text = checkPersons[0] ?? "";
            lbl_check2.Text = checkPersons[1] ?? "";
            lbl_check3.Text = checkPersons[2] ?? "";
            lbl_check4.Text = checkPersons[3] ?? "";

            // 実績時間を表示
            lbl_checkTime1.Text = checkTimes[0] ?? "";
            lbl_checkTime2.Text = checkTimes[1] ?? "";
            lbl_checkTime3.Text = checkTimes[2] ?? "";
            lbl_checkTime4.Text = checkTimes[3] ?? "";

            // 予定時間を表示
            lbl_time1.Text = yoteiTimes[0] ?? "";
            lbl_time2.Text = yoteiTimes[1] ?? "";
            lbl_time3.Text = yoteiTimes[2] ?? "";
            lbl_time4.Text = yoteiTimes[3] ?? "";

            // 次回の通函を取得
            while (nextTsuukan <= lastTsuukan &&
                   string.IsNullOrWhiteSpace(yoteiTimes[nextTsuukan]))
            {
                nextTsuukan++;
            }

            // 本日の通函が終了した場合
            if (nextTsuukan > lastTsuukan)
            {
                StopBlink();
                lbl_yoteiMessage.Visible = false;

                lbl_nextTime.Font = fontFinished;
                lbl_nextTime.Text = "本日の通函は終了しました。";

                jissekiMode();
                return;
            }

            // 次回の予定時間を表示
            lbl_yoteiMessage.Visible = true;

            lbl_nextTime.Font = fontNextTime;
            lbl_nextTime.Text = yoteiTimes[nextTsuukan];

            DateTime yoteiTime = DateTime.Parse(
                nowDt.ToString("yyyy/MM/dd") + " " + yoteiTimes[nextTsuukan]);

            if (nowDt >= yoteiTime.AddMinutes(alertCount1))
                buttonMode();
            else
                jissekiMode();

            UpdateAlertDisplay();
        }

        private void jissekiMode()
        {
            pnl_jisseki.Visible = true;
            pnl_todayTanto.Visible = true;

            lbl_tanto_click.Visible = false;
            lbl_dairiTop.Visible = false;
            lbl_dairiBottom.Visible = false;
            lbl_oshiraseMessage.Visible = false;

            StopBlink();
        }

        private void buttonMode()
        {
            pnl_jisseki.Visible = false;
            pnl_todayTanto.Visible = false;

            lbl_tanto_click.Visible = isTantoValid;
            lbl_dairiTop.Visible = true;
            lbl_dairiBottom.Visible = true;

            lbl_oshiraseMessage.Visible = true;
        }

        private void StartBlink()
        {
            if (blinkTimer.Enabled)
                return;

            blinkState = false;
            blinkTimer.Start();
        }

        private void StopBlink()
        {
            blinkTimer.Stop();
            blinkState = false;

            lbl_nextTime.BackColor = originalBackColor;

            if (isAlertSoundPlaying)
                stopSound();
        }

        private void UpdateAlertDisplay()
        {
            // Không có lịch hoặc đã hoàn thành 通函
            if (lastTsuukan < 0 || nextTsuukan > lastTsuukan)
            {
                StopBlink();
                return;
            }

            if (string.IsNullOrWhiteSpace(yoteiTimes[nextTsuukan]))
            {
                StopBlink();
                return;
            }

            DateTime yoteiTime = DateTime.Parse(
                nowDt.ToString("yyyy/MM/dd") + " " + yoteiTimes[nextTsuukan]);

            // Mức 3: Trễ alertCount3 phút - nhấp nháy và phát âm thanh
            if (nowDt >= yoteiTime.AddMinutes(alertCount3))
            {
                StartBlink();

                if (!isAlertSoundPlaying)
                    beep();
            }
            // Mức 2: Đến ngưỡng alertCount2 - màu đỏ
            else if (nowDt >= yoteiTime.AddMinutes(alertCount2))
            {
                StopBlink();
                lbl_nextTime.BackColor = Color.Yellow;
            }
            // Mức 1: Đến ngưỡng alertCount1 - màu vàng
            else if (nowDt >= yoteiTime.AddMinutes(alertCount1))
            {
                StopBlink();
                //lbl_nextTime.BackColor = Color.Yellow;
            }
            else
            {
                StopBlink();
            }
        }

        private void beep()
        {
            if (isAlertSoundPlaying)
                return;

            string soundFile = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "alertSound",
                "default.mp3");

            if (!File.Exists(soundFile))
            {
                Debug.WriteLine("Sound file not found: " + soundFile);
                return;
            }

            mciSendString("close MySound", null, 0, IntPtr.Zero);

            int result = mciSendString(
                $"open \"{soundFile}\" type mpegvideo alias MySound",
                null,
                0,
                IntPtr.Zero);

            if (result != 0)
            {
                Debug.WriteLine("Cannot open sound file. MCI error: " + result);
                return;
            }

            result = mciSendString(
                "play MySound repeat",
                null,
                0,
                IntPtr.Zero);

            if (result == 0)
            {
                isAlertSoundPlaying = true;
            }
            else
            {
                mciSendString("close MySound", null, 0, IntPtr.Zero);
                Debug.WriteLine("Cannot play sound file. MCI error: " + result);
            }
        }

        private void stopSound()
        {
            mciSendString("stop MySound", null, 0, IntPtr.Zero);
            mciSendString("close MySound", null, 0, IntPtr.Zero);

            isAlertSoundPlaying = false;
        }

        public void InsJisseki(string tantoID, string tantoName)
        {
            if (nextTsuukan > lastTsuukan)
            {
                MessageBox.Show("本日の通函は既に終了しています。");
                return;
            }

            try
            {
                int result = JissekiManager.RegisterJisseki(
                    tantoID,
                    tantoName,
                    nextTsuukan,
                    lastTsuukan,
                    yoteiTimes[nextTsuukan],
                    tanto1,
                    tantoName1,
                    tanto2,
                    tantoName2,
                    alertCount3);

                if (result == 0)
                    MessageBox.Show("実績の登録に失敗しました。");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "実績登録時にエラーが発生しました。\n" + ex.Message);
            }
        }

        private void UpdateDateTime()
        {
            nowDt = DateTime.Now;

            lbl_DateTimeNow.Text =
                nowDt.ToString("yyyy年MM月dd日(ddd) HH:mm");
        }

        private void lbl_tanto_click_Click(object sender, EventArgs e)
        {
            stopSound();

            InsJisseki(tanto1, tantoName1);

            LoadSchedule();
            LoadJisseki();
            screenSet();
        }
        private void roundedLabel2_Click(object sender, EventArgs e)
        {
            frmDairinin form = new frmDairinin(tanto1, tanto2);

            Point screenLocation = this.PointToScreen(Point.Empty);

            form.StartPosition = FormStartPosition.Manual;
            form.Location = screenLocation;

            if (form.ShowDialog(this.FindForm()) == DialogResult.OK)
            {
                string personID = form.SelectedPersonID;
                string personName = form.SelectedPersonName;

                InsJisseki(personID, personName);

                LoadJisseki();
                LoadTanto();
                LoadSchedule();
                screenSet();
            }
        }

        private void 終了ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            clockTimer?.Stop();
            displayTimer?.Stop();
            blinkTimer?.Stop();

            clockTimer?.Dispose();
            displayTimer?.Dispose();
            blinkTimer?.Dispose();

            fontNoSchedule.Dispose();
            fontFinished.Dispose();
            fontNextTime.Dispose();

            stopSound();

            base.OnFormClosed(e);
        }

        private void lbl_dairiTop_MouseEnter(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Color.WhiteSmoke;
        }

        private void lbl_dairiTop_MouseLeave(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Color.White;
        }

        private void lbl_tanto_click_MouseEnter(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Color.FromArgb(8, 52, 110);
        }

        private void lbl_tanto_click_MouseLeave(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Color.FromArgb(7, 40, 85);
        }
    }
}
