using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MST = tsuukan_v2.MSSQL.MST;
using OBJ = tsuukan_v2.MSSQL.MST.OBJ;

namespace tsuukan_v2.Form
{
    public partial class frmTanto : System.Windows.Forms.Form
    {
        private static readonly string[] DayNames =
        {
            "日曜日", "月曜日", "火曜日", "水曜日", "木曜日", "金曜日", "土曜日"
        };

        // 担当者2の「未設定（削除）」用表示文字
        private const string Tanto2NoneText = "---";

        // 社員名（psn_name: varchar(10)）の最大バイト数（Shift_JIS）
        private const int MaxPersonNameBytes = 10;

        private string _selectedOriginalDay = null;
        private bool _isBindingGrid = false;
        private string _selectedOriginalId2 = null;
        private bool _isBindingGrid2 = false;
        private bool _isSanitizingId2 = false;
        // スコア欄の入力整形中の再入防止フラグ
        private bool _isSanitizingScore = false;

        public frmTanto()
        {
            InitializeComponent();

            dataGridView1.DefaultCellStyle.Font = new Font("Yu Gothic UI", 12);
            dataGridView2.DefaultCellStyle.Font = new Font("Yu Gothic UI", 12);

            txt_tantoid.KeyPress += txt_tantoid_KeyPress;
            txt_tantoid.TextChanged += txt_tantoid_TextChanged;
            txt_tantoid.ImeMode = ImeMode.Disable;
            txt_tantoid.MaxLength = 6;

            // DBの psn_name が varchar(10) のため、画面上も最大10文字に制限する
            txt_tantomei.MaxLength = 10;

            // スコア欄は半角数字のみ入力可能にする
            txt_score.KeyPress += txt_score_KeyPress;
            txt_score.TextChanged += txt_score_TextChanged;
            txt_score.ImeMode = ImeMode.Disable;
        }

        private void frmtanto_Load(object sender, EventArgs e)
        {
            LoadTantoCombo();
            LoadTantoGrid();
            LoadPersonGrid();
        }

        // Shift_JIS（CP932）でのバイト数を取得する
        private static int GetShiftJisByteCount(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            return Encoding.GetEncoding(932).GetByteCount(text);
        }

        // mst_person の担当者一覧を ucComboBox に設定する
        private void LoadTantoCombo()
        {
            var people = MST.mst_person.SELECT_ALL() ?? new List<OBJ.mst_person>();

            cb_tanto1.Clear();
            cb_tanto2.Clear();

            // 担当者2の先頭に「---」（未設定／削除用）を追加する
            cb_tanto2.AddItem(Tanto2NoneText, "");

            foreach (var person in people.OrderBy(x => x.psn_ID))
            {
                string id = Convert.ToString(person.psn_ID);
                string name = Convert.ToString(person.psn_name);

                cb_tanto1.AddItem(name, id);
                cb_tanto2.AddItem(name, id);
            }

            cb_tanto1.SelectedIndex = -1;
            cb_tanto2.SelectedIndex = 0;
        }

        private static bool IsHalfWidthDigitsOnly(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            return value.All(c => c >= '0' && c <= '9');
        }

        // 社員番号が社員マスタに存在するか確認する
        private bool IsPersonExists(string personId)
        {
            if (string.IsNullOrWhiteSpace(personId))
                return false;

            var people = MST.mst_person.SELECT_ALL() ?? new List<OBJ.mst_person>();

            return people.Any(x =>
                string.Equals(Convert.ToString(x.psn_ID).Trim(),
                              personId.Trim(),
                              StringComparison.Ordinal));
        }

