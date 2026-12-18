using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Kampus
{
    // One window for creating and editing any record. The fields come from a FieldSpec list.
    public class RecordEditor : Form
    {
        private readonly FieldSpec[] fields;
        private readonly Dictionary<string, Control> inputs = new Dictionary<string, Control>();

        public Dictionary<string, string> Values { get; private set; } = new Dictionary<string, string>();

        public RecordEditor(string title, FieldSpec[] fields, Dictionary<string, string> current)
        {
            this.fields = fields;

            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Theme.Surface;
            Font = Theme.BodyFont;

            int height = 150;
            foreach (FieldSpec field in fields)
            {
                height += field.Kind == FieldKind.Multiline ? 140 : 78;
            }
            ClientSize = new Size(540, Math.Min(680, height));

            Panel body = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Surface };
            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 72, BackColor = Theme.Background };

            int y = 16;
            foreach (FieldSpec field in fields)
            {
                body.Controls.Add(Ui.FieldLabel(field.Label + (field.Required ? " *" : ""), 24, y));
                Control input = CreateInput(field, current);
                input.Location = new Point(24, y + 24);
                body.Controls.Add(input);
                inputs[field.Key] = input;
                y += field.Kind == FieldKind.Multiline ? 140 : 78;
            }

            Button cancel = new Button
            {
                Text = "Cancel",
                Location = new Point(300, 16),
                Size = new Size(104, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Surface,
                ForeColor = Theme.TextMuted,
                DialogResult = DialogResult.Cancel
            };

            Guna2Button save = Ui.PrimaryButton("Save", 416, 14, 100);
            save.Click += (s, e) => Save();

            footer.Controls.Add(cancel);
            footer.Controls.Add(save);

            Controls.Add(body);
            Controls.Add(footer);
        }

        private static Control CreateInput(FieldSpec field, Dictionary<string, string> current)
        {
            string value = current != null && current.ContainsKey(field.Key) ? current[field.Key] : field.Default;

            switch (field.Kind)
            {
                case FieldKind.Choice:
                    ComboBox combo = new ComboBox
                    {
                        DropDownStyle = ComboBoxStyle.DropDownList,
                        Size = new Size(492, 30),
                        Font = Theme.BodyFont
                    };
                    combo.Items.AddRange(field.Options);
                    int index = Array.IndexOf(field.Options, value);
                    combo.SelectedIndex = index >= 0 ? index : (field.Options.Length > 0 ? 0 : -1);
                    return combo;

                case FieldKind.Date:
                    DateTimePicker picker = new DateTimePicker
                    {
                        Format = DateTimePickerFormat.Short,
                        Size = new Size(492, 30),
                        Font = Theme.BodyFont
                    };
                    DateTime date;
                    picker.Value = DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out date) ? date : DateTime.Today;
                    return picker;

                case FieldKind.Multiline:
                    return new TextBox
                    {
                        Multiline = true,
                        ScrollBars = ScrollBars.Vertical,
                        Size = new Size(492, 96),
                        Text = value,
                        Font = Theme.BodyFont
                    };

                default:
                    return new TextBox
                    {
                        Size = new Size(492, 28),
                        Text = value,
                        Font = Theme.BodyFont
                    };
            }
        }

        private void Save()
        {
            Dictionary<string, string> result = new Dictionary<string, string>();

            foreach (FieldSpec field in fields)
            {
                Control input = inputs[field.Key];
                string value = ReadValue(field, input);

                if (field.Required && value.Length == 0)
                {
                    MessageBox.Show(field.Label + " is required.", "Missing information",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    input.Focus();
                    return;
                }

                if (field.Kind == FieldKind.Time && value.Length > 0 && !FieldSpec.IsTime(value))
                {
                    MessageBox.Show(field.Label + " must look like 09:30.", "Check the time",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    input.Focus();
                    return;
                }

                result[field.Key] = value;
            }

            Values = result;
            DialogResult = DialogResult.OK;
        }

        private static string ReadValue(FieldSpec field, Control input)
        {
            switch (field.Kind)
            {
                case FieldKind.Choice:
                    ComboBox combo = input as ComboBox;
                    return combo != null && combo.SelectedItem != null ? combo.SelectedItem.ToString() : "";

                case FieldKind.Date:
                    return FieldSpec.FromDate(((DateTimePicker)input).Value);

                default:
                    return input.Text.Trim();
            }
        }
    }
}
