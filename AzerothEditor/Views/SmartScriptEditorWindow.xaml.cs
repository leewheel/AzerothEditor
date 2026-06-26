using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AzerothEditor.Services;
using AzerothEditor.SmartScript;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript.Models;
using MySql.Data.MySqlClient;

namespace AzerothEditor.Views
{
    public partial class SmartScriptEditorWindow : Window
    {
        private SmartScriptModel? _script;
        private SmartEvent? _selectedEvent;
        private SmartAction? _selectedAction;
        private int _nextEventId = 0;
        private string _creatureNameEn = "";
        private string _creatureNameCn = "";
        private bool _isMaximized = false;

        public SmartScriptEditorWindow()
        {
            InitializeComponent();
            SmartDataManager.Instance.Load();
            KeyDown += SmartScriptEditorWindow_KeyDown;
            _ = LoadGameDataAsync();
        }

        private async System.Threading.Tasks.Task LoadGameDataAsync()
        {
            if (!GameDataService.Instance.IsSpellsLoaded)
            {
                await GameDataService.Instance.LoadSpellsAsync();
            }
        }

        public SmartScriptEditorWindow(int entryOrGuid, int sourceType) : this()
        {
            txtEntryOrGuid.Text = entryOrGuid.ToString();
            foreach (ComboBoxItem item in cboSourceType.Items)
                if (item.Tag is int t && t == sourceType) { cboSourceType.SelectedItem = item; break; }
            LoadScriptAsync().ConfigureAwait(false);
        }

        private void SmartScriptEditorWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete) BtnDelete_Click(sender, e);
            if (e.Key == Key.N && Keyboard.Modifiers == ModifierKeys.Control) BtnNewAction_Click(sender, e);
            if (e.Key == Key.F12 && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
            {
                var debugWindow = new SpellDebugWindow { Owner = this };
                debugWindow.ShowDialog();
            }
        }

