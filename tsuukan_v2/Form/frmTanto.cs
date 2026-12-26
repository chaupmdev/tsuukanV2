using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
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

        private string _selectedOriginalDay = null;
        private bool _isBindingGrid = false;
        private bool _isSanitizingTanto = false;
        private string _selectedOriginalId2 = null;
        private bool _isBindingGrid2 = false;
        private bool _isSanitizingId2 = false;

        public frmTanto()
        {
            InitializeComponent();

            ConfigureHalfWidthDigitsOnly(txt_tanto1);
            ConfigureHalfWidthDigitsOnly(txt_tanto2);

            dataGridView1.DefaultCellStyle.Font = new Font("Yu Gothic UI", 12);
            dataGridView2.DefaultCellStyle.Font = new Font("Yu Gothic UI", 12);

            txt_tantoid.KeyPress += txt_tantoid_KeyPress;
            txt_tantoid.TextChanged += txt_tantoid_TextChanged;
            txt_tantoid.ImeMode = ImeMode.Disable;
        }

        private void frmtanto_Load(object sender, EventArgs e)
        {
            LoadTantoGrid();
            LoadPersonGrid();
        }

        private void ConfigureHalfWidthDigitsOnly(TextBox tb)
        {
            if (tb == null) return;
            tb.ImeMode = ImeMode.Disable;
            tb.KeyPress += HalfWidthDigits_KeyPress;
            tb.TextChanged += HalfWidthDigits_TextChanged;
        }

        private static bool IsHalfWidthDigitsOnly(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            return value.All(c => c >= '0' && c <= '9');
        }

        private void HalfWidthDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (e.KeyChar < '0' || e.KeyChar > '9')
            {
                e.Handled = true;
            }
        }

        private void HalfWidthDigits_TextChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid || _isSanitizingTanto) return;

            var tb = sender as TextBox;
            if (tb == null) return;

            string current = tb.Text;
            string filtered = new string(current.Where(c => c >= '0' && c <= '9').ToArray());

            if (current != filtered)
            {
                _isSanitizingTanto = true;
                try
                {
                    int selStart = tb.SelectionStart;
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(selStart, filtered.Length);
                }
                finally
                {
                    _isSanitizingTanto = false;
                }
            }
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

            txt_tanto1.Text = r.Cells["tnt_tanto1"]?.Value?.ToString() ?? "";
            txt_tanto2.Text = r.Cells["tnt_tanto2"]?.Value?.ToString() ?? "";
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

            string tanto1 = txt_tanto1.Text.Trim();
            string tanto2 = txt_tanto2.Text.Trim();
            string biko = txt_biko.Text.Trim();

            if (!string.IsNullOrEmpty(tanto1) && !IsHalfWidthDigitsOnly(tanto1))
            {
                ShowWarning("担当者1は半角数字のみで入力してください（全角数字・文字不可）。", "入力エラー");
                txt_tanto1.Focus();
                return false;
            }

            if (!string.IsNullOrEmpty(tanto2) && !IsHalfWidthDigitsOnly(tanto2))
            {
                ShowWarning("担当者2は半角数字のみで入力してください（全角数字・文字不可）。", "入力エラー");
                txt_tanto2.Focus();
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
            if (!TryBuildTanto(out var data)) return;

            string oldDay = !string.IsNullOrEmpty(_selectedOriginalDay)
                ? _selectedOriginalDay
                : data.tnt_dayOfWeek;
            string newDay = data.tnt_dayOfWeek;
            bool isChangingDay = !string.Equals(oldDay, newDay, StringComparison.Ordinal);

            try
            {
                if (!MST.mst_tanto.ExistsById(oldDay))
                {
                    ShowWarning("該当するデータが見つかりません。", "エラー");
                    return;
                }

                if (isChangingDay && MST.mst_tanto.ExistsById(newDay))
                {
                    ShowWarning(data.tnt_youbi + " はすでに登録されているため変更できません。", "重複エラー");
                    return;
                }

                string confirmMsg = isChangingDay
                    ? GetDayName(GetDayCode(oldDay)) + " を " + data.tnt_youbi + " に変更して更新しますか？"
                    : data.tnt_youbi + " のデータを更新しますか？";

                if (MessageBox.Show(confirmMsg, "更新確認",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                int affected = isChangingDay
                    ? MST.mst_tanto.UpdateTantoWithDay(oldDay, data)
                    : MST.mst_tanto.UpdateTanto(data);

                if (affected <= 0)
                {
                    ShowWarning("更新に失敗しました。", "エラー");
                    return;
                }

                FinishSave("データを更新しました。", "更新完了", newDay);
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

        private void txt_tantoid_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Cho phép phím điều khiển (Backspace, Ctrl+C/V/X...)
            if (char.IsControl(e.KeyChar)) return;

            // Chỉ cho phép số half-width ('0'..'9'), chặn chữ và số full-width (０-９)
            if (e.KeyChar < '0' || e.KeyChar > '9')
            {
                e.Handled = true;
            }
        }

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
        private bool TryBuildPerson(out OBJ.mst_person data)
        {
            data = null;

            string id = txt_tantoid.Text.Trim();
            string name = txt_tantomei.Text.Trim();
            string scoreText = txt_score.Text.Trim();
            string biko = txt_biko2.Text.Trim();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("必須項目を入力してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsHalfWidthDigitsOnly(id))
            {
                MessageBox.Show("IDは半角数字のみで入力してください（全角数字・文字不可）。", "入力エラー",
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
            if (!TryBuildPerson(out var data)) return;

            try
            {
                if (MST.mst_person.ExistsById(data.psn_ID))
                {
                    MessageBox.Show("このIDはすでに登録されています。", "重複エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MST.mst_person.InsertPerson(data) <= 0)
                {
                    MessageBox.Show("登録に失敗しました。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadPersonGrid(data.psn_ID);
                MessageBox.Show("データを登録しました。", "登録完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("登録エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                if (!MST.mst_person.ExistsById(id) || MST.mst_person.DeletePerson(id) <= 0)
                {
                    MessageBox.Show("該当するデータが見つかりません。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadPersonGrid();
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

            string id = r.Cells[0].Value?.ToString() ?? "";
            _selectedOriginalId2 = id;

            txt_tantoid.Text = id;
            txt_tantomei.Text = r.Cells[1].Value?.ToString() ?? "";
            txt_score.Text = r.Cells[2].Value?.ToString() ?? "";
            txt_biko2.Text = r.Cells[3].Value?.ToString() ?? "";
        }

        private void btn_update2_Click(object sender, EventArgs e)
        {
            if (!TryBuildPerson(out var data)) return;

            string oldId = !string.IsNullOrEmpty(_selectedOriginalId2)
                ? _selectedOriginalId2
                : data.psn_ID;
            string newId = data.psn_ID;
            bool isChangingId = !string.Equals(oldId, newId, StringComparison.Ordinal);

            try
            {
                if (!MST.mst_person.ExistsById(oldId))
                {
                    MessageBox.Show("該当するデータが見つかりません。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (isChangingId && MST.mst_person.ExistsById(newId))
                {
                    MessageBox.Show("ID：" + newId + " はすでに登録されているため変更できません。", "重複エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string confirmMsg = isChangingId
                    ? "ID：" + oldId + " を " + newId + " に変更して更新しますか？"
                    : "ID：" + newId + " のデータを更新しますか？";

                if (MessageBox.Show(confirmMsg, "更新確認",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                int affected = isChangingId
                    ? MST.mst_person.UpdatePersonWithId(oldId, data)
                    : MST.mst_person.UpdatePerson(data);

                if (affected <= 0)
                {
                    MessageBox.Show("更新に失敗しました。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("更新エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}