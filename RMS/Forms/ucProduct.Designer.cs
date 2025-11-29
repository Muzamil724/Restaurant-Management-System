namespace RMS.Forms
{
    partial class ucProduct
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cstmSmokyShadowPanel1 = new RMS.CstmCntrls.CstmSmokyShadowPanel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtImage = new RMS.CustomPictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.customSeparator1 = new RMS.CustomSeparator();
            this.cstmSmokyShadowPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cstmSmokyShadowPanel1
            // 
            this.cstmSmokyShadowPanel1.BackColor = System.Drawing.Color.White;
            this.cstmSmokyShadowPanel1.Controls.Add(this.lblName);
            this.cstmSmokyShadowPanel1.Controls.Add(this.txtImage);
            this.cstmSmokyShadowPanel1.Controls.Add(this.panel1);
            this.cstmSmokyShadowPanel1.CornerRadius = 20;
            this.cstmSmokyShadowPanel1.IsRounded = false;
            this.cstmSmokyShadowPanel1.Location = new System.Drawing.Point(3, 3);
            this.cstmSmokyShadowPanel1.Name = "cstmSmokyShadowPanel1";
            this.cstmSmokyShadowPanel1.ShadowColor = System.Drawing.Color.DimGray;
            this.cstmSmokyShadowPanel1.ShadowDepth = 3;
            this.cstmSmokyShadowPanel1.Size = new System.Drawing.Size(151, 165);
            this.cstmSmokyShadowPanel1.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(8, 114);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(140, 32);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Product Name";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtImage
            // 
            this.txtImage.BorderColor = System.Drawing.Color.Transparent;
            this.txtImage.BorderThickness = 2;
            this.txtImage.Image = global::RMS.Properties.Resources.DefaultImage;
            this.txtImage.Location = new System.Drawing.Point(8, 17);
            this.txtImage.Name = "txtImage";
            this.txtImage.Size = new System.Drawing.Size(129, 94);
            this.txtImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.txtImage.TabIndex = 0;
            this.txtImage.Text = "customPictureBox1";
            this.txtImage.Click += new System.EventHandler(this.txtImage_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.customSeparator1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 106);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(151, 59);
            this.panel1.TabIndex = 1;
            // 
            // customSeparator1
            // 
            this.customSeparator1.Location = new System.Drawing.Point(-3, -18);
            this.customSeparator1.Name = "customSeparator1";
            this.customSeparator1.SeparatorColor = System.Drawing.Color.Gray;
            this.customSeparator1.SeparatorOrientation = RMS.CustomSeparator.Orientation.Horizontal;
            this.customSeparator1.Size = new System.Drawing.Size(151, 1);
            this.customSeparator1.TabIndex = 2;
            this.customSeparator1.Text = "customSeparator1";
            this.customSeparator1.Thickness = 1;
            // 
            // ucProduct
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.cstmSmokyShadowPanel1);
            this.DoubleBuffered = true;
            this.Name = "ucProduct";
            this.Size = new System.Drawing.Size(157, 172);
            this.cstmSmokyShadowPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CstmCntrls.CstmSmokyShadowPanel cstmSmokyShadowPanel1;
        private CustomPictureBox txtImage;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblName;
        private CustomSeparator customSeparator1;
    }
}
