using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RMS.Forms
{
    partial class FormCategory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvCtgr = new RMS.DataGridViewRow();
            this.dgvSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvedit = new System.Windows.Forms.DataGridViewImageColumn();
            this.dgvdel = new System.Windows.Forms.DataGridViewImageColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCtgr)).BeginInit();
            this.SuspendLayout();
            // 
            // txtbxSearch
            // 
            this.txtbxSearch.Location = new System.Drawing.Point(542, 119);
            this.txtbxSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            // 
            // btnAdd
            // 
            this.btnAdd.FlatAppearance.BorderSize = 0;
            // 
            // lblHeaderView
            // 
            this.lblHeaderView.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(38)))), ((int)(((byte)(49)))));
            this.lblHeaderView.Size = new System.Drawing.Size(205, 45);
            this.lblHeaderView.Text = "Category List";
            // 
            // dgvCtgr
            // 
            this.dgvCtgr.AllowUserToAddRows = false;
            this.dgvCtgr.AllowUserToDeleteRows = false;
            this.dgvCtgr.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCtgr.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCtgr.BackgroundColor = System.Drawing.Color.White;
            this.dgvCtgr.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DarkGray;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCtgr.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCtgr.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCtgr.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvSNo,
            this.dgvId,
            this.dgvName,
            this.dgvedit,
            this.dgvdel});
            this.dgvCtgr.GridColor = System.Drawing.Color.White;
            this.dgvCtgr.HeaderBackgroundColor = System.Drawing.Color.DodgerBlue;
            this.dgvCtgr.HeaderTextColor = System.Drawing.Color.Black;
            this.dgvCtgr.Location = new System.Drawing.Point(42, 190);
            this.dgvCtgr.Name = "dgvCtgr";
            this.dgvCtgr.ReadOnly = true;
            this.dgvCtgr.RowBackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.MenuHighlight;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCtgr.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCtgr.RowHeadersVisible = false;
            this.dgvCtgr.RowHeadersWidth = 62;
            this.dgvCtgr.RowHoverColor = System.Drawing.Color.LightGray;
            this.dgvCtgr.RowTemplate.Height = 28;
            this.dgvCtgr.SelectedRowColor = System.Drawing.Color.LightBlue;
            this.dgvCtgr.Size = new System.Drawing.Size(823, 462);
            this.dgvCtgr.TabIndex = 5;
            this.dgvCtgr.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCtgr_CellClick);
            // 
            // dgvSNo
            // 
            this.dgvSNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvSNo.FillWeight = 70F;
            this.dgvSNo.HeaderText = "Sr#";
            this.dgvSNo.MinimumWidth = 70;
            this.dgvSNo.Name = "dgvSNo";
            this.dgvSNo.ReadOnly = true;
            this.dgvSNo.Width = 70;
            // 
            // dgvId
            // 
            this.dgvId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvId.HeaderText = "Id";
            this.dgvId.MinimumWidth = 100;
            this.dgvId.Name = "dgvId";
            this.dgvId.ReadOnly = true;
            this.dgvId.Visible = false;
            this.dgvId.Width = 150;
            // 
            // dgvName
            // 
            this.dgvName.HeaderText = "Name";
            this.dgvName.MinimumWidth = 8;
            this.dgvName.Name = "dgvName";
            this.dgvName.ReadOnly = true;
            // 
            // dgvedit
            // 
            this.dgvedit.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvedit.FillWeight = 50F;
            this.dgvedit.HeaderText = "";
            this.dgvedit.Image = global::RMS.Properties.Resources.pen_nib;
            this.dgvedit.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.dgvedit.MinimumWidth = 50;
            this.dgvedit.Name = "dgvedit";
            this.dgvedit.ReadOnly = true;
            this.dgvedit.Width = 50;
            // 
            // dgvdel
            // 
            this.dgvdel.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvdel.FillWeight = 50F;
            this.dgvdel.HeaderText = "";
            this.dgvdel.Image = global::RMS.Properties.Resources.trash;
            this.dgvdel.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.dgvdel.MinimumWidth = 50;
            this.dgvdel.Name = "dgvdel";
            this.dgvdel.ReadOnly = true;
            this.dgvdel.Visible = false;
            this.dgvdel.Width = 50;
            // 
            // FormCategory
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(896, 690);
            this.Controls.Add(this.dgvCtgr);
            this.Margin = new System.Windows.Forms.Padding(6, 8, 6, 8);
            this.Name = "FormCategory";
            this.Text = "FormCategory";
            this.Load += new System.EventHandler(this.FormCategory_Load);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.customSeparator1, 0);
            this.Controls.SetChildIndex(this.btnAdd, 0);
            this.Controls.SetChildIndex(this.lblHeaderView, 0);
            this.Controls.SetChildIndex(this.txtbxSearch, 0);
            this.Controls.SetChildIndex(this.dgvCtgr, 0);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCtgr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DataGridViewRow dgvCtgr;
        private DataGridViewTextBoxColumn dgvSNo;
        private DataGridViewTextBoxColumn dgvId;
        private DataGridViewTextBoxColumn dgvName;
        private DataGridViewImageColumn dgvedit;
        private DataGridViewImageColumn dgvdel;
    }
}