        private async void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEntryOrGuid.Text))
            {
                await ShowCreaturePickerAsync();
                return;
            }
            if (!int.TryParse(txtEntryOrGuid.Text, out var entry)) { MessageBox.Show("请输入有效的 EntryOrGuid"); return; }
            await LoadScriptAsync();
        }

        private async System.Threading.Tasks.Task ShowCreaturePickerAsync()
        {
            var picker = new SaiCreaturePickerWindow();
            if (picker.ShowDialog() == true && picker.SelectedEntry > 0)
            {
                txtEntryOrGuid.Text = picker.SelectedEntry.ToString();
                await LoadScriptAsync();
            }
        }

        private async System.Threading.Tasks.Task LoadScriptAsync()
        {
            try
            {
                var entry = int.Parse(txtEntryOrGuid.Text);
                var sourceType = (cboSourceType.SelectedItem as ComboBoxItem)?.Tag as int? ?? 0;
                _script = new SmartScriptModel { EntryOrGuid = entry, SourceType = sourceType };
                
                tvScript.ItemsSource = _script.Events;
                lbScript.ItemsSource = _script.Events;

                await LoadCreatureNameAsync(entry, sourceType);
                
                if (sourceType == 0 && entry > 0)
                {
                    await GameDataService.Instance.LoadCreatureTextsAsync((uint)entry);
                    await GameDataService.Instance.LoadBroadcastTextsForCreatureAsync((uint)entry);
                }

                var dt = await DatabaseService.ExecuteQueryAsync(
                    "SELECT * FROM smart_scripts WHERE entryorguid = @e AND source_type = @s ORDER BY id, link",
                    new[] { new MySqlParameter("@e", entry), new MySqlParameter("@s", sourceType) });

                SmartEvent? currentEvent = null;
                foreach (DataRow r in dt.Rows)
                {
                    var lineId = GetInt(r, "id");
                    var link = GetInt(r, "link");
                    var eventTypeId = GetInt(r, "event_type");
                    if (currentEvent == null || currentEvent.LineId != lineId)
                    {
                        currentEvent = new SmartEvent(eventTypeId)
                        {
                            LineId = lineId,
                            Chance = GetInt(r, "event_chance"),
                            Phases = GetInt(r, "event_phase_mask"),
                            Flags = GetInt(r, "event_flags")
                        };
                        currentEvent.SetParameter(0, GetInt(r, "event_param1"));
                        currentEvent.SetParameter(1, GetInt(r, "event_param2"));
                        currentEvent.SetParameter(2, GetInt(r, "event_param3"));
                        currentEvent.SetParameter(3, GetInt(r, "event_param4"));
                        currentEvent.SetParameter(4, GetInt(r, "event_param5"));
                        currentEvent.SetParameter(5, GetInt(r, "event_param6"));
                        _script.AddEvent(currentEvent);
                        _nextEventId = Math.Max(_nextEventId, lineId + 1);
                    }

                    var target = new SmartTarget(GetInt(r, "target_type"));
                    target.SetParameter(0, GetInt(r, "target_param1"));
                    target.SetParameter(1, GetInt(r, "target_param2"));
                    target.SetParameter(2, GetInt(r, "target_param3"));
                    target.SetParameter(3, GetInt(r, "target_param4"));
                    target.X = GetFloat(r, "target_x");
                    target.Y = GetFloat(r, "target_y");
                    target.Z = GetFloat(r, "target_z");
                    target.O = GetFloat(r, "target_o");

                    var source = new SmartSource(0);
                    var action = new SmartAction(GetInt(r, "action_type"), source, target)
                    {
                        Parent = currentEvent,
                        Comment = GetString(r, "comment")
                    };
                    action.SetParameter(0, GetInt(r, "action_param1"));
                    action.SetParameter(1, GetInt(r, "action_param2"));
                    action.SetParameter(2, GetInt(r, "action_param3"));
                    action.SetParameter(3, GetInt(r, "action_param4"));
                    action.SetParameter(4, GetInt(r, "action_param5"));
                    action.SetParameter(5, GetInt(r, "action_param6"));
                    action.SetParameter(6, link);
                    currentEvent.Actions.Add(action);
                }

                UpdateScriptName();
                UpdateSqlPreview();
            }
            catch (Exception ex) { MessageBox.Show($"加载失败: {ex.Message}"); }
        }

        private async System.Threading.Tasks.Task LoadCreatureNameAsync(int entry, int sourceType)
        {
            _creatureNameEn = "";
            _creatureNameCn = "";
            if (sourceType != 0 || entry <= 0) return;
            try
            {
                var sql = @"SELECT ct.name AS name_en, COALESCE(ctl.Name, '') AS name_cn 
                            FROM creature_template ct 
                            LEFT JOIN creature_template_locale ctl ON ctl.entry = ct.entry AND ctl.Locale = 'zhCN' 
                            WHERE ct.entry = @e";
                var dt = await DatabaseService.ExecuteQueryAsync(sql, new[] { new MySqlParameter("@e", entry) });
                if (dt.Rows.Count > 0)
                {
                    _creatureNameEn = dt.Rows[0]["name_en"]?.ToString() ?? "";
                    _creatureNameCn = dt.Rows[0]["name_cn"]?.ToString() ?? "";
                }
            }
            catch { }
        }

        private void UpdateScriptName()
        {
            if (_script == null) return;
            var sb = new StringBuilder();
            sb.Append($"[{_script.EntryOrGuid}] ");
            var sourceTypeCn = SmartDataManager.Instance.GetSourceTypeCnName(_script.SourceType);
            sb.Append(sourceTypeCn);
            if (!string.IsNullOrEmpty(_creatureNameCn) || !string.IsNullOrEmpty(_creatureNameEn))
            {
                sb.Append(" - ");
                if (!string.IsNullOrEmpty(_creatureNameCn))
                    sb.Append(_creatureNameCn);
                if (!string.IsNullOrEmpty(_creatureNameEn))
                {
                    if (!string.IsNullOrEmpty(_creatureNameCn))
                        sb.Append($" ({_creatureNameEn})");
                    else
                        sb.Append(_creatureNameEn);
                }
            }
            txtScriptName.Text = sb.ToString();
        }

        private void UpdateSqlPreview()
        {
            if (_script == null || _script.Events.Count == 0)
            {
                txtSqlPreview.Text = "-- 无数据";
                return;
            }
            var sb = new StringBuilder();
            sb.AppendLine($"-- SAI Script for Entry: {_script.EntryOrGuid}, SourceType: {_script.SourceType}");
            if (!string.IsNullOrEmpty(_creatureNameCn) || !string.IsNullOrEmpty(_creatureNameEn))
            {
                sb.Append("-- Creature: ");
                if (!string.IsNullOrEmpty(_creatureNameCn)) sb.Append(_creatureNameCn);
                if (!string.IsNullOrEmpty(_creatureNameEn))
                {
                    if (!string.IsNullOrEmpty(_creatureNameCn)) sb.Append($" ({_creatureNameEn})");
                    else sb.Append(_creatureNameEn);
                }
                sb.AppendLine();
            }
            sb.AppendLine();
            sb.AppendLine($"DELETE FROM smart_scripts WHERE entryorguid = {_script.EntryOrGuid} AND source_type = {_script.SourceType};");
            sb.AppendLine();
            foreach (var ev in _script.Events)
            {
                foreach (var action in ev.Actions)
                {
                    sb.AppendLine($"INSERT INTO smart_scripts (entryorguid,source_type,id,link,event_type,event_phase_mask,event_chance,event_flags,event_param1,event_param2,event_param3,event_param4,event_param5,event_param6,action_type,action_param1,action_param2,action_param3,action_param4,action_param5,action_param6,target_type,target_param1,target_param2,target_param3,target_param4,target_x,target_y,target_z,target_o,comment) VALUES");
                    sb.AppendLine($"({_script.EntryOrGuid},{_script.SourceType},{ev.LineId},{action.GetParameter(6)},{ev.EventTypeId},{ev.Phases},{ev.Chance},{ev.Flags},{ev.GetParameter(0)},{ev.GetParameter(1)},{ev.GetParameter(2)},{ev.GetParameter(3)},{ev.GetParameter(4)},{ev.GetParameter(5)},{action.Id},{action.GetParameter(0)},{action.GetParameter(1)},{action.GetParameter(2)},{action.GetParameter(3)},{action.GetParameter(4)},{action.GetParameter(5)},{action.Target.Id},{action.Target.GetParameter(0)},{action.Target.GetParameter(1)},{action.Target.GetParameter(2)},{action.Target.GetParameter(3)},{action.Target.X},{action.Target.Y},{action.Target.Z},{action.Target.O},'{action.Comment.Replace("'", "''")}');");
                }
            }
            txtSqlPreview.Text = sb.ToString();
        }

        private void Event_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is SmartEvent ev)
            {
                _selectedEvent = ev;
                _selectedAction = null;
                if (e.ClickCount == 2) OpenEventEditor(ev);
            }
        }

        private void Action_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.Tag is SmartAction action)
            {
                _selectedAction = action;
                _selectedEvent = action.Parent;
                if (e.ClickCount == 2) OpenActionEditor(action);
            }
        }

        private void tvScript_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is SmartEvent ev) { _selectedEvent = ev; _selectedAction = null; }
            else if (e.NewValue is SmartAction action) { _selectedAction = action; _selectedEvent = action.Parent; }
        }

        private void BtnNewEvent_Click(object sender, RoutedEventArgs e)
        {
            if (_script == null) { MessageBox.Show("请先加载或创建脚本"); return; }
            var dlg = new SmartEventEditorDialog();
            if (dlg.ShowDialog() == true && dlg.SelectedEventId >= 0)
            {
                var ev = new SmartEvent(dlg.SelectedEventId) { Id = _nextEventId++, Chance = 100 };
                _script.AddEvent(ev);
                UpdateSqlPreview();
            }
        }

        private void BtnNewAction_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEvent == null) { MessageBox.Show("请先选择一个事件"); return; }
            var dlg = new SmartActionEditorDialog();
            if (dlg.ShowDialog() == true && dlg.SelectedActionId >= 0)
            {
                var target = new SmartTarget(dlg.SelectedTargetId);
                var source = new SmartSource(0);
                var action = new SmartAction(dlg.SelectedActionId, source, target) { Parent = _selectedEvent };
                _selectedEvent.Actions.Add(action);
                UpdateSqlPreview();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedAction != null && _selectedEvent != null)
            {
                _selectedEvent.Actions.Remove(_selectedAction);
                _selectedAction = null;
                UpdateSqlPreview();
            }
            else if (_selectedEvent != null && _script != null)
            {
                _script.RemoveEvent(_selectedEvent);
                _selectedEvent = null;
                UpdateSqlPreview();
            }
        }

        private void OpenEventEditor(SmartEvent ev)
        {
            var dlg = new SmartEventEditorDialog(ev);
            if (dlg.ShowDialog() == true)
            {
                ev.Chance = dlg.Chance;
                ev.Phases = dlg.Phases;
                ev.Flags = dlg.Flags;
                for (int i = 0; i < 6 && i < dlg.Parameters.Count; i++)
                    ev.SetParameter(i, dlg.Parameters[i]);
                UpdateSqlPreview();
            }
        }

        private void OpenActionEditor(SmartAction action)
        {
            var dlg = new SmartActionEditorDialog(action);
            if (dlg.ShowDialog() == true)
            {
                action.Comment = dlg.Comment;
                for (int i = 0; i < dlg.Parameters.Count && i < action.ParametersCount; i++)
                    action.SetParameter(i, dlg.Parameters[i]);
                action.Target.Id = dlg.SelectedTargetId;
                for (int i = 0; i < dlg.TargetParameters.Count && i < action.Target.ParametersCount; i++)
                    action.Target.SetParameter(i, dlg.TargetParameters[i]);
                action.Target.X = dlg.TargetX;
                action.Target.Y = dlg.TargetY;
                action.Target.Z = dlg.TargetZ;
                action.Target.O = dlg.TargetO;
                UpdateSqlPreview();
            }
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_script == null) return;
            try
            {
                await DatabaseService.ExecuteNonQueryAsync(
                    "DELETE FROM smart_scripts WHERE entryorguid = @e AND source_type = @s",
                    new[] { new MySqlParameter("@e", _script.EntryOrGuid), new MySqlParameter("@s", _script.SourceType) });

                foreach (var ev in _script.Events)
                {
                    foreach (var action in ev.Actions)
                    {
                        var sql = @"INSERT INTO smart_scripts (entryorguid,source_type,id,link,event_type,event_phase_mask,event_chance,event_flags,event_param1,event_param2,event_param3,event_param4,event_param5,event_param6,action_type,action_param1,action_param2,action_param3,action_param4,action_param5,action_param6,target_type,target_param1,target_param2,target_param3,target_param4,target_x,target_y,target_z,target_o,comment) VALUES (@entryorguid,@source_type,@id,@link,@event_type,@event_phase_mask,@event_chance,@event_flags,@event_param1,@event_param2,@event_param3,@event_param4,@event_param5,@event_param6,@action_type,@action_param1,@action_param2,@action_param3,@action_param4,@action_param5,@action_param6,@target_type,@target_param1,@target_param2,@target_param3,@target_param4,@target_x,@target_y,@target_z,@target_o,@comment)";
                        await DatabaseService.ExecuteNonQueryAsync(sql, BuildParameters(_script, ev, action));
                    }
                }
                MessageBox.Show("保存成功！");
            }
            catch (Exception ex) { MessageBox.Show($"保存失败: {ex.Message}"); }
        }

        private MySqlParameter[] BuildParameters(SmartScriptModel script, SmartEvent ev, SmartAction action) => new[]
        {
            new MySqlParameter("@entryorguid", script.EntryOrGuid), new MySqlParameter("@source_type", script.SourceType),
            new MySqlParameter("@id", ev.LineId), new MySqlParameter("@link", action.GetParameter(6)),
            new MySqlParameter("@event_type", ev.EventTypeId), new MySqlParameter("@event_phase_mask", ev.Phases),
            new MySqlParameter("@event_chance", ev.Chance), new MySqlParameter("@event_flags", ev.Flags),
            new MySqlParameter("@event_param1", ev.GetParameter(0)), new MySqlParameter("@event_param2", ev.GetParameter(1)),
            new MySqlParameter("@event_param3", ev.GetParameter(2)), new MySqlParameter("@event_param4", ev.GetParameter(3)),
            new MySqlParameter("@event_param5", ev.GetParameter(4)), new MySqlParameter("@event_param6", ev.GetParameter(5)),
            new MySqlParameter("@action_type", action.Id), new MySqlParameter("@action_param1", action.GetParameter(0)),
            new MySqlParameter("@action_param2", action.GetParameter(1)), new MySqlParameter("@action_param3", action.GetParameter(2)),
            new MySqlParameter("@action_param4", action.GetParameter(3)), new MySqlParameter("@action_param5", action.GetParameter(4)),
            new MySqlParameter("@action_param6", action.GetParameter(5)),
            new MySqlParameter("@target_type", action.Target.Id), new MySqlParameter("@target_param1", action.Target.GetParameter(0)),
            new MySqlParameter("@target_param2", action.Target.GetParameter(1)), new MySqlParameter("@target_param3", action.Target.GetParameter(2)),
            new MySqlParameter("@target_param4", action.Target.GetParameter(3)),
            new MySqlParameter("@target_x", action.Target.X), new MySqlParameter("@target_y", action.Target.Y),
            new MySqlParameter("@target_z", action.Target.Z), new MySqlParameter("@target_o", action.Target.O),
            new MySqlParameter("@comment", action.Comment)
        };

        private void BtnGenerateSql_Click(object sender, RoutedEventArgs e)
        {
            if (_script == null) return;
            var sb = new StringBuilder();
            sb.AppendLine($"DELETE FROM smart_scripts WHERE entryorguid = {_script.EntryOrGuid} AND source_type = {_script.SourceType};");
            foreach (var ev in _script.Events)
            {
                foreach (var action in ev.Actions)
                {
                    sb.AppendLine($"INSERT INTO smart_scripts (entryorguid,source_type,id,link,event_type,event_phase_mask,event_chance,event_flags,event_param1,event_param2,event_param3,event_param4,event_param5,event_param6,action_type,action_param1,action_param2,action_param3,action_param4,action_param5,action_param6,target_type,target_param1,target_param2,target_param3,target_param4,target_x,target_y,target_z,target_o,comment) VALUES");
                    sb.AppendLine($"({_script.EntryOrGuid},{_script.SourceType},{ev.LineId},{action.GetParameter(6)},{ev.EventTypeId},{ev.Phases},{ev.Chance},{ev.Flags},{ev.GetParameter(0)},{ev.GetParameter(1)},{ev.GetParameter(2)},{ev.GetParameter(3)},{ev.GetParameter(4)},{ev.GetParameter(5)},{action.Id},{action.GetParameter(0)},{action.GetParameter(1)},{action.GetParameter(2)},{action.GetParameter(3)},{action.GetParameter(4)},{action.GetParameter(5)},{action.Target.Id},{action.Target.GetParameter(0)},{action.Target.GetParameter(1)},{action.Target.GetParameter(2)},{action.Target.GetParameter(3)},{action.Target.X},{action.Target.Y},{action.Target.Z},{action.Target.O},'{action.Comment.Replace("'", "''")}');");
                }
            }
            if (Owner is MainWindow mw) mw.MainContent.Content = new SqlEditorControl(sb.ToString());
            Close();
        }

        private int GetInt(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToInt32(r[c]) : 0;
        private float GetFloat(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToSingle(r[c]) : 0;
        private string GetString(DataRow r, string c) => r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? r[c].ToString() ?? "" : "";

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                BtnMaximize_Click(sender, e);
            }
            else
            {
                DragMove();
            }
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (_isMaximized)
            {
                WindowState = WindowState.Normal;
                btnMaximize.Content = "☐";
                _isMaximized = false;
            }
            else
            {
                WindowState = WindowState.Maximized;
                btnMaximize.Content = "❐";
                _isMaximized = true;
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            var helpWindow = new SaiHelpWindow();
            helpWindow.Owner = this;
            helpWindow.ShowDialog();
        }
    }
}
