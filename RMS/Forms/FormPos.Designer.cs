namespace RMS.Forms
{
    partial class FormPos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnCheckOut = new System.Windows.Forms.Button();
            this.lblTot = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblOrderType = new System.Windows.Forms.Label();
            this.btnKot = new System.Windows.Forms.Button();
            this.btnDineIn = new System.Windows.Forms.Button();
            this.btnTakeAway = new System.Windows.Forms.Button();
            this.btnDelivery = new System.Windows.Forms.Button();
            this.btnBillList = new System.Windows.Forms.Button();
            this.btnHold = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.lblTable = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.customPictureBox1 = new RMS.CustomPictureBox();
            this.btncls = new System.Windows.Forms.Button();
            this.categoryPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAllCtgr = new System.Windows.Forms.Button();
            this.ProductPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.txtbxSearch = new System.Windows.Forms.TextBox();
            this.customPictureBox2 = new RMS.CustomPictureBox();
            this.dgvPrdct = new RMS.DataGridViewRow();
            this.dgvSNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvproID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbDriverName = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.categoryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrdct)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(38)))), ((int)(((byte)(49)))));
            this.panel2.Controls.Add(this.btnCheckOut);
            this.panel2.Controls.Add(this.lblTot);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 636);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1136, 100);
            this.panel2.TabIndex = 1;
            // 
            // btnCheckOut
            // 
            this.btnCheckOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCheckOut.BackColor = System.Drawing.Color.IndianRed;
            this.btnCheckOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckOut.ForeColor = System.Drawing.Color.White;
            this.btnCheckOut.Location = new System.Drawing.Point(762, 18);
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.Size = new System.Drawing.Size(125, 70);
            this.btnCheckOut.TabIndex = 28;
            this.btnCheckOut.Text = "Check Out";
            this.btnCheckOut.UseVisualStyleBackColor = false;
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click_1);
            // 
            // lblTot
            // 
            this.lblTot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTot.AutoSize = true;
            this.lblTot.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTot.ForeColor = System.Drawing.Color.White;
            this.lblTot.Location = new System.Drawing.Point(990, 31);
            this.lblTot.Name = "lblTot";
            this.lblTot.Size = new System.Drawing.Size(68, 38);
            this.lblTot.TabIndex = 27;
            this.lblTot.Text = "0.00";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(893, 31);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 38);
            this.label4.TabIndex = 26;
            this.label4.Text = "Total";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(38)))), ((int)(((byte)(49)))));
            this.panel1.Controls.Add(this.lblOrderType);
            this.panel1.Controls.Add(this.btnKot);
            this.panel1.Controls.Add(this.btnDineIn);
            this.panel1.Controls.Add(this.btnTakeAway);
            this.panel1.Controls.Add(this.btnDelivery);
            this.panel1.Controls.Add(this.btnBillList);
            this.panel1.Controls.Add(this.btnHold);
            this.panel1.Controls.Add(this.btnNew);
            this.panel1.Controls.Add(this.lblTable);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.customPictureBox1);
            this.panel1.Controls.Add(this.btncls);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1136, 100);
            this.panel1.TabIndex = 2;
            // 
            // lblOrderType
            // 
            this.lblOrderType.AutoSize = true;
            this.lblOrderType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderType.ForeColor = System.Drawing.Color.White;
            this.lblOrderType.Location = new System.Drawing.Point(928, 65);
            this.lblOrderType.Name = "lblOrderType";
            this.lblOrderType.Size = new System.Drawing.Size(0, 32);
            this.lblOrderType.TabIndex = 9;
            // 
            // btnKot
            // 
            this.btnKot.BackColor = System.Drawing.Color.IndianRed;
            this.btnKot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKot.ForeColor = System.Drawing.Color.White;
            this.btnKot.Location = new System.Drawing.Point(820, 12);
            this.btnKot.Name = "btnKot";
            this.btnKot.Size = new System.Drawing.Size(102, 85);
            this.btnKot.TabIndex = 33;
            this.btnKot.Text = "KOT";
            this.btnKot.UseVisualStyleBackColor = false;
            this.btnKot.Click += new System.EventHandler(this.btnKot_Click);
            // 
            // btnDineIn
            // 
            this.btnDineIn.BackColor = System.Drawing.Color.IndianRed;
            this.btnDineIn.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnDineIn.FlatAppearance.BorderSize = 2;
            this.btnDineIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDineIn.ForeColor = System.Drawing.Color.White;
            this.btnDineIn.Location = new System.Drawing.Point(712, 12);
            this.btnDineIn.Name = "btnDineIn";
            this.btnDineIn.Size = new System.Drawing.Size(102, 85);
            this.btnDineIn.TabIndex = 32;
            this.btnDineIn.Text = "Dine-In";
            this.btnDineIn.UseVisualStyleBackColor = false;
            this.btnDineIn.Click += new System.EventHandler(this.btnDineIn_Click);
            // 
            // btnTakeAway
            // 
            this.btnTakeAway.BackColor = System.Drawing.Color.IndianRed;
            this.btnTakeAway.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnTakeAway.FlatAppearance.BorderSize = 2;
            this.btnTakeAway.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTakeAway.ForeColor = System.Drawing.Color.White;
            this.btnTakeAway.Location = new System.Drawing.Point(604, 12);
            this.btnTakeAway.Name = "btnTakeAway";
            this.btnTakeAway.Size = new System.Drawing.Size(102, 85);
            this.btnTakeAway.TabIndex = 31;
            this.btnTakeAway.Text = "Take\r\nAway";
            this.btnTakeAway.UseVisualStyleBackColor = false;
            this.btnTakeAway.Click += new System.EventHandler(this.btnTakeAway_Click);
            // 
            // btnDelivery
            // 
            this.btnDelivery.BackColor = System.Drawing.Color.IndianRed;
            this.btnDelivery.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnDelivery.FlatAppearance.BorderSize = 2;
            this.btnDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelivery.ForeColor = System.Drawing.Color.White;
            this.btnDelivery.Location = new System.Drawing.Point(496, 12);
            this.btnDelivery.Name = "btnDelivery";
            this.btnDelivery.Size = new System.Drawing.Size(102, 85);
            this.btnDelivery.TabIndex = 30;
            this.btnDelivery.Text = "Delivery";
            this.btnDelivery.UseVisualStyleBackColor = false;
            this.btnDelivery.Click += new System.EventHandler(this.btnDelivery_Click);
            // 
            // btnBillList
            // 
            this.btnBillList.BackColor = System.Drawing.Color.IndianRed;
            this.btnBillList.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnBillList.FlatAppearance.BorderSize = 2;
            this.btnBillList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBillList.ForeColor = System.Drawing.Color.White;
            this.btnBillList.Location = new System.Drawing.Point(388, 12);
            this.btnBillList.Name = "btnBillList";
            this.btnBillList.Size = new System.Drawing.Size(102, 85);
            this.btnBillList.TabIndex = 29;
            this.btnBillList.Text = "Bill List";
            this.btnBillList.UseVisualStyleBackColor = false;
            this.btnBillList.Click += new System.EventHandler(this.btnBillList_Click);
            // 
            // btnHold
            // 
            this.btnHold.BackColor = System.Drawing.Color.IndianRed;
            this.btnHold.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnHold.FlatAppearance.BorderSize = 2;
            this.btnHold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHold.ForeColor = System.Drawing.Color.White;
            this.btnHold.Location = new System.Drawing.Point(280, 12);
            this.btnHold.Name = "btnHold";
            this.btnHold.Size = new System.Drawing.Size(102, 85);
            this.btnHold.TabIndex = 28;
            this.btnHold.Text = "Hold";
            this.btnHold.UseVisualStyleBackColor = false;
            this.btnHold.Click += new System.EventHandler(this.btnHold_Click);
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.IndianRed;
            this.btnNew.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnNew.FlatAppearance.BorderSize = 2;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(172, 12);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(102, 85);
            this.btnNew.TabIndex = 27;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTable.ForeColor = System.Drawing.Color.White;
            this.lblTable.Location = new System.Drawing.Point(928, 30);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(0, 32);
            this.lblTable.TabIndex = 26;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(94, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 38);
            this.label1.TabIndex = 25;
            this.label1.Text = "POS";
            // 
            // customPictureBox1
            // 
            this.customPictureBox1.BorderColor = System.Drawing.Color.Transparent;
            this.customPictureBox1.BorderThickness = 0;
            this.customPictureBox1.Image = global::RMS.Properties.Resources.pos_terminal__1_;
            this.customPictureBox1.Location = new System.Drawing.Point(12, 4);
            this.customPictureBox1.Name = "customPictureBox1";
            this.customPictureBox1.Size = new System.Drawing.Size(76, 93);
            this.customPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.customPictureBox1.TabIndex = 19;
            this.customPictureBox1.Text = "customPictureBox1";
            // 
            // btncls
            // 
            this.btncls.Dock = System.Windows.Forms.DockStyle.Right;
            this.btncls.FlatAppearance.BorderSize = 0;
            this.btncls.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncls.Font = new System.Drawing.Font("Arial Narrow", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncls.ForeColor = System.Drawing.Color.White;
            this.btncls.Image = global::RMS.Properties.Resources.no;
            this.btncls.Location = new System.Drawing.Point(1062, 0);
            this.btncls.Margin = new System.Windows.Forms.Padding(4);
            this.btncls.Name = "btncls";
            this.btncls.Size = new System.Drawing.Size(74, 100);
            this.btncls.TabIndex = 17;
            this.btncls.UseVisualStyleBackColor = true;
            // 
            // categoryPanel
            // 
            this.categoryPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.categoryPanel.AutoScroll = true;
            this.categoryPanel.Controls.Add(this.btnAllCtgr);
            this.categoryPanel.Location = new System.Drawing.Point(12, 155);
            this.categoryPanel.Name = "categoryPanel";
            this.categoryPanel.Size = new System.Drawing.Size(172, 475);
            this.categoryPanel.TabIndex = 3;
            // 
            // btnAllCtgr
            // 
            this.btnAllCtgr.BackColor = System.Drawing.Color.IndianRed;
            this.btnAllCtgr.ForeColor = System.Drawing.Color.White;
            this.btnAllCtgr.Location = new System.Drawing.Point(3, 3);
            this.btnAllCtgr.Name = "btnAllCtgr";
            this.btnAllCtgr.Size = new System.Drawing.Size(148, 46);
            this.btnAllCtgr.TabIndex = 10;
            this.btnAllCtgr.Text = "All Categories";
            this.btnAllCtgr.UseVisualStyleBackColor = false;
            this.btnAllCtgr.Click += new System.EventHandler(this.btnAllCtgr_Click);
            // 
            // ProductPanel
            // 
            this.ProductPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ProductPanel.AutoScroll = true;
            this.ProductPanel.Location = new System.Drawing.Point(190, 155);
            this.ProductPanel.Name = "ProductPanel";
            this.ProductPanel.Size = new System.Drawing.Size(551, 475);
            this.ProductPanel.TabIndex = 3;
            // 
            // txtbxSearch
            // 
            this.txtbxSearch.Location = new System.Drawing.Point(229, 115);
            this.txtbxSearch.Name = "txtbxSearch";
            this.txtbxSearch.Size = new System.Drawing.Size(281, 34);
            this.txtbxSearch.TabIndex = 0;
            this.txtbxSearch.TextChanged += new System.EventHandler(this.txtbxSearch_TextChanged);
            // 
            // customPictureBox2
            // 
            this.customPictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.customPictureBox2.BorderColor = System.Drawing.Color.Transparent;
            this.customPictureBox2.BorderThickness = 2;
            this.customPictureBox2.Image = global::RMS.Properties.Resources.searchIcon;
            this.customPictureBox2.Location = new System.Drawing.Point(174, 115);
            this.customPictureBox2.Name = "customPictureBox2";
            this.customPictureBox2.Size = new System.Drawing.Size(75, 43);
            this.customPictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.customPictureBox2.TabIndex = 8;
            this.customPictureBox2.Text = "customPictureBox2";
            // 
            // dgvPrdct
            // 
            this.dgvPrdct.AllowUserToAddRows = false;
            this.dgvPrdct.AllowUserToDeleteRows = false;
            this.dgvPrdct.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPrdct.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrdct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPrdct.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPrdct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrdct.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dgvSNo,
            this.dgvId,
            this.dgvproID,
            this.dgvName,
            this.dgvQty,
            this.dgvPrice,
            this.dgvAmount});
            this.dgvPrdct.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvPrdct.HeaderBackgroundColor = System.Drawing.Color.DodgerBlue;
            this.dgvPrdct.HeaderTextColor = System.Drawing.Color.Black;
            this.dgvPrdct.Location = new System.Drawing.Point(747, 155);
            this.dgvPrdct.Name = "dgvPrdct";
            this.dgvPrdct.RowBackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.MenuHighlight;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPrdct.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvPrdct.RowHeadersVisible = false;
            this.dgvPrdct.RowHeadersWidth = 62;
            this.dgvPrdct.RowHoverColor = System.Drawing.Color.White;
            this.dgvPrdct.RowTemplate.Height = 28;
            this.dgvPrdct.SelectedRowColor = System.Drawing.Color.LightBlue;
            this.dgvPrdct.Size = new System.Drawing.Size(377, 475);
            this.dgvPrdct.TabIndex = 7;
            this.dgvPrdct.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPrdct_CellFormatting);
            // 
            // dgvSNo
            // 
            this.dgvSNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvSNo.FillWeight = 70F;
            this.dgvSNo.HeaderText = "Sr#";
            this.dgvSNo.MinimumWidth = 70;
            this.dgvSNo.Name = "dgvSNo";
            this.dgvSNo.Width = 70;
            // 
            // dgvId
            // 
            this.dgvId.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvId.HeaderText = "Id";
            this.dgvId.MinimumWidth = 100;
            this.dgvId.Name = "dgvId";
            this.dgvId.Visible = false;
            this.dgvId.Width = 150;
            // 
            // dgvproID
            // 
            this.dgvproID.HeaderText = "ProductID";
            this.dgvproID.MinimumWidth = 8;
            this.dgvproID.Name = "dgvproID";
            this.dgvproID.Visible = false;
            this.dgvproID.Width = 150;
            // 
            // dgvName
            // 
            this.dgvName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.dgvName.HeaderText = "Name";
            this.dgvName.MinimumWidth = 8;
            this.dgvName.Name = "dgvName";
            // 
            // dgvQty
            // 
            this.dgvQty.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvQty.FillWeight = 40F;
            this.dgvQty.HeaderText = "Qty";
            this.dgvQty.MinimumWidth = 40;
            this.dgvQty.Name = "dgvQty";
            this.dgvQty.Width = 40;
            // 
            // dgvPrice
            // 
            this.dgvPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvPrice.FillWeight = 50F;
            this.dgvPrice.HeaderText = "Price";
            this.dgvPrice.MinimumWidth = 50;
            this.dgvPrice.Name = "dgvPrice";
            this.dgvPrice.Width = 50;
            // 
            // dgvAmount
            // 
            this.dgvAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.dgvAmount.FillWeight = 60F;
            this.dgvAmount.HeaderText = "Amount";
            this.dgvAmount.MinimumWidth = 60;
            this.dgvAmount.Name = "dgvAmount";
            this.dgvAmount.Width = 60;
            // 
            // lbDriverName
            // 
            this.lbDriverName.AutoSize = true;
            this.lbDriverName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDriverName.ForeColor = System.Drawing.Color.Gray;
            this.lbDriverName.Location = new System.Drawing.Point(516, 115);
            this.lbDriverName.Name = "lbDriverName";
            this.lbDriverName.Size = new System.Drawing.Size(0, 32);
            this.lbDriverName.TabIndex = 34;
            // 
            // FormPos
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1136, 736);
            this.Controls.Add(this.lbDriverName);
            this.Controls.Add(this.txtbxSearch);
            this.Controls.Add(this.customPictureBox2);
            this.Controls.Add(this.dgvPrdct);
            this.Controls.Add(this.ProductPanel);
            this.Controls.Add(this.categoryPanel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormPos";
            this.Text = "Restaurant POS";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FormPos_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.categoryPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrdct)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void BtnAddToOrder_Click(object sender, System.EventArgs e)
        {
            // Code to add selected item from menu to order summary
        }

        private void BtnRemoveFromOrder_Click(object sender, System.EventArgs e)
        {
            // Code to remove selected item from order summary
        }

        private void BtnCheckout_Click(object sender, System.EventArgs e)
        {
            // Code to handle checkout process
        }
        public System.Windows.Forms.Button btncls;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private CustomPictureBox customPictureBox1;
        private System.Windows.Forms.FlowLayoutPanel categoryPanel;
        private System.Windows.Forms.FlowLayoutPanel ProductPanel;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.Label label1;
        private DataGridViewRow dgvPrdct;
        private System.Windows.Forms.Label lblTot;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnDineIn;
        private System.Windows.Forms.Button btnTakeAway;
        private System.Windows.Forms.Button btnDelivery;
        private System.Windows.Forms.Button btnBillList;
        private System.Windows.Forms.Button btnHold;
        private System.Windows.Forms.Button btnAllCtgr;
        private System.Windows.Forms.TextBox txtbxSearch;
        private CustomPictureBox customPictureBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvSNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvId;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvproID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvName;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvAmount;
        private System.Windows.Forms.Button btnKot;
        private System.Windows.Forms.Label lblOrderType;
        public System.Windows.Forms.Button btnCheckOut;
        private System.Windows.Forms.Label lbDriverName;
    }
}
