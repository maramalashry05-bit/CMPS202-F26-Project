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

        // Same as above, and tells the user if the list could not be loaded
        // (an empty result with no error, like a flight with no crew, stays silent).
        public static void ShowTable(Controller controller, DataGridView grid, DataTable dt, params string[] hiddenColumns)
        {
            ShowTable(grid, dt, hiddenColumns);
            ReportLoadError(controller, dt);
        }

        public static void FillCombo(Controller controller, ComboBox combo, DataTable dt, string displayColumn, string valueColumn)
        {
            FillCombo(combo, dt, displayColumn, valueColumn);
            ReportLoadError(controller, dt);
        }

        static string lastLoadError = "";
        static DateTime lastLoadErrorAt = DateTime.MinValue;

        // Shows one message when a query that fills a list failed. The same error from the
        // other lists on the same screen, a moment later, is not shown again.
        public static void ReportLoadError(Controller controller, DataTable dt)
        {
            if (dt != null || controller.LastError == "")
                return;
            if (controller.LastError == lastLoadError && (DateTime.Now - lastLoadErrorAt).TotalSeconds < 3)
                return;
            lastLoadError = controller.LastError;
            lastLoadErrorAt = DateTime.Now;
            MessageBox.Show("The list could not be loaded from the database:\n" + controller.LastError
                            + "\n\nCheck that SQL Server is running, then try again.", "SQL Airlines",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
