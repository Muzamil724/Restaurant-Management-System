namespace RMS.Reports
{
    partial class FormSalebyCategory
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
            this.label1 = new System.Windows.Forms.Label();
            this.sDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.eDate = new System.Windows.Forms.DateTimePicker();
            this.btnRprt = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(74, 162);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "Start Date";
            // 
            // sDate
            // 
            this.sDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.sDate.Location = new System.Drawing.Point(79, 194);
            this.sDate.Margin = new System.Windows.Forms.Padding(4);
            this.sDate.Name = "sDate";
            this.sDate.Size = new System.Drawing.Size(200, 34);
            this.sDate.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(343, 162);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "End Date";
            // 
            // eDate
            // 
            this.eDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.eDate.Location = new System.Drawing.Point(348, 194);
            this.eDate.Margin = new System.Windows.Forms.Padding(4);
            this.eDate.Name = "eDate";
            this.eDate.Size = new System.Drawing.Size(200, 34);
            this.eDate.TabIndex = 1;
            // 
            // btnRprt
            // 
            this.btnRprt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(105)))), ((int)(((byte)(86)))));
            this.btnRprt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRprt.ForeColor = System.Drawing.Color.White;
            this.btnRprt.Location = new System.Drawing.Point(79, 283);
            this.btnRprt.Name = "btnRprt";
            this.btnRprt.Size = new System.Drawing.Size(200, 70);
            this.btnRprt.TabIndex = 3;
            this.btnRprt.Text = "Report";
            this.btnRprt.UseVisualStyleBackColor = false;
            this.btnRprt.Click += new System.EventHandler(this.btnRprt_Click);
            // 
            // FormSalebyCategory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(645, 473);
            this.Controls.Add(this.btnRprt);
            this.Controls.Add(this.eDate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.sDate);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormSalebyCategory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sale By Category";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker sDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker eDate;
        public System.Windows.Forms.Button btnRprt;
    }
}