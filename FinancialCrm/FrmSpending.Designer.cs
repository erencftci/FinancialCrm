namespace FinancialCrm
{
	partial class FrmSpending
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
			this.components = new System.ComponentModel.Container();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.panel4 = new System.Windows.Forms.Panel();
			this.lblTotalCategorySpend = new System.Windows.Forms.Label();
			this.lblCategoryName = new System.Windows.Forms.Label();
			this.panel1 = new System.Windows.Forms.Panel();
			this.button8 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.button6 = new System.Windows.Forms.Button();
			this.button5 = new System.Windows.Forms.Button();
			this.btnBillForm2 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.panel3 = new System.Windows.Forms.Panel();
			this.lblLast30Spends = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.panel5 = new System.Windows.Forms.Panel();
			this.lblLastSpendAmount = new System.Windows.Forms.Label();
			this.lblLastSpend = new System.Windows.Forms.Label();
			this.panel2 = new System.Windows.Forms.Panel();
			this.panel6 = new System.Windows.Forms.Panel();
			this.txtSpendId = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.txtSpendTitle = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.txtSpendAmount = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.txtSpendDate = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.cmbCategory = new System.Windows.Forms.ComboBox();
			this.btnListSpend = new System.Windows.Forms.Button();
			this.btnCreateSpend = new System.Windows.Forms.Button();
			this.btnRemoveSpend = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.panel4.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel3.SuspendLayout();
			this.panel5.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel6.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.SuspendLayout();
			// 
			// timer1
			// 
			this.timer1.Enabled = true;
			this.timer1.Interval = 1000;
			this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
			// 
			// panel4
			// 
			this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(31)))), ((int)(((byte)(151)))));
			this.panel4.Controls.Add(this.lblTotalCategorySpend);
			this.panel4.Controls.Add(this.lblCategoryName);
			this.panel4.ForeColor = System.Drawing.Color.White;
			this.panel4.Location = new System.Drawing.Point(573, 57);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(250, 139);
			this.panel4.TabIndex = 18;
			// 
			// lblTotalCategorySpend
			// 
			this.lblTotalCategorySpend.AutoSize = true;
			this.lblTotalCategorySpend.BackColor = System.Drawing.Color.Transparent;
			this.lblTotalCategorySpend.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold);
			this.lblTotalCategorySpend.Location = new System.Drawing.Point(36, 53);
			this.lblTotalCategorySpend.Name = "lblTotalCategorySpend";
			this.lblTotalCategorySpend.Size = new System.Drawing.Size(122, 49);
			this.lblTotalCategorySpend.TabIndex = 2;
			this.lblTotalCategorySpend.Text = "0.00 ₺";
			// 
			// lblCategoryName
			// 
			this.lblCategoryName.AutoSize = true;
			this.lblCategoryName.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lblCategoryName.Location = new System.Drawing.Point(2, 2);
			this.lblCategoryName.Name = "lblCategoryName";
			this.lblCategoryName.Size = new System.Drawing.Size(107, 21);
			this.lblCategoryName.TabIndex = 1;
			this.lblCategoryName.Text = "Harcama Türü";
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(233)))));
			this.panel1.Controls.Add(this.button8);
			this.panel1.Controls.Add(this.button7);
			this.panel1.Controls.Add(this.button6);
			this.panel1.Controls.Add(this.button5);
			this.panel1.Controls.Add(this.btnBillForm2);
			this.panel1.Controls.Add(this.button3);
			this.panel1.Controls.Add(this.button2);
			this.panel1.Controls.Add(this.button1);
			this.panel1.Location = new System.Drawing.Point(5, 55);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(230, 516);
			this.panel1.TabIndex = 14;
			// 
			// button8
			// 
			this.button8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button8.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button8.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button8.Location = new System.Drawing.Point(14, 433);
			this.button8.Name = "button8";
			this.button8.Size = new System.Drawing.Size(197, 47);
			this.button8.TabIndex = 7;
			this.button8.Text = "Çıkış Yap";
			this.button8.UseVisualStyleBackColor = false;
			this.button8.Click += new System.EventHandler(this.button8_Click);
			// 
			// button7
			// 
			this.button7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button7.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button7.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button7.Location = new System.Drawing.Point(14, 379);
			this.button7.Name = "button7";
			this.button7.Size = new System.Drawing.Size(197, 45);
			this.button7.TabIndex = 6;
			this.button7.Text = "Ayarlar";
			this.button7.UseVisualStyleBackColor = false;
			// 
			// button6
			// 
			this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button6.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button6.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button6.Location = new System.Drawing.Point(14, 325);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(197, 46);
			this.button6.TabIndex = 5;
			this.button6.Text = "Dashboard";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			// 
			// button5
			// 
			this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button5.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button5.Location = new System.Drawing.Point(14, 263);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(197, 50);
			this.button5.TabIndex = 4;
			this.button5.Text = "Banka Hareketleri";
			this.button5.UseVisualStyleBackColor = false;
			// 
			// btnBillForm2
			// 
			this.btnBillForm2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.btnBillForm2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBillForm2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btnBillForm2.ForeColor = System.Drawing.Color.LavenderBlush;
			this.btnBillForm2.Location = new System.Drawing.Point(14, 203);
			this.btnBillForm2.Name = "btnBillForm2";
			this.btnBillForm2.Size = new System.Drawing.Size(197, 47);
			this.btnBillForm2.TabIndex = 3;
			this.btnBillForm2.Text = "Giderler";
			this.btnBillForm2.UseVisualStyleBackColor = false;
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button3.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button3.Location = new System.Drawing.Point(14, 145);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(197, 50);
			this.button3.TabIndex = 2;
			this.button3.Text = "Faturalar";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			// 
			// button2
			// 
			this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button2.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button2.Location = new System.Drawing.Point(14, 90);
			this.button2.Name = "button2";
			this.button2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.button2.Size = new System.Drawing.Size(197, 47);
			this.button2.TabIndex = 1;
			this.button2.Text = "Bankalar";
			this.button2.UseVisualStyleBackColor = false;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			// 
			// button1
			// 
			this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button1.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button1.Location = new System.Drawing.Point(14, 29);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(197, 50);
			this.button1.TabIndex = 0;
			this.button1.Text = "Kategoriler";
			this.button1.UseVisualStyleBackColor = false;
			this.button1.Click += new System.EventHandler(this.button1_Click);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Swis721 BlkCn BT", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label1.Location = new System.Drawing.Point(24, 14);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(124, 27);
			this.label1.TabIndex = 2;
			this.label1.Text = "Harcamalar";
			// 
			// panel3
			// 
			this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(163)))), ((int)(((byte)(164)))));
			this.panel3.Controls.Add(this.lblLast30Spends);
			this.panel3.Controls.Add(this.label2);
			this.panel3.ForeColor = System.Drawing.Color.White;
			this.panel3.Location = new System.Drawing.Point(253, 57);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(250, 139);
			this.panel3.TabIndex = 17;
			// 
			// lblLast30Spends
			// 
			this.lblLast30Spends.AutoSize = true;
			this.lblLast30Spends.BackColor = System.Drawing.Color.Transparent;
			this.lblLast30Spends.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lblLast30Spends.Location = new System.Drawing.Point(32, 53);
			this.lblLast30Spends.Name = "lblLast30Spends";
			this.lblLast30Spends.Size = new System.Drawing.Size(122, 49);
			this.lblLast30Spends.TabIndex = 1;
			this.lblLast30Spends.Text = "0.00 ₺";
			this.lblLast30Spends.Click += new System.EventHandler(this.lblLast30Spends_Click);
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label2.Location = new System.Drawing.Point(6, 4);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(184, 21);
			this.label2.TabIndex = 0;
			this.label2.Text = "30 Günlük Harcamalarım";
			// 
			// panel5
			// 
			this.panel5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(15)))), ((int)(((byte)(144)))));
			this.panel5.Controls.Add(this.lblLastSpendAmount);
			this.panel5.Controls.Add(this.lblLastSpend);
			this.panel5.ForeColor = System.Drawing.Color.White;
			this.panel5.Location = new System.Drawing.Point(882, 57);
			this.panel5.Name = "panel5";
			this.panel5.Size = new System.Drawing.Size(250, 139);
			this.panel5.TabIndex = 16;
			// 
			// lblLastSpendAmount
			// 
			this.lblLastSpendAmount.AutoSize = true;
			this.lblLastSpendAmount.BackColor = System.Drawing.Color.Transparent;
			this.lblLastSpendAmount.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold);
			this.lblLastSpendAmount.Location = new System.Drawing.Point(27, 53);
			this.lblLastSpendAmount.Name = "lblLastSpendAmount";
			this.lblLastSpendAmount.Size = new System.Drawing.Size(122, 49);
			this.lblLastSpendAmount.TabIndex = 3;
			this.lblLastSpendAmount.Text = "0.00 ₺";
			// 
			// lblLastSpend
			// 
			this.lblLastSpend.AutoSize = true;
			this.lblLastSpend.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lblLastSpend.Location = new System.Drawing.Point(3, 5);
			this.lblLastSpend.Name = "lblLastSpend";
			this.lblLastSpend.Size = new System.Drawing.Size(188, 21);
			this.lblLastSpend.TabIndex = 2;
			this.lblLastSpend.Text = "En Son Yaptığım Harcama";
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.panel2.Controls.Add(this.label1);
			this.panel2.Location = new System.Drawing.Point(-2, -1);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(1160, 52);
			this.panel2.TabIndex = 15;
			// 
			// panel6
			// 
			this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(84)))), ((int)(((byte)(96)))));
			this.panel6.Controls.Add(this.dataGridView1);
			this.panel6.Controls.Add(this.btnRemoveSpend);
			this.panel6.Controls.Add(this.btnCreateSpend);
			this.panel6.Controls.Add(this.btnListSpend);
			this.panel6.Controls.Add(this.cmbCategory);
			this.panel6.Controls.Add(this.label8);
			this.panel6.Controls.Add(this.label7);
			this.panel6.Controls.Add(this.txtSpendDate);
			this.panel6.Controls.Add(this.label6);
			this.panel6.Controls.Add(this.txtSpendAmount);
			this.panel6.Controls.Add(this.label5);
			this.panel6.Controls.Add(this.txtSpendTitle);
			this.panel6.Controls.Add(this.label3);
			this.panel6.Controls.Add(this.txtSpendId);
			this.panel6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.panel6.Location = new System.Drawing.Point(253, 202);
			this.panel6.Name = "panel6";
			this.panel6.Size = new System.Drawing.Size(879, 333);
			this.panel6.TabIndex = 19;
			// 
			// txtSpendId
			// 
			this.txtSpendId.Location = new System.Drawing.Point(136, 26);
			this.txtSpendId.Name = "txtSpendId";
			this.txtSpendId.Size = new System.Drawing.Size(135, 22);
			this.txtSpendId.TabIndex = 0;
			this.txtSpendId.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.label3.Location = new System.Drawing.Point(22, 26);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(106, 22);
			this.label3.TabIndex = 1;
			this.label3.Text = "Spending ID:";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.label5.Location = new System.Drawing.Point(70, 60);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(58, 22);
			this.label5.TabIndex = 3;
			this.label5.Text = "Başlık:";
			this.label5.Click += new System.EventHandler(this.label5_Click);
			// 
			// txtSpendTitle
			// 
			this.txtSpendTitle.Location = new System.Drawing.Point(136, 60);
			this.txtSpendTitle.Name = "txtSpendTitle";
			this.txtSpendTitle.Size = new System.Drawing.Size(135, 22);
			this.txtSpendTitle.TabIndex = 2;
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.label6.Location = new System.Drawing.Point(63, 95);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(65, 22);
			this.label6.TabIndex = 5;
			this.label6.Text = "Miktar:";
			this.label6.Click += new System.EventHandler(this.label6_Click);
			// 
			// txtSpendAmount
			// 
			this.txtSpendAmount.Location = new System.Drawing.Point(136, 95);
			this.txtSpendAmount.Name = "txtSpendAmount";
			this.txtSpendAmount.Size = new System.Drawing.Size(135, 22);
			this.txtSpendAmount.TabIndex = 4;
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.label7.Location = new System.Drawing.Point(76, 129);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(52, 22);
			this.label7.TabIndex = 7;
			this.label7.Text = "Tarih:";
			this.label7.Click += new System.EventHandler(this.label7_Click);
			// 
			// txtSpendDate
			// 
			this.txtSpendDate.Location = new System.Drawing.Point(136, 129);
			this.txtSpendDate.Name = "txtSpendDate";
			this.txtSpendDate.Size = new System.Drawing.Size(135, 22);
			this.txtSpendDate.TabIndex = 6;
			this.txtSpendDate.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Calibri", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.label8.Location = new System.Drawing.Point(50, 162);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(78, 22);
			this.label8.TabIndex = 8;
			this.label8.Text = "Kategori:";
			// 
			// cmbCategory
			// 
			this.cmbCategory.FormattingEnabled = true;
			this.cmbCategory.Location = new System.Drawing.Point(136, 162);
			this.cmbCategory.Name = "cmbCategory";
			this.cmbCategory.Size = new System.Drawing.Size(135, 24);
			this.cmbCategory.TabIndex = 10;
			// 
			// btnListSpend
			// 
			this.btnListSpend.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btnListSpend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
			this.btnListSpend.Location = new System.Drawing.Point(23, 215);
			this.btnListSpend.Name = "btnListSpend";
			this.btnListSpend.Size = new System.Drawing.Size(114, 32);
			this.btnListSpend.TabIndex = 11;
			this.btnListSpend.Text = "Listele";
			this.btnListSpend.UseVisualStyleBackColor = true;
			this.btnListSpend.Click += new System.EventHandler(this.btnListSpend_Click);
			// 
			// btnCreateSpend
			// 
			this.btnCreateSpend.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btnCreateSpend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
			this.btnCreateSpend.Location = new System.Drawing.Point(157, 215);
			this.btnCreateSpend.Name = "btnCreateSpend";
			this.btnCreateSpend.Size = new System.Drawing.Size(114, 32);
			this.btnCreateSpend.TabIndex = 12;
			this.btnCreateSpend.Text = "Ekle";
			this.btnCreateSpend.UseVisualStyleBackColor = true;
			this.btnCreateSpend.Click += new System.EventHandler(this.btnCreateSpend_Click);
			// 
			// btnRemoveSpend
			// 
			this.btnRemoveSpend.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btnRemoveSpend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
			this.btnRemoveSpend.Location = new System.Drawing.Point(94, 270);
			this.btnRemoveSpend.Name = "btnRemoveSpend";
			this.btnRemoveSpend.Size = new System.Drawing.Size(114, 32);
			this.btnRemoveSpend.TabIndex = 13;
			this.btnRemoveSpend.Text = "Sil";
			this.btnRemoveSpend.UseVisualStyleBackColor = true;
			this.btnRemoveSpend.Click += new System.EventHandler(this.btnRemoveSpend_Click);
			// 
			// dataGridView1
			// 
			this.dataGridView1.BackgroundColor = System.Drawing.Color.Black;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.GridColor = System.Drawing.Color.Black;
			this.dataGridView1.Location = new System.Drawing.Point(281, 3);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersWidth = 51;
			this.dataGridView1.RowTemplate.Height = 24;
			this.dataGridView1.Size = new System.Drawing.Size(595, 327);
			this.dataGridView1.TabIndex = 15;
			// 
			// FrmSpending
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(233)))));
			this.ClientSize = new System.Drawing.Size(1154, 583);
			this.Controls.Add(this.panel6);
			this.Controls.Add(this.panel4);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.panel3);
			this.Controls.Add(this.panel5);
			this.Controls.Add(this.panel2);
			this.Name = "FrmSpending";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Harcamalar Formu";
			this.Load += new System.EventHandler(this.FrmSpending_Load);
			this.panel4.ResumeLayout(false);
			this.panel4.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel5.ResumeLayout(false);
			this.panel5.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel6.ResumeLayout(false);
			this.panel6.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Timer timer1;
		private System.Windows.Forms.Panel panel4;
		private System.Windows.Forms.Label lblTotalCategorySpend;
		private System.Windows.Forms.Label lblCategoryName;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button button8;
		private System.Windows.Forms.Button button7;
		private System.Windows.Forms.Button button6;
		private System.Windows.Forms.Button button5;
		private System.Windows.Forms.Button btnBillForm2;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Label lblLast30Spends;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Panel panel5;
		private System.Windows.Forms.Label lblLastSpendAmount;
		private System.Windows.Forms.Label lblLastSpend;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Panel panel6;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtSpendId;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.TextBox txtSpendDate;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.TextBox txtSpendAmount;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox txtSpendTitle;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.Button btnRemoveSpend;
		private System.Windows.Forms.Button btnCreateSpend;
		private System.Windows.Forms.Button btnListSpend;
		private System.Windows.Forms.ComboBox cmbCategory;
	}
}