        // 社員番号が担当マスタで使用されているか確認する
        private bool IsPersonUsedInTanto(string personId)
        {
            if (string.IsNullOrWhiteSpace(personId))
                return false;

            var tantoRows = MST.mst_tanto.SELECT_ALL()
                ?? new List<OBJ.mst_tanto>();

            return tantoRows
                .Where(x => x != null)
                .Any(x =>
                    string.Equals(
                        Convert.ToString(x.tnt_tanto1)?.Trim(),
                        personId.Trim(),
                        StringComparison.Ordinal)
                    ||
                    string.Equals(
                        Convert.ToString(x.tnt_tanto2)?.Trim(),
                        personId.Trim(),
                        StringComparison.Ordinal)
                );
        }

        // 今週の担当マスタに既に登録されている社員を確認する
        private bool ConfirmWeeklyDuplicate(OBJ.mst_tanto data, string excludeDay)
        {
            var personIds = new[]
            {
                data.tnt_tanto1,
                data.tnt_tanto2
            }
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Select(id => id.Trim())
            .Distinct(StringComparer.Ordinal)
            .ToList();

            if (personIds.Count == 0)
                return true;

            int excludeDayCode = GetDayCode(excludeDay);

            var tantoRows = MST.mst_tanto.SELECT_ALL()
                ?? new List<OBJ.mst_tanto>();

            var duplicateIds = new HashSet<string>(StringComparer.Ordinal);

            foreach (var row in tantoRows)
            {
                int rowDayCode = GetDayCode(row.tnt_dayOfWeek);

                // 更新対象の曜日は重複チェックから除外する
                if (rowDayCode == excludeDayCode)
                    continue;

                string id1 = Convert.ToString(row.tnt_tanto1)?.Trim();
                string id2 = Convert.ToString(row.tnt_tanto2)?.Trim();

                foreach (string personId in personIds)
                {
                    if (personId == id1 || personId == id2)
                    {
                        duplicateIds.Add(personId);
                    }
                }
            }

            if (duplicateIds.Count == 0)
                return true;

            var people = MST.mst_person.SELECT_ALL()
                ?? new List<OBJ.mst_person>();

            var duplicateNames = duplicateIds.Select(id =>
            {
                var person = people.FirstOrDefault(x =>
                    string.Equals(
                        Convert.ToString(x.psn_ID)?.Trim(),
                        id,
                        StringComparison.Ordinal));

                string name = person == null
                    ? id
                    : Convert.ToString(person.psn_name);

                return name + "（" + id + "）";
            });

            string message =
                "以下の社員は今週の担当マスタに既に登録されています。\n\n"
                + string.Join("\n", duplicateNames)
                + "\n\nそれでも変更しますか？";

            return MessageBox.Show(
                message,
                "重複確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes;
        }

        private static bool IsSixDigitId(string value)
        {
            return !string.IsNullOrEmpty(value)
                && value.Length == 6
                && IsHalfWidthDigitsOnly(value);
        }

        private int GetDayCode(string text)
        {
            string value = (text ?? string.Empty).Trim();
            int idx = Array.IndexOf(DayNames, value);
            if (idx >= 0) return idx;

            if (int.TryParse(value, out int code) && code >= 0 && code <= 6)
                return code;

            return -1;
        }

        private string GetDayName(int code) =>
            (code >= 0 && code < DayNames.Length) ? DayNames[code] : "";

        private void LoadTantoGrid(string selectDayKey = null)
        {
            _isBindingGrid = true;
            try
            {
                var rows = (MST.mst_tanto.SELECT_ALL() ?? new List<OBJ.mst_tanto>())
                    .OrderBy(x => GetDayCode(x.tnt_dayOfWeek))
                    .ThenBy(x => x.tnt_dayOfWeek)
                    .Select(x => new
                    {
                        x.tnt_dayOfWeek,
                        x.tnt_youbi,
                        x.tnt_tanto1,
                        x.tnt_tanto2,
                        x.tnt_mp3,
                        x.tnt_biko
                    })
                    .ToList();

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = rows;

                dataGridView1.Columns["tnt_dayOfWeek"].HeaderText = "ID";
                dataGridView1.Columns["tnt_youbi"].HeaderText = "曜日";
                dataGridView1.Columns["tnt_tanto1"].HeaderText = "担当者1";
                dataGridView1.Columns["tnt_tanto2"].HeaderText = "担当者2";
                dataGridView1.Columns["tnt_mp3"].HeaderText = "音声ファイル";
                dataGridView1.Columns["tnt_biko"].HeaderText = "備考";

                if (!string.IsNullOrEmpty(selectDayKey))
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string rowDay = row.Cells["tnt_dayOfWeek"]?.Value?.ToString() ?? "";
                        if (string.Equals(rowDay, selectDayKey, StringComparison.Ordinal))
                        {
                            dataGridView1.CurrentCell = row.Cells["tnt_dayOfWeek"];
                            row.Selected = true;
                            ApplyRowToInputs(row);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("データ読み込みエラー：\n" + ex.Message);
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private void ApplyRowToInputs(DataGridViewRow r)
        {
            string dayRaw = r.Cells["tnt_dayOfWeek"]?.Value?.ToString() ?? "";
            int code = GetDayCode(dayRaw);
            _selectedOriginalDay = code >= 0 ? code.ToString() : dayRaw;

            if (code >= 0)
            {
                txtDay.Text = GetDayName(code);
            }

            string tanto1 = r.Cells["tnt_tanto1"]?.Value?.ToString() ?? "";
            string tanto2 = r.Cells["tnt_tanto2"]?.Value?.ToString() ?? "";

            // 空の値の場合は未選択にする
            if (!string.IsNullOrEmpty(tanto1) && IsPersonExists(tanto1))
                cb_tanto1.SelectedValue = tanto1;
            else
                cb_tanto1.SelectedIndex = -1;

            // 担当者2が空または存在しない場合は「---」を選択する
            if (!string.IsNullOrEmpty(tanto2) && IsPersonExists(tanto2))
                cb_tanto2.SelectedValue = tanto2;
            else
                cb_tanto2.SelectedIndex = 0;

            txt_biko.Text = r.Cells["tnt_biko"]?.Value?.ToString() ?? "";
        }

        private bool TryBuildTanto(out OBJ.mst_tanto data)
        {
            data = null;

            int dayCode = GetDayCode(txtDay.Text);
            if (dayCode < 0)
            {
                ShowWarning("曜日を選択してください。", "入力エラー");
                return false;
            }

            string tanto1 = cb_tanto1.SelectedValue;
            string tanto2 = cb_tanto2.SelectedValue;
            string biko = txt_biko.Text.Trim();

            // 担当者2で「---」（空値）が選択された場合はクリア（null）扱いとする
            if (string.IsNullOrWhiteSpace(tanto2) || tanto2 == Tanto2NoneText)
            {
                tanto2 = null;
            }

            // 選択後に社員マスタから削除されていないか、保存直前に再確認する
            if (!string.IsNullOrEmpty(tanto1) && !IsPersonExists(tanto1))
            {
                ShowWarning("担当者1に選択した社員は社員マスタに存在しません。再選択してください。",
                    "社員確認エラー");
                LoadTantoCombo();
                return false;
            }

            if (!string.IsNullOrEmpty(tanto2) && !IsPersonExists(tanto2))
            {
                ShowWarning("担当者2に選択した社員は社員マスタに存在しません。再選択してください。",
                    "社員確認エラー");
                LoadTantoCombo();
                return false;
            }

            data = new OBJ.mst_tanto
            {
                tnt_dayOfWeek = dayCode.ToString(),
                tnt_youbi = GetDayName(dayCode),
                tnt_tanto1 = string.IsNullOrEmpty(tanto1) ? null : tanto1,
                tnt_tanto2 = string.IsNullOrEmpty(tanto2) ? null : tanto2,
                tnt_mp3 = null,
                tnt_biko = string.IsNullOrEmpty(biko) ? null : biko
            };
            return true;
        }

        private void ShowWarning(string message, string title) =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void ShowError(string message) =>
            MessageBox.Show(message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private void FinishSave(string message, string title, string selectDayKey = null)
        {
            LoadTantoGrid(selectDayKey);
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (!TryBuildTanto(out var data))
                return;

            string oldDay = !string.IsNullOrEmpty(_selectedOriginalDay)
                ? _selectedOriginalDay
                : data.tnt_dayOfWeek;

            string newDay = data.tnt_dayOfWeek;

            bool isChangingDay = !string.Equals(
                oldDay,
                newDay,
                StringComparison.Ordinal);

            try
            {
                if (!MST.mst_tanto.ExistsById(oldDay))
                {
                    ShowWarning("該当するデータが見つかりません。", "エラー");
                    return;
                }

                // 変更先の曜日が既に登録されているか確認する
                if (isChangingDay && MST.mst_tanto.ExistsById(newDay))
                {
                    ShowWarning(
                        data.tnt_youbi + " はすでに登録されているため変更できません。",
                        "重複エラー");
                    return;
                }

                // 今週の他の曜日に同じ社員が登録されているか確認する
                if (!ConfirmWeeklyDuplicate(data, oldDay))
                    return;

                string confirmMsg = isChangingDay
                    ? GetDayName(GetDayCode(oldDay))
                        + " を " + data.tnt_youbi + " に変更して更新しますか？"
                    : data.tnt_youbi + " のデータを更新しますか？";

                if (MessageBox.Show(
                    confirmMsg,
                    "更新確認",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                int affected = isChangingDay
                    ? MST.mst_tanto.UpdateTantoWithDay(oldDay, data)
                    : MST.mst_tanto.UpdateTanto(data);

                if (affected <= 0)
                {
                    ShowWarning("更新に失敗しました。", "エラー");
                    return;
                }

                FinishSave(
                    "データを更新しました。",
                    "更新完了",
                    newDay);
            }
            catch (Exception ex)
            {
                ShowError("更新エラー：\n" + ex.Message);
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid) return;
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow r = dataGridView1.SelectedRows[0];
            if (r == null || r.IsNewRow) return;

            ApplyRowToInputs(r);
        }

        // 社員番号欄：制御キーと半角数字（0〜9）のみ許可する
        private void txt_tantoid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (e.KeyChar < '0' || e.KeyChar > '9')
            {
                e.Handled = true;
            }
        }

        // 社員番号欄：貼り付け等で混入した半角数字以外の文字を除去する
        private void txt_tantoid_TextChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid2 || _isSanitizingId2) return;

            string current = txt_tantoid.Text;
            string filtered = new string(current.Where(c => c >= '0' && c <= '9').ToArray());

            if (current != filtered)
            {
                _isSanitizingId2 = true;
                try
                {
                    int selStart = txt_tantoid.SelectionStart;
                    txt_tantoid.Text = filtered;
                    txt_tantoid.SelectionStart = Math.Min(selStart, filtered.Length);
                }
                finally
                {
                    _isSanitizingId2 = false;
                }
            }
        }

        // スコア欄：制御キーと半角数字（0〜9）のみ許可する
        private void txt_score_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (e.KeyChar < '0' || e.KeyChar > '9')
            {
                e.Handled = true;
            }
        }

        // スコア欄：貼り付け等で混入した半角数字以外の文字を除去する
        private void txt_score_TextChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid2 || _isSanitizingScore) return;

            string current = txt_score.Text;
            string filtered = new string(current.Where(c => c >= '0' && c <= '9').ToArray());

            if (current != filtered)
            {
                _isSanitizingScore = true;
                try
                {
                    int selStart = txt_score.SelectionStart;
                    txt_score.Text = filtered;
                    txt_score.SelectionStart = Math.Min(selStart, filtered.Length);
                }
                finally
                {
                    _isSanitizingScore = false;
                }
            }
        }

        private void LoadPersonGrid(string selectId = null)
        {
            _isBindingGrid2 = true;
            try
            {
                var rows = (MST.mst_person.SELECT_ALL() ?? new List<OBJ.mst_person>())
                    .OrderBy(x => x.psn_ID)
                    .Select(x => new
                    {
                        x.psn_ID,
                        x.psn_name,
                        x.psn_score,
                        x.psn_biko
                    })
                    .ToList();

                dataGridView2.AutoGenerateColumns = true;
                dataGridView2.DataSource = rows;

                if (dataGridView2.Columns.Contains("psn_ID"))
                    dataGridView2.Columns["psn_ID"].HeaderText = "社員番号";
                if (dataGridView2.Columns.Contains("psn_name"))
                    dataGridView2.Columns["psn_name"].HeaderText = "社員名";
                if (dataGridView2.Columns.Contains("psn_score"))
                    dataGridView2.Columns["psn_score"].HeaderText = "スコア";
                if (dataGridView2.Columns.Contains("psn_biko"))
                    dataGridView2.Columns["psn_biko"].HeaderText = "備考";

                if (!string.IsNullOrEmpty(selectId))
                {
                    foreach (DataGridViewRow row in dataGridView2.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string rowId = row.Cells[0].Value?.ToString() ?? "";
                        if (string.Equals(rowId, selectId, StringComparison.Ordinal))
                        {
                            dataGridView2.CurrentCell = row.Cells[0];
                            row.Selected = true;
                            _selectedOriginalId2 = rowId;
                            txt_tantoid.Text = rowId;
                            txt_tantomei.Text = row.Cells[1].Value?.ToString() ?? "";
                            txt_score.Text = row.Cells[2].Value?.ToString() ?? "";
                            txt_biko2.Text = row.Cells[3].Value?.ToString() ?? "";
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("データ読み込みエラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBindingGrid2 = false;
            }
        }

        private bool TryBuildPerson(
            out OBJ.mst_person data,
            string idOverride = null,
            bool requireSixDigitId = false)
        {
            data = null;

            // 更新時は画面の入力値ではなく、選択行の社員番号を使用する
            string id = string.IsNullOrEmpty(idOverride)
                ? txt_tantoid.Text.Trim()
                : idOverride.Trim();

            string name = txt_tantomei.Text.Trim();
            string scoreText = txt_score.Text.Trim();
            string biko = txt_biko2.Text.Trim();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("必須項目を入力してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // 社員名のバイト数チェック（DBの psn_name が varchar(10) のため Shift_JIS で10バイト以内）
            if (GetShiftJisByteCount(name) > MaxPersonNameBytes)
            {
                MessageBox.Show(
                    "社員名は全角5文字（半角10文字）以内で入力してください。",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txt_tantomei.Focus();
                return false;
            }

            if (!IsHalfWidthDigitsOnly(id))
            {
                MessageBox.Show("社員番号は半角数字のみで入力してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tantoid.Focus();
                return false;
            }

            if (requireSixDigitId && !IsSixDigitId(id))
            {
                MessageBox.Show("社員番号は半角数字6桁で入力してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tantoid.Focus();
                return false;
            }

            int score = 0;
            if (!string.IsNullOrEmpty(scoreText) && !int.TryParse(scoreText, out score))
            {
                MessageBox.Show("スコアは数値で入力してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            data = new OBJ.mst_person
            {
                psn_ID = id,
                psn_name = name,
                psn_score = score,
                psn_biko = string.IsNullOrEmpty(biko) ? null : biko
            };
            return true;
        }

        private void ClearInputs()
        {
            _selectedOriginalId2 = null;
            txt_tantoid.Text = "";
            txt_tantomei.Text = "";
            txt_score.Text = "";
            txt_biko2.Text = "";
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            string id = txt_tantoid.Text.Trim();

            // 空欄または半角数字以外の場合はエラーとする
            if (!IsHalfWidthDigitsOnly(id))
            {
                MessageBox.Show(
                    "社員番号は半角数字で入力してください。",
                    "入力エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txt_tantoid.Focus();
                return;
            }

            // 6桁未満の場合は先頭を0埋めして6桁にする（例: 9896 → 009896）
            if (id.Length < 6)
            {
                id = id.PadLeft(6, '0');
                txt_tantoid.Text = id;
            }

            // 必須項目・入力内容を確認する
            if (!TryBuildPerson(out var data, id, true))
                return;

            try
            {
                // 社員番号の重複チェック（0埋め後の6桁IDで確認する）
                if (MST.mst_person.ExistsById(data.psn_ID))
                {
                    MessageBox.Show(
                        "このIDはすでに登録されています。",
                        "重複エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // 社員マスタに登録
                if (MST.mst_person.InsertPerson(data) <= 0)
                {
                    MessageBox.Show(
                        "登録に失敗しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                LoadPersonGrid(data.psn_ID);
                LoadTantoCombo();

                MessageBox.Show(
                    "データを登録しました。",
                    "登録完了",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "登録エラー：\n" + ex.Message,
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            string id = !string.IsNullOrEmpty(_selectedOriginalId2)
                ? _selectedOriginalId2
                : txt_tantoid.Text.Trim();

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("削除するデータを選択してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("ID：" + id + " を削除しますか？", "削除確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (!MST.mst_person.ExistsById(id))
                {
                    MessageBox.Show("該当する社員が社員マスタに見つかりません。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (IsPersonUsedInTanto(id))
                {
                    MessageBox.Show(
                        "この社員は担当マスタで使用されているため削除できません。",
                        "削除エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                if (MST.mst_person.DeletePerson(id) <= 0)
                {
                    MessageBox.Show("該当するデータが見つかりません。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadPersonGrid();
                LoadTantoCombo();
                ClearInputs();
                MessageBox.Show("データを削除しました。", "削除完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("削除エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid2) return;

            var r = dataGridView2.CurrentRow;
            if (r == null || r.IsNewRow) return;

            string id = r.Cells["psn_ID"]?.Value?.ToString()?.Trim()
                ?? r.Cells[0].Value?.ToString()?.Trim()
                ?? "";
            _selectedOriginalId2 = id;

            txt_tantoid.Text = id;
            txt_tantomei.Text = r.Cells["psn_name"]?.Value?.ToString() ?? r.Cells[1].Value?.ToString() ?? "";
            txt_score.Text = r.Cells["psn_score"]?.Value?.ToString() ?? r.Cells[2].Value?.ToString() ?? "";
            txt_biko2.Text = r.Cells["psn_biko"]?.Value?.ToString() ?? r.Cells[3].Value?.ToString() ?? "";
        }

        private void btn_update2_Click(object sender, EventArgs e)
        {
            string originalId = (_selectedOriginalId2 ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(originalId))
            {
                MessageBox.Show("更新する社員を一覧から選択してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!MST.mst_person.ExistsById(originalId))
            {
                MessageBox.Show("選択した社員は社員マスタに存在しません。再読み込みしてください。",
                    "更新エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadPersonGrid();
                LoadTantoCombo();
                ClearInputs();
                return;
            }

            // 選択行の社員番号を固定し、名前・スコア・備考のみ更新する
            if (!TryBuildPerson(out var data, originalId, false))
                return;

            try
            {
                if (MessageBox.Show(
                    "ID：" + originalId + " の情報を更新しますか？",
                    "更新確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                int affected = MST.mst_person.UpdatePerson(data);
                if (affected <= 0)
                {
                    MessageBox.Show("更新に失敗しました。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadPersonGrid(originalId);
                LoadTantoCombo();

                MessageBox.Show("データを更新しました。", "更新完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("更新エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}