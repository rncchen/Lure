using Lure.Models;

namespace Lure.UI;

internal sealed class SettingsForm : Form
{
    private readonly HotkeyTextBox _cycleHotkeyBox = new();
    private readonly HotkeyTextBox _holdHotkeyBox = new();
    private readonly HotkeyTextBox _stopHotkeyBox = new();
    private readonly NumericUpDown _holdDuration = new();
    private readonly NumericUpDown _releaseDuration = new();
    private readonly CheckBox _holdRightClick = new();
    private readonly ComboBox _inputMode = new();

    public AppSettings? Result { get; private set; }

    public SettingsForm(AppSettings current)
    {
        Text = "Lure Settings";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(360, 460);
        Font = new Font("Segoe UI", 9F);

        var yPos = 15;

        // Hotkeys
        AddLabel("Hotkeys", 15, yPos, true);
        yPos += 30;

        AddLabel("Cycle:", 20, yPos);
        _cycleHotkeyBox.Location = new Point(120, yPos - 2);
        _cycleHotkeyBox.Size = new Size(200, 25);
        _cycleHotkeyBox.SetHotkey(current.CycleHotkey.Key, current.CycleHotkey.Modifiers);
        Controls.Add(_cycleHotkeyBox);
        yPos += 35;

        AddLabel("Hold:", 20, yPos);
        _holdHotkeyBox.Location = new Point(120, yPos - 2);
        _holdHotkeyBox.Size = new Size(200, 25);
        _holdHotkeyBox.SetHotkey(current.HoldHotkey.Key, current.HoldHotkey.Modifiers);
        Controls.Add(_holdHotkeyBox);
        yPos += 35;

        AddLabel("Stop:", 20, yPos);
        _stopHotkeyBox.Location = new Point(120, yPos - 2);
        _stopHotkeyBox.Size = new Size(200, 25);
        _stopHotkeyBox.SetHotkey(current.StopHotkey.Key, current.StopHotkey.Modifiers);
        Controls.Add(_stopHotkeyBox);
        yPos += 45;

        // Timing
        AddLabel("Timing", 15, yPos, true);
        yPos += 30;

        AddLabel("Hold (ms):", 20, yPos);
        _holdDuration.Location = new Point(160, yPos - 2);
        _holdDuration.Size = new Size(120, 25);
        _holdDuration.Minimum = 1;
        _holdDuration.Maximum = 10000;
        _holdDuration.Increment = 100;
        _holdDuration.Value = current.HoldDurationMs;
        Controls.Add(_holdDuration);
        yPos += 35;

        AddLabel("Release (ms):", 20, yPos);
        _releaseDuration.Location = new Point(160, yPos - 2);
        _releaseDuration.Size = new Size(120, 25);
        _releaseDuration.Minimum = 1;
        _releaseDuration.Maximum = 10000;
        _releaseDuration.Increment = 100;
        _releaseDuration.Value = current.ReleaseDurationMs;
        Controls.Add(_releaseDuration);
        yPos += 40;

        // Options
        AddLabel("Options", 15, yPos, true);
        yPos += 30;

        AddLabel("Input Mode:", 20, yPos);
        _inputMode.DropDownStyle = ComboBoxStyle.DropDownList;
        _inputMode.Location = new Point(120, yPos - 2);
        _inputMode.Size = new Size(200, 25);
        _inputMode.Items.AddRange(["Mouse Left Click", "Keyboard Space"]);
        _inputMode.SelectedIndex = current.Mode == InputMode.KeyboardSpace ? 1 : 0;
        Controls.Add(_inputMode);
        yPos += 35;

        _holdRightClick.Text = "Hold Right Click";
        _holdRightClick.AutoSize = true;
        _holdRightClick.Location = new Point(20, yPos);
        _holdRightClick.Checked = current.HoldRightClick;
        Controls.Add(_holdRightClick);
        yPos += 40;

        // Buttons
        var saveBtn = new Button { Text = "Save", Size = new Size(80, 30), Location = new Point(100, yPos) };
        saveBtn.Click += (_, _) =>
        {
            if (_cycleHotkeyBox.HotkeyKey == Keys.None ||
                _holdHotkeyBox.HotkeyKey == Keys.None ||
                _stopHotkeyBox.HotkeyKey == Keys.None)
            {
                MessageBox.Show("Please set all hotkeys.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Result = new AppSettings
            {
                CycleHotkey = new HotkeyBinding(_cycleHotkeyBox.HotkeyKey, _cycleHotkeyBox.HotkeyModifiers),
                HoldHotkey = new HotkeyBinding(_holdHotkeyBox.HotkeyKey, _holdHotkeyBox.HotkeyModifiers),
                StopHotkey = new HotkeyBinding(_stopHotkeyBox.HotkeyKey, _stopHotkeyBox.HotkeyModifiers),
                HoldDurationMs = (int)_holdDuration.Value,
                ReleaseDurationMs = (int)_releaseDuration.Value,
                HoldRightClick = _holdRightClick.Checked,
                Mode = _inputMode.SelectedIndex == 1 ? InputMode.KeyboardSpace : InputMode.MouseLeft
            };
            DialogResult = DialogResult.OK;
            Close();
        };
        Controls.Add(saveBtn);

        var cancelBtn = new Button { Text = "Cancel", Size = new Size(80, 30), Location = new Point(190, yPos) };
        cancelBtn.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        Controls.Add(cancelBtn);
    }

    private void AddLabel(string text, int x, int y, bool bold = false)
    {
        var label = new Label
        {
            Text = text,
            AutoSize = true,
            Location = new Point(x, y)
        };
        if (bold)
        {
            label.Font = new Font(Font, FontStyle.Bold);
        }
        Controls.Add(label);
    }
}
