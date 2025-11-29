namespace RMS.Forms
{
    partial class FormCheckOut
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
            this.btnclse = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtbxPaymentReceived = new System.Windows.Forms.TextBox();
            this.txtbxBillAmount = new System.Windows.Forms.TextBox();
            this.txtbxChange = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(168, 49);
            this.label1.Size = new System.Drawing.Size(146, 38);
            this.label1.Text = "Check Out";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnclse);
            this.panel1.Size = new System.Drawing.Size(650, 142);
            this.panel1.TabIndex = 2;
            this.panel1.Controls.SetChildIndex(this.label1, 0);
            this.panel1.Controls.SetChildIndex(this.customPictureBox1, 0);
            this.panel1.Controls.SetChildIndex(this.btnclse, 0);
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(0, 453);
            this.panel2.Size = new System.Drawing.Size(650, 97);
            this.panel2.TabIndex = 1;
            // 
            // customPictureBox1
            // 
            this.customPictureBox1.Image = global::RMS.Properties.Resources.bill;
            this.customPictureBox1.Location = new System.Drawing.Point(28, 12);
            // 
            // btnclse
            // 
            this.btnclse.BackgroundImage = global::RMS.Properties.Resources.no;
            this.btnclse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnclse.FlatAppearance.BorderSize = 0;
            this.btnclse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnclse.Location = new System.Drawing.Point(568, 12);
            this.btnclse.Name = "btnclse";
            this.btnclse.Size = new System.Drawing.Size(70, 65);
            this.btnclse.TabIndex = 0;
            this.btnclse.UseVisualStyleBackColor = true;
            this.btnclse.Click += new System.EventHandler(this.btnclse_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(331, 215);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(169, 28);
            this.label4.TabIndex = 12;
            this.label4.Text = "Payment Recieved";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 215);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 28);
            this.label3.TabIndex = 11;
            this.label3.Text = "Bill Amount ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 326);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 28);
            this.label2.TabIndex = 10;
            this.label2.Text = "Change";
            // 
            // txtbxPaymentReceived
            // 
            this.txtbxPaymentReceived.Location = new System.Drawing.Point(336, 246);
            this.txtbxPaymentReceived.Name = "txtbxPaymentReceived";
            this.txtbxPaymentReceived.Size = new System.Drawing.Size(256, 34);
            this.txtbxPaymentReceived.TabIndex = 0;
            this.txtbxPaymentReceived.TextChanged += new System.EventHandler(this.txtbxPaymentReceived_TextChanged);
            // 
            // txtbxBillAmount
            // 
            this.txtbxBillAmount.Enabled = false;
            this.txtbxBillAmount.Location = new System.Drawing.Point(28, 246);
            this.txtbxBillAmount.Name = "txtbxBillAmount";
            this.txtbxBillAmount.Size = new System.Drawing.Size(256, 34);
            this.txtbxBillAmount.TabIndex = 8;
            // 
            // txtbxChange
            // 
            this.txtbxChange.Enabled = false;
            this.txtbxChange.Location = new System.Drawing.Point(28, 357);
            this.txtbxChange.Name = "txtbxChange";
            this.txtbxChange.Size = new System.Drawing.Size(256, 34);
            this.txtbxChange.TabIndex = 13;
            // 
            // FormCheckOut
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(650, 550);
            this.Controls.Add(this.txtbxChange);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtbxPaymentReceived);
            this.Controls.Add(this.txtbxBillAmount);
            this.Name = "FormCheckOut";
            this.Text = "FormCheckOut";
            this.Load += new System.EventHandler(this.FormCheckOut_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.txtbxBillAmount, 0);
            this.Controls.SetChildIndex(this.txtbxPaymentReceived, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.txtbxChange, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnclse;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox txtbxPaymentReceived;
        public System.Windows.Forms.TextBox txtbxBillAmount;
        private System.Windows.Forms.TextBox txtbxChange;
    }
}