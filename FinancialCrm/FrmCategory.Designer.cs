namespace FinancialCrm
{
	partial class FrmCategory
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
			this.panel4 = new System.Windows.Forms.Panel();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.panel3 = new System.Windows.Forms.Panel();
			this.btnUpdateCategory = new System.Windows.Forms.Button();
			this.btnRemoveCategory = new System.Windows.Forms.Button();
			this.btnCreateCategory = new System.Windows.Forms.Button();
			this.txtCategoryTitle = new System.Windows.Forms.TextBox();
			this.txtCategoryId = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.button4 = new System.Windows.Forms.Button();
			this.button3 = new System.Windows.Forms.Button();
			this.btnBanksForm = new System.Windows.Forms.Button();
			this.btnCategoriesForm = new System.Windows.Forms.Button();
			this.panel2 = new System.Windows.Forms.Panel();
			this.label1 = new System.Windows.Forms.Label();
			this.button5 = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.button8 = new System.Windows.Forms.Button();
			this.button7 = new System.Windows.Forms.Button();
			this.button6 = new System.Windows.Forms.Button();
			this.panel4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.panel3.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel4
			// 
			this.panel4.Controls.Add(this.dataGridView1);
			this.panel4.Location = new System.Drawing.Point(237, 323);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(917, 248);
			this.panel4.TabIndex = 9;
			// 
			// dataGridView1
			// 
			this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(115)))), ((int)(((byte)(158)))));
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.dataGridView1.Location = new System.Drawing.Point(0, 0);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.RowHeadersWidth = 51;
			this.dataGridView1.RowTemplate.Height = 24;
			this.dataGridView1.Size = new System.Drawing.Size(917, 248);
			this.dataGridView1.TabIndex = 0;
			this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
			// 
			// panel3
			// 
			this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(117)))));
			this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel3.Controls.Add(this.btnUpdateCategory);
			this.panel3.Controls.Add(this.btnRemoveCategory);
			this.panel3.Controls.Add(this.btnCreateCategory);
			this.panel3.Controls.Add(this.txtCategoryTitle);
			this.panel3.Controls.Add(this.txtCategoryId);
			this.panel3.Controls.Add(this.label3);
			this.panel3.Controls.Add(this.label2);
			this.panel3.ForeColor = System.Drawing.SystemColors.ControlText;
			this.panel3.Location = new System.Drawing.Point(237, 57);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(917, 260);
			this.panel3.TabIndex = 8;
			this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
			// 
			// btnUpdateCategory
			// 
			this.btnUpdateCategory.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btnUpdateCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(117)))));
			this.btnUpdateCategory.Location = new System.Drawing.Point(603, 198);
			this.btnUpdateCategory.Name = "btnUpdateCategory";
			this.btnUpdateCategory.Size = new System.Drawing.Size(143, 45);
			this.btnUpdateCategory.TabIndex = 11;
			this.btnUpdateCategory.Text = "Güncelle";
			this.btnUpdateCategory.UseVisualStyleBackColor = true;
			this.btnUpdateCategory.Click += new System.EventHandler(this.btnUpdateCategory_Click);
			// 
			// btnRemoveCategory
			// 
			this.btnRemoveCategory.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btnRemoveCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(117)))));
			this.btnRemoveCategory.Location = new System.Drawing.Point(422, 198);
			this.btnRemoveCategory.Name = "btnRemoveCategory";
			this.btnRemoveCategory.Size = new System.Drawing.Size(143, 45);
			this.btnRemoveCategory.TabIndex = 10;
			this.btnRemoveCategory.Text = "Kategori Sil";
			this.btnRemoveCategory.UseVisualStyleBackColor = true;
			this.btnRemoveCategory.Click += new System.EventHandler(this.btnRemoveCategory_Click);
			// 
			// btnCreateCategory
			// 
			this.btnCreateCategory.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btnCreateCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(117)))));
			this.btnCreateCategory.Location = new System.Drawing.Point(247, 198);
			this.btnCreateCategory.Name = "btnCreateCategory";
			this.btnCreateCategory.Size = new System.Drawing.Size(143, 45);
			this.btnCreateCategory.TabIndex = 9;
			this.btnCreateCategory.Text = "Yeni Kategori";
			this.btnCreateCategory.UseVisualStyleBackColor = true;
			this.btnCreateCategory.Click += new System.EventHandler(this.btnCreateCategory_Click);
			// 
			// txtCategoryTitle
			// 
			this.txtCategoryTitle.BackColor = System.Drawing.Color.White;
			this.txtCategoryTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCategoryTitle.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txtCategoryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(117)))));
			this.txtCategoryTitle.Location = new System.Drawing.Point(158, 124);
			this.txtCategoryTitle.Name = "txtCategoryTitle";
			this.txtCategoryTitle.Size = new System.Drawing.Size(673, 28);
			this.txtCategoryTitle.TabIndex = 5;
			// 
			// txtCategoryId
			// 
			this.txtCategoryId.BackColor = System.Drawing.Color.White;
			this.txtCategoryId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.txtCategoryId.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.txtCategoryId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(117)))));
			this.txtCategoryId.Location = new System.Drawing.Point(158, 85);
			this.txtCategoryId.Name = "txtCategoryId";
			this.txtCategoryId.Size = new System.Drawing.Size(673, 28);
			this.txtCategoryId.TabIndex = 4;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(70, 124);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(65, 24);
			this.label3.TabIndex = 1;
			this.label3.Text = "Başlık:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(35, 89);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(109, 24);
			this.label2.TabIndex = 0;
			this.label2.Text = "Kategori ID:";
			// 
			// button4
			// 
			this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button4.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button4.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button4.Location = new System.Drawing.Point(17, 201);
			this.button4.Name = "button4";
			this.button4.Size = new System.Drawing.Size(197, 47);
			this.button4.TabIndex = 3;
			this.button4.Text = "Giderler";
			this.button4.UseVisualStyleBackColor = false;
			this.button4.Click += new System.EventHandler(this.button4_Click);
			// 
			// button3
			// 
			this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button3.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button3.Location = new System.Drawing.Point(17, 143);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(197, 50);
			this.button3.TabIndex = 2;
			this.button3.Text = "Faturalar";
			this.button3.UseVisualStyleBackColor = false;
			this.button3.Click += new System.EventHandler(this.button3_Click);
			// 
			// btnBanksForm
			// 
			this.btnBanksForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.btnBanksForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBanksForm.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btnBanksForm.ForeColor = System.Drawing.Color.LavenderBlush;
			this.btnBanksForm.Location = new System.Drawing.Point(17, 88);
			this.btnBanksForm.Name = "btnBanksForm";
			this.btnBanksForm.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.btnBanksForm.Size = new System.Drawing.Size(197, 47);
			this.btnBanksForm.TabIndex = 1;
			this.btnBanksForm.Text = "Bankalar";
			this.btnBanksForm.UseVisualStyleBackColor = false;
			this.btnBanksForm.Click += new System.EventHandler(this.btnBanksForm_Click);
			// 
			// btnCategoriesForm
			// 
			this.btnCategoriesForm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.btnCategoriesForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCategoriesForm.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.btnCategoriesForm.ForeColor = System.Drawing.Color.LavenderBlush;
			this.btnCategoriesForm.Location = new System.Drawing.Point(17, 27);
			this.btnCategoriesForm.Name = "btnCategoriesForm";
			this.btnCategoriesForm.Size = new System.Drawing.Size(197, 50);
			this.btnCategoriesForm.TabIndex = 0;
			this.btnCategoriesForm.Text = "Kategoriler";
			this.btnCategoriesForm.UseVisualStyleBackColor = false;
			this.btnCategoriesForm.Click += new System.EventHandler(this.btnCategoriesForm_Click);
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.panel2.Controls.Add(this.label1);
			this.panel2.Location = new System.Drawing.Point(-6, -1);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(1160, 52);
			this.panel2.TabIndex = 6;
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Swis721 BlkCn BT", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label1.Location = new System.Drawing.Point(27, 12);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(117, 27);
			this.label1.TabIndex = 2;
			this.label1.Text = "Kategoriler";
			// 
			// button5
			// 
			this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button5.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button5.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button5.Location = new System.Drawing.Point(17, 261);
			this.button5.Name = "button5";
			this.button5.Size = new System.Drawing.Size(197, 50);
			this.button5.TabIndex = 4;
			this.button5.Text = "Banka Hareketleri";
			this.button5.UseVisualStyleBackColor = false;
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(233)))));
			this.panel1.Controls.Add(this.button8);
			this.panel1.Controls.Add(this.button7);
			this.panel1.Controls.Add(this.button6);
			this.panel1.Controls.Add(this.button5);
			this.panel1.Controls.Add(this.button4);
			this.panel1.Controls.Add(this.button3);
			this.panel1.Controls.Add(this.btnBanksForm);
			this.panel1.Controls.Add(this.btnCategoriesForm);
			this.panel1.Location = new System.Drawing.Point(1, 55);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(230, 516);
			this.panel1.TabIndex = 7;
			// 
			// button8
			// 
			this.button8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(177)))), ((int)(((byte)(194)))));
			this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button8.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.button8.ForeColor = System.Drawing.Color.LavenderBlush;
			this.button8.Location = new System.Drawing.Point(17, 431);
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
			this.button7.Location = new System.Drawing.Point(17, 377);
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
			this.button6.Location = new System.Drawing.Point(17, 323);
			this.button6.Name = "button6";
			this.button6.Size = new System.Drawing.Size(197, 46);
			this.button6.TabIndex = 5;
			this.button6.Text = "Dashboard";
			this.button6.UseVisualStyleBackColor = false;
			this.button6.Click += new System.EventHandler(this.button6_Click);
			// 
			// FrmCategory
			// 
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(233)))));
			this.ClientSize = new System.Drawing.Size(1154, 583);
			this.Controls.Add(this.panel4);
			this.Controls.Add(this.panel3);
			this.Controls.Add(this.panel2);
			this.Controls.Add(this.panel1);
			this.ForeColor = System.Drawing.Color.Black;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Name = "FrmCategory";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Kategori Formu";
			this.Load += new System.EventHandler(this.FrmCategory_Load);
			this.panel4.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.panel3.ResumeLayout(false);
			this.panel3.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion
		private System.Windows.Forms.Panel panel4;
		private System.Windows.Forms.Panel panel3;
		private System.Windows.Forms.Button btnUpdateCategory;
		private System.Windows.Forms.Button btnRemoveCategory;
		private System.Windows.Forms.Button btnCreateCategory;
		private System.Windows.Forms.TextBox txtCategoryTitle;
		private System.Windows.Forms.TextBox txtCategoryId;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button button4;
		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button btnBanksForm;
		private System.Windows.Forms.Button btnCategoriesForm;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button button5;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Button button8;
		private System.Windows.Forms.Button button7;
		private System.Windows.Forms.Button button6;
		private System.Windows.Forms.DataGridView dataGridView1;
	}
}