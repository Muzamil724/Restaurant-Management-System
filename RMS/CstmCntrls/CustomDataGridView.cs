using System;
using System.Drawing;
using System.Windows.Forms;

namespace RMS
{
    public class DataGridViewRow : System.Windows.Forms.DataGridView
    {
        private Color headerBackgroundColor = Color.LightBlue;
        private Color headerTextColor = Color.Black;
        private Color rowBackgroundColor = Color.White;
        private Color rowHoverColor = Color.LightGray;
        private Color selectedRowColor = Color.LightBlue;

        public Color HeaderBackgroundColor
        {
            get => headerBackgroundColor;
            set { headerBackgroundColor = value; Invalidate(); }
        }

        public Color HeaderTextColor
        {
            get => headerTextColor;
            set { headerTextColor = value; Invalidate(); }
        }

        public Color RowBackgroundColor
        {
            get => rowBackgroundColor;
            set { rowBackgroundColor = value; Invalidate(); }
        }

        public Color RowHoverColor
        {
            get => rowHoverColor;
            set { rowHoverColor = value; Invalidate(); }
        }

        public Color SelectedRowColor
        {
            get => selectedRowColor;
            set { selectedRowColor = value; Invalidate(); }
        }


        public DataGridViewRow()
        {
            this.CellMouseEnter += CustomDataGridView_CellMouseEnter;
            this.CellMouseLeave += CustomDataGridView_CellMouseLeave;
            this.RowPrePaint += CustomDataGridView_RowPrePaint;

            // Default styling
            this.ColumnHeadersDefaultCellStyle.BackColor = headerBackgroundColor;
            this.ColumnHeadersDefaultCellStyle.ForeColor = headerTextColor;
            this.RowHeadersVisible = false; // Hides the row headers for a cleaner look
            this.BorderStyle = BorderStyle.FixedSingle; // Ensure visible border
            this.ScrollBars = ScrollBars.Both; // Enable both scrollbars
        }

        private void CustomDataGridView_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                this.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowHoverColor; // Set hover color
            }
        }

        private void CustomDataGridView_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !this.Rows[e.RowIndex].Selected)
            {
                this.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowBackgroundColor; // Reset color
            }
        }

        private void CustomDataGridView_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex == this.CurrentRow.Index)
            {
                e.Graphics.FillRectangle(new SolidBrush(SelectedRowColor), e.RowBounds); // Set selected row color
            }
        }

        protected override void OnCellClick(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                this.ClearSelection(); // Clear previous selections
                this.Rows[e.RowIndex].Selected = true; // Select the current row
                this.CurrentCell = this.Rows[e.RowIndex].Cells[e.ColumnIndex]; // Set current cell
            }
            base.OnCellClick(e); // Call the base class OnCellClick
        }
    }
}
