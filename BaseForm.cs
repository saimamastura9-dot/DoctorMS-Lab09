using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace DoctorMS
{
    public class BaseForm : Form
    {
        protected FlowLayoutPanel bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        protected DataGridView grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        public BaseForm(string title)
        {
            Text = title; Size = new Size(900, 550); StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(grid); Controls.Add(bar);
        }
        protected T Add<T>(T c, string label = null) where T : Control
        {
            if (label != null) bar.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(8) });
            c.Width = 140; bar.Controls.Add(c); return c;
        }
        protected void Button(string text, Action action) => Add(new Button { Text = text, Height = 28 }).Click += (s, e) => Try(action);
        protected ComboBox Combo(string label, params string[] items)
        {
            var c = Add(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, label);
            c.Items.AddRange(items); if (items.Length > 0) c.SelectedIndex = 0; return c;
        }
        protected void Try(Action action)
        {
            try { action(); }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627) { MessageBox.Show("Already taken. Choose another."); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        protected int SelectedId() => grid.CurrentRow == null
            ? throw new InvalidOperationException("Select a row first.") : (int)grid.CurrentRow.Cells[0].Value;
    }
}
