using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MST = tsuukan_v2.MSSQL.MST;
using OBJ = tsuukan_v2.MSSQL.MST.OBJ;

namespace tsuukan_v2.Form
{
    public partial class frmCalendar : System.Windows.Forms.Form
    {
        public frmCalendar()
        {
            InitializeComponent();
        }

        private int year = DateTime.Today.Year;
        private int month = DateTime.Today.Month;

        private Label[] days;

        private readonly Dictionary<string, string> monthPatterns = new Dictionary<string, string>();
        private readonly Dictionary<string, string> monthBikos = new Dictionary<string, string>();

        private readonly Dictionary<string, string> holidayEntries = new Dictionary<string, string>();
        private readonly Dictionary<string, string> lastWorkdayEntries = new Dictionary<string, string>();

        private bool isSyncing = false;
        private bool hasLoadedAllEntries = false;
        private bool isTodayPaintHooked = false;

        private void frmBase_Load(object sender, EventArgs e)
        {
            year = DateTime.Today.Year;
            month = DateTime.Today.Month;

            days = new Label[]
            {
                lb_00, lb_01, lb_02, lb_03, lb_04, lb_05, lb_06,
                lb_10, lb_11, lb_12, lb_13, lb_14, lb_15, lb_16,
                lb_20, lb_21, lb_22, lb_23, lb_24, lb_25, lb_26,
                lb_30, lb_31, lb_32, lb_33, lb_34, lb_35, lb_36,
                lb_40, lb_41, lb_42, lb_43, lb_44, lb_45, lb_46,
                lb_50, lb_51, lb_52, lb_53, lb_54, lb_55, lb_56
            };

            InitRichTextBoxStyle(nichishuku);
            InitRichTextBoxStyle(rtbLastWorkday);

            // 入力完了後（フォーカス移動時）に祝日欄の形式・年チェックを行う
            nichishuku.Leave -= nichishuku_Leave;
            nichishuku.Leave += nichishuku_Leave;

            LoadEntriesFromDbAndIni();
            LoadCalendar(year, month);
        }

