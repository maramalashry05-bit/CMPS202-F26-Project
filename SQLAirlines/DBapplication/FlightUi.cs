using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DBapplication
{
    // Member B: small helpers shared by the flight screens.
    static class FlightUi
    {
        // Shows a table in a grid and hides the ID columns the user should not see.
        public static void ShowTable(DataGridView grid, DataTable dt, params string[] hiddenColumns)
        {
            grid.DataSource = dt;
            if (dt == null)
                return;
            foreach (string column in hiddenColumns)
                if (grid.Columns.Contains(column))
                    grid.Columns[column].Visible = false;
        }

        // Fills a ComboBox: the user sees names, the code reads the ID from SelectedValue.
        // A copy is bound so the ComboBox never moves the selection of a grid showing the same table.
        public static void FillCombo(ComboBox combo, DataTable dt, string displayColumn, string valueColumn)
        {
            combo.DataSource = null;
            combo.Items.Clear();
            if (dt == null)
                return;
            combo.DisplayMember = displayColumn;
            combo.ValueMember = valueColumn;
            combo.DataSource = dt.Copy();
        }

        // The data row behind the grid's current row, or null.
        public static DataRow SelectedRow(DataGridView grid)
        {
            // Before the form is on screen the grid may have rows but no current row yet:
            // then the first row counts as selected, which is the row the user sees highlighted.
            DataGridViewRow current = grid.CurrentRow;
            if (current == null && grid.Rows.Count > 0)
                current = grid.Rows[0];
            if (current == null)
                return null;
            DataRowView view = current.DataBoundItem as DataRowView;
            if (view == null)
                return null;
            return view.Row;
        }

        // Selects the row whose (possibly hidden) column has this value, after a reload.
        public static void SelectRow(DataGridView grid, string column, object value)
        {
            if (value == null || !grid.Columns.Contains(column))
                return;
            DataGridViewColumn firstVisible = grid.Columns.GetFirstColumn(DataGridViewElementStates.Visible);
            if (firstVisible == null)
                return;
            foreach (DataGridViewRow row in grid.Rows)
            {
                object cell = row.Cells[column].Value;
                if (cell != null && cell.ToString() == value.ToString())
                {
                    grid.CurrentCell = row.Cells[firstVisible.Index];
                    return;
                }
            }
        }

        public static void ShowError(Controller controller, string what)
        {
            string message = controller.LastError;
            // SQL Server's own wording for a duplicate key is hard to read
            if (message.Contains("UNIQUE KEY") || message.Contains("PRIMARY KEY") || message.Contains("duplicate key"))
                message = "One with this name, code or number already exists.";
            MessageBox.Show(what + " failed:\n" + message, "SQL Airlines",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirm(string question)
        {
            return MessageBox.Show(question, "SQL Airlines", MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
