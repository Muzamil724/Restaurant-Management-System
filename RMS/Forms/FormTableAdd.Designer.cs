namespace RMS.Forms
{
    partial class FormTableAdd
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
            this.txtbxName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(152, 43);
            this.label1.Size = new System.Drawing.Size(173, 38);
            this.label1.Text = "Table Details";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(27, 18);
            this.btnSave.TabIndex = 0;
            // 
            // btnCls
            // 
            this.btnCls.Location = new System.Drawing.Point(158, 18);
            this.btnCls.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Size = new System.Drawing.Size(348, 142);
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(0, 303);
            this.panel2.Size = new System.Drawing.Size(348, 100);
            this.panel2.TabIndex = 1;
            // 
            // customPictureBox1
            // 
            this.customPictureBox1.BorderColor = System.Drawing.Color.Transparent;
            this.customPictureBox1.BorderThickness = 0;
            this.customPictureBox1.Image = global::RMS.Properties.Resources.side_table;
            this.customPictureBox1.Location = new System.Drawing.Point(12, 12);
            // 
            // txtbxName
            // 
            this.txtbxName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.txtbxName.Location = new System.Drawing.Point(27, 197);
            this.txtbxName.Name = "txtbxName";
            this.txtbxName.Size = new System.Drawing.Size(298, 34);
            this.txtbxName.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 166);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 28);
            this.label2.TabIndex = 3;
            this.label2.Text = "Name";
            // 
            // FormTableAdd
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(348, 403);
            this.Controls.Add(this.txtbxName);
            this.Controls.Add(this.label2);
            this.Name = "FormTableAdd";
            this.Text = "FormTableAdd";
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.txtbxName, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox txtbxName;
        private System.Windows.Forms.Label label2;
    }
}