        // DBとINIファイルから祝日・最終出勤日を読み込む
        private void LoadEntriesFromDbAndIni()
        {
            holidayEntries.Clear();
            lastWorkdayEntries.Clear();

            var latestWorkdayByYear = new Dictionary<string, (string DateKey, string Biko)>();

            try
            {
                var rows = MST.mst_calender.SELECT_ALL() ?? new List<OBJ.mst_calender>();
                foreach (var r in rows)
                {
                    if (string.IsNullOrWhiteSpace(r.cal_date)) continue;

                    string key = r.cal_date.Trim();
                    string p = (r.cal_pattern ?? "1").Trim();
                    string biko = (r.cal_biko ?? string.Empty).Trim();

                    // DBの yyyy/MM/dd 形式のみ受け付ける
                    if (!DateTime.TryParseExact(key, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                        continue;

                    if (p == "0")
                    {
                        if (dt.DayOfWeek != DayOfWeek.Sunday || !string.IsNullOrEmpty(biko))
                            holidayEntries[key] = biko;
                    }
                    else if (p == "4")
                    {
                        string yearKey = dt.ToString("yyyy");
                        if (!latestWorkdayByYear.TryGetValue(yearKey, out var current) ||
                            string.CompareOrdinal(key, current.DateKey) > 0)
                        {
                            latestWorkdayByYear[yearKey] = (key, biko);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("カレンダー読み込みエラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            foreach (var kv in latestWorkdayByYear)
                lastWorkdayEntries[kv.Value.DateKey] = kv.Value.Biko;

            foreach (var kv in LoadHolidaysFromIni())
            {
                if (!holidayEntries.ContainsKey(kv.Key))
                    holidayEntries[kv.Key] = kv.Value;
            }

            hasLoadedAllEntries = true;
        }

        // ini/holiday.txt から祝日一覧を読み込む（yyyy/MM/dd 形式のみ）
        private Dictionary<string, string> LoadHolidaysFromIni()
        {
            var result = new Dictionary<string, string>();
            try
            {
                string holidayPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ini", "holiday.txt");
                if (!File.Exists(holidayPath)) return result;

                foreach (string rawLine in File.ReadAllLines(holidayPath, Encoding.GetEncoding("Shift_JIS")))
                {
                    string line = rawLine.Trim();
                    if (string.IsNullOrEmpty(line)) continue;

                    ParseLine(line, out string datePart, out string biko);
                    if (DateTime.TryParseExact(datePart, "yyyy/MM/dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                    {
                        result[dt.ToString("yyyy/MM/dd")] = biko;
                    }
                }
            }
            catch
            {
            }
            return result;
        }

        // 1行のテキストを「日付部分」と「備考部分（括弧内）」に分解する
        private static void ParseLine(string line, out string datePart, out string biko)
        {
            biko = string.Empty;
            datePart = line;

            int openIdx = line.IndexOfAny(new[] { '(', '（' });
            if (openIdx >= 0)
            {
                int closeIdx = line.LastIndexOfAny(new[] { ')', '）' });
                biko = closeIdx > openIdx
                    ? line.Substring(openIdx + 1, closeIdx - openIdx - 1).Trim()
                    : line.Substring(openIdx + 1).Trim();
                datePart = line.Substring(0, openIdx).Trim();
            }
        }

        // 指定した年月のカレンダーを画面に描画する
        private void LoadCalendar(int y, int m)
        {
            if (!hasLoadedAllEntries)
                LoadEntriesFromDbAndIni();

            lb_year.Text = y + "年";
            lb_month.Text = m + "月";

            RebuildMonthPatternsFromEntries();

            DateTime firstDay = new DateTime(y, m, 1);
            int startPos = (int)firstDay.DayOfWeek;
            int totalDays = DateTime.DaysInMonth(y, m);

            int currentDay = 1;
            for (int i = 0; i < days.Length; i++)
            {
                if (i < startPos || currentDay > totalDays)
                {
                    days[i].Text = "";
                    days[i].Tag = null;
                    days[i].BackColor = Color.FromArgb(255, 255, 255);
                    days[i].ForeColor = Color.Black;
                }
                else
                {
                    DateTime dt = new DateTime(y, m, currentDay);
                    days[i].Text = currentDay.ToString();
                    days[i].Tag = dt;
                    currentDay++;
                }
            }

            SyncTextBoxesFromEntries();
            RefreshCalendarColors();
        }

        // 祝日・最終出勤日の情報から当月のパターンと備考を再構築する
        private void RebuildMonthPatternsFromEntries()
        {
            monthPatterns.Clear();
            monthBikos.Clear();

            int totalDays = DateTime.DaysInMonth(year, month);
            for (int d = 1; d <= totalDays; d++)
            {
                DateTime dt = new DateTime(year, month, d);
                string key = dt.ToString("yyyy/MM/dd");

                if (dt.DayOfWeek == DayOfWeek.Sunday)
                    monthPatterns[key] = "0";
                else if (dt.DayOfWeek == DayOfWeek.Saturday)
                    monthPatterns[key] = "2";
                else
                    monthPatterns[key] = "1";

                monthBikos[key] = string.Empty;
            }

            foreach (var kv in lastWorkdayEntries)
            {
                if (monthPatterns.ContainsKey(kv.Key))
                {
                    monthPatterns[kv.Key] = "4";
                    monthBikos[kv.Key] = kv.Value;
                }
            }

            foreach (var kv in holidayEntries)
            {
                if (monthPatterns.ContainsKey(kv.Key))
                {
                    monthPatterns[kv.Key] = "0";
                    monthBikos[kv.Key] = kv.Value;
                }
            }
        }

        private string FormatLineWithBiko(string dateKey, string biko)
        {
            string cleanBiko = (biko ?? string.Empty).Trim();
            return string.IsNullOrEmpty(cleanBiko) ? dateKey : $"{dateKey} ({cleanBiko})";
        }

        private void InitRichTextBoxStyle(RichTextBox rtb)
        {
            if (rtb == null) return;
            rtb.DetectUrls = false;
            rtb.LanguageOption = RichTextBoxLanguageOptions.UIFonts;
            rtb.Font = new Font("MS Gothic", 14f, FontStyle.Regular);
            rtb.ForeColor = Color.Black;
        }

        private void ForceUniformStyle(RichTextBox rtb)
        {
            if (rtb == null || rtb.TextLength == 0) return;

            int start = rtb.SelectionStart;
            int len = rtb.SelectionLength;

            rtb.SelectAll();
            rtb.SelectionFont = rtb.Font;
            rtb.SelectionColor = rtb.ForeColor;

            rtb.SelectionStart = start;
            rtb.SelectionLength = len;
            rtb.SelectionFont = rtb.Font;
            rtb.SelectionColor = rtb.ForeColor;
        }

        // 表示中の年の祝日・最終出勤日をテキストボックスへ反映する
        private void SyncTextBoxesFromEntries()
        {
            isSyncing = true;
            try
            {
                string yearPrefix = year.ToString("D4") + "/";

                var holidayLines = holidayEntries
                    .Where(kv => kv.Key.StartsWith(yearPrefix))
                    .OrderBy(kv => kv.Key)
                    .Select(kv => FormatLineWithBiko(kv.Key, kv.Value));

                var workdayLines = lastWorkdayEntries
                    .Where(kv => kv.Key.StartsWith(yearPrefix))
                    .OrderBy(kv => kv.Key)
                    .Take(1)
                    .Select(kv => FormatLineWithBiko(kv.Key, kv.Value));

                nichishuku.Text = string.Join(Environment.NewLine, holidayLines);
                rtbLastWorkday.Text = string.Join(Environment.NewLine, workdayLines);

                ForceUniformStyle(nichishuku);
                ForceUniformStyle(rtbLastWorkday);
            }
            finally
            {
                isSyncing = false;
            }
        }

        // 表示中の年に対応するエントリのみを差し替える
        private void ReplaceEntriesForCurrentYear(Dictionary<string, string> targetStore, Dictionary<string, string> parsed)
        {
            string yearPrefix = year.ToString("D4") + "/";
            foreach (var k in targetStore.Keys.Where(x => x.StartsWith(yearPrefix)).ToList())
                targetStore.Remove(k);

            foreach (var kv in parsed.Where(x => x.Key.StartsWith(yearPrefix)))
                targetStore[kv.Key] = kv.Value;
        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {
            if (isSyncing) return;

            isSyncing = true;
            try { ForceUniformStyle(nichishuku); }
            finally { isSyncing = false; }

            // 入力中はエラーを出さず、正しい形式・年の日付のみカレンダー色へ反映する
            ParseBox(nichishuku, "祝日", out var parsed, out _);
            ReplaceEntriesForCurrentYear(holidayEntries, parsed);

            RebuildMonthPatternsFromEntries();
            RefreshCalendarColors();
        }

        private void nichishuku_Leave(object sender, EventArgs e)
        {
            if (isSyncing) return;

            // フォーカスが外れたタイミングで形式エラー・他年エラーをチェックする
            ParseBox(nichishuku, "祝日", out _, out var errors);
            if (errors.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, errors),
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (isSyncing) return;

            isSyncing = true;
            try { ForceUniformStyle(rtbLastWorkday); }
            finally { isSyncing = false; }

            ParseSingleLastWorkdayBox(out var parsed, out _);
            ReplaceEntriesForCurrentYear(lastWorkdayEntries, parsed);

            RebuildMonthPatternsFromEntries();
            RefreshCalendarColors();
        }

        // 最終出勤日欄（1日のみ）を解析・検証する（yyyy/MM/dd 形式のみ）
        private void ParseSingleLastWorkdayBox(
            out Dictionary<string, string> parsed,
            out List<string> errors)
        {
            parsed = new Dictionary<string, string>();
            errors = new List<string>();

            if (rtbLastWorkday == null || string.IsNullOrWhiteSpace(rtbLastWorkday.Text)) return;

            var lines = rtbLastWorkday.Text
                .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim())
                .Where(l => !string.IsNullOrEmpty(l))
                .ToList();

            if (lines.Count > 1)
                errors.Add($"[最終出勤日] {year}年の最終出勤日は1日のみ入力できます（複数行は不可）。");

            for (int i = 0; i < lines.Count; i++)
            {
                ParseLine(lines[i], out string datePart, out string biko);

                // yyyy/MM/dd 形式のみ許可する（yyyy-MM-dd や省略表記はエラー）
                if (!DateTime.TryParseExact(
                    datePart,
                    "yyyy/MM/dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dt))
                {
                    errors.Add($"[最終出勤日] {i + 1}行目: \"{datePart}\" は yyyy/MM/dd 形式で入力してください（例: {year}/{month:D2}/01）。");
                    continue;
                }

                // 表示中の年以外の日付はエラーにする
                if (dt.Year != year)
                {
                    errors.Add($"[最終出勤日] {year}年画面では {year}年の日付を入力してください（入力: {dt:yyyy/MM/dd}）。");
                    continue;
                }

                string key = dt.ToString("yyyy/MM/dd");
                if (!parsed.ContainsKey(key))
                    parsed[key] = biko;
            }

            if (parsed.Count > 1)
            {
                var first = parsed.First();
                parsed.Clear();
                parsed[first.Key] = first.Value;
            }
        }

        // 祝日欄の各行を解析・検証する（yyyy/MM/dd 形式かつ表示年のみ許可）
        private void ParseBox(
            RichTextBox rtb,
            string boxLabel,
            out Dictionary<string, string> parsed,
            out List<string> errors)
        {
            parsed = new Dictionary<string, string>();
            errors = new List<string>();

            if (rtb == null || string.IsNullOrWhiteSpace(rtb.Text)) return;

            var lines = rtb.Text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                ParseLine(line, out string datePart, out string biko);

                // yyyy/MM/dd 形式のみ許可する（yyyy-MM-dd や省略表記はエラー）
                if (!DateTime.TryParseExact(
                    datePart,
                    "yyyy/MM/dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dt))
                {
                    errors.Add($"[{boxLabel}] {i + 1}行目: \"{datePart}\" は yyyy/MM/dd 形式で入力してください（例: {year}/{month:D2}/01）。");
                    continue;
                }

                // 表示中の年以外の日付はエラーにする
                if (dt.Year != year)
                {
                    errors.Add($"[{boxLabel}] {i + 1}行目: {year}年画面では {year}年の日付を入力してください（入力: {dt:yyyy/MM/dd}）。");
                    continue;
                }

                string key = dt.ToString("yyyy/MM/dd");
                if (parsed.ContainsKey(key))
                {
                    errors.Add($"[{boxLabel}] 日付 {key} が同じ欄内で重複しています。");
                    continue;
                }

                parsed[key] = biko;
            }
        }

        private void EnsureTodayPaintHooks()
        {
            if (isTodayPaintHooked || days == null) return;

            foreach (var lbl in days)
            {
                if (lbl == null) continue;
                lbl.Paint -= DayLabel_Paint;
                lbl.Paint += DayLabel_Paint;
            }
            isTodayPaintHooked = true;
        }

        // 本日の日付ラベルに枠線と「今日」バッジを描画する
        private void DayLabel_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is Label lbl) || !(lbl.Tag is DateTime dt)) return;
            if (dt.Date != DateTime.Today) return;

            using (var pen = new Pen(Color.Black, 2f))
            {
                var rect = lbl.ClientRectangle;
                rect.Inflate(-1, -1);
                e.Graphics.DrawRectangle(pen, rect);
            }

            const string badge = "今日";
            using (var font = new Font("MS Gothic", 7.5f, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.DodgerBlue))
            {
                var size = e.Graphics.MeasureString(badge, font);
                float x = (lbl.ClientSize.Width - size.Width) / 2f;
                float y = lbl.ClientSize.Height - size.Height - 2f;
                e.Graphics.DrawString(badge, font, brush, x, y);
            }
        }

        // カレンダー各日付の背景色・文字色を更新する
        private void RefreshCalendarColors()
        {
            EnsureTodayPaintHooks();

            foreach (var lbl in days)
            {
                if (!(lbl.Tag is DateTime dt)) continue;
                string key = dt.ToString("yyyy/MM/dd");
                string p = monthPatterns.ContainsKey(key) ? monthPatterns[key] : "1";

                if (p == "0")
                {
                    lbl.BackColor = Color.FromArgb(252, 228, 228);
                    lbl.ForeColor = Color.Red;
                }
                else if (lastWorkdayEntries.ContainsKey(key) || p == "4")
                {
                    lbl.BackColor = Color.FromArgb(255, 248, 214);
                    lbl.ForeColor = Color.Black;
                }
                else if (dt.DayOfWeek == DayOfWeek.Saturday || p == "2")
                {
                    lbl.BackColor = Color.FromArgb(233, 246, 254);
                    lbl.ForeColor = Color.Black;
                }
                else
                {
                    lbl.BackColor = Color.FromArgb(255, 255, 255);
                    lbl.ForeColor = Color.Black;
                }
                lbl.Invalidate();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var allErrors = new List<string>();
            ParseBox(nichishuku, "祝日", out var holidays, out var errHoliday);
            ParseSingleLastWorkdayBox(out var workdays, out var errWorkday);

            allErrors.AddRange(errHoliday);
            allErrors.AddRange(errWorkday);

            foreach (var dupDate in holidays.Keys.Intersect(workdays.Keys).OrderBy(x => x))
                allErrors.Add($"日付 {dupDate} が「祝日」と「最終出勤日」の両方で重複しています。");

            if (allErrors.Count > 0)
            {
                MessageBox.Show("入力内容にエラーがあります：\n\n" + string.Join(Environment.NewLine, allErrors),
                    "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(year + "年カレンダー（祝日・最終出勤日）を保存しますか？",
                "保存確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                ReplaceEntriesForCurrentYear(holidayEntries, holidays);
                ReplaceEntriesForCurrentYear(lastWorkdayEntries, workdays);

                RebuildMonthPatternsFromEntries();

                string yearPrefix = year.ToString("D4") + "/";

                foreach (var kv in holidayEntries.Where(x => x.Key.StartsWith(yearPrefix)).OrderBy(x => x.Key))
                    SaveCalendarRow(kv.Key, "0", kv.Value);

                foreach (var kv in lastWorkdayEntries.Where(x => x.Key.StartsWith(yearPrefix)).Take(1))
                    SaveCalendarRow(kv.Key, "4", kv.Value);

                foreach (var kv in monthPatterns.OrderBy(x => x.Key))
                {
                    string biko = monthBikos.ContainsKey(kv.Key) ? monthBikos[kv.Key] : string.Empty;
                    SaveCalendarRow(kv.Key, kv.Value, biko);
                }

                SyncTextBoxesFromEntries();
                RefreshCalendarColors();

                MessageBox.Show("保存しました。", "保存完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // カレンダー1日分のデータを登録または更新する
        private void SaveCalendarRow(string calDate, string calPattern, string calBiko)
        {
            int affected;
            if (MST.mst_calender.ExistsByDate(calDate))
            {
                affected = MST.mst_calender.UpdateCalendar(calDate, calPattern, calBiko);
            }
            else
            {
                affected = MST.mst_calender.InsertCalendar(calDate, calPattern);
                if (affected > 0 && !string.IsNullOrEmpty(calBiko))
                    affected = MST.mst_calender.UpdateCalendar(calDate, calPattern, calBiko);
            }

            if (affected <= 0)
                throw new Exception("保存に失敗しました: " + calDate);
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            month--;
            if (month < 1) { month = 12; year--; }
            LoadCalendar(year, month);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            month++;
            if (month > 12) { month = 1; year++; }
            LoadCalendar(year, month);
        }

        private void btn_close_Click(object sender, EventArgs e) => this.Close();
    }
}