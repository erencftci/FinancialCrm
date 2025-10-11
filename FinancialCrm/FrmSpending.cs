using FinancialCrm.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace FinancialCrm
{
	public partial class FrmSpending : Form
	{
		public FrmSpending()
		{
			InitializeComponent();
		}
		int count = 0;
		FinancialCrmDbEntities1 db =new FinancialCrmDbEntities1();
		private void textBox1_TextChanged(object sender, EventArgs e)
		{

		}

		private void label7_Click(object sender, EventArgs e)
		{

		}

		private void textBox4_TextChanged(object sender, EventArgs e)
		{

		}

		private void label5_Click(object sender, EventArgs e)
		{

		}

		private void label6_Click(object sender, EventArgs e)
		{

		}

		private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void lblLast30Spends_Click(object sender, EventArgs e)
		{

		}

		private void FrmSpending_Load(object sender, EventArgs e)
		{
			var thirtyDaysAgo = DateTime.Now.AddDays(-30);
			var totalBalance = db.Spendings
				.Where(x => x.SpendingDate >= thirtyDaysAgo)
				.Sum(x => (decimal?)x.SpendingAmount) ?? 0;
			lblLast30Spends.Text = totalBalance.ToString("N2") + " ₺";


			var lastSpending = db.Spendings.OrderByDescending(x => x.SpendingDate).FirstOrDefault();
			lblLastSpendAmount.Text = lastSpending.SpendingAmount + " ₺";

			var categories = db.Categories
	   .Select(c => new
	   {
		   c.CategoryId,
		   c.CategoryName
	   })
	   .ToList();

			cmbCategory.DataSource = categories;
			cmbCategory.DisplayMember = "CategoryName";
			cmbCategory.ValueMember = "CategoryId";
			cmbCategory.SelectedIndex = -1;

		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			// Tüm kategorileri ve her birinin toplam harcamasını al
			var categories = db.Categories
				.Select(c => new
				{
					c.CategoryId,
					c.CategoryName,
					TotalSpending = db.Spendings
						.Where(s => s.CategoryId == c.CategoryId)
						.Sum(s => (decimal?)s.SpendingAmount) ?? 0
				})
				.ToList();

			if (categories.Count == 0)
			{
				lblCategoryName.Text = "Kategori Yok";
				lblTotalCategorySpend.Text = "0 ₺";
				return;
			}

			// Kategoriler arasında sırayla dolaş
			var index = count % categories.Count;

			// Şu anki kategoriyi al
			var selectedCategory = categories[index];

			// Label'lara yazdır
			lblCategoryName.Text = selectedCategory.CategoryName;
			lblTotalCategorySpend.Text = selectedCategory.TotalSpending.ToString("N2") + " ₺";

			// Bir sonraki tick'te diğer kategoriye geç
			count++;
		}

		private void btnListSpend_Click(object sender, EventArgs e)
		{
			var values = db.Spendings.Select(x => new {
				x.SpendingId,
				x.SpendingTitle,
				x.SpendingAmount,
				x.SpendingDate
			}).ToList();
			dataGridView1.DataSource = values;
		}

		private void btnCreateSpend_Click(object sender, EventArgs e)
		{
			Spendings spendings = new Spendings();

			// Tarih ve tutar
			spendings.SpendingDate = DateTime.Parse(txtSpendDate.Text);
			spendings.SpendingTitle = txtSpendTitle.Text;
			spendings.SpendingAmount = decimal.Parse(txtSpendAmount.Text);
			// Kategori ID ataması (ComboBox.SelectedValue)
			spendings.CategoryId = (int)cmbCategory.SelectedValue;
			// Veritabanına ekle
			db.Spendings.Add(spendings);
			db.SaveChanges();

			MessageBox.Show("Harcamayı eklediniz!");

		}

		private void btnRemoveSpend_Click(object sender, EventArgs e)
		{
			int id = int.Parse(txtSpendId.Text);

			var removeValue = db.Spendings.Find(id);
			db.Spendings.Remove(removeValue);
			db.SaveChanges();
		}

		private void btnUpdateSpend_Click(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{
			FrmCategory frm = new FrmCategory();
			frm.Show();
			this.Hide();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			FrmBanks frm = new FrmBanks();
			frm.Show();
			this.Hide();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			FrmBilling frmBilling = new FrmBilling();
			frmBilling.Show();
			this.Hide();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			FrmDashboard frmDashboard = new FrmDashboard();
			frmDashboard.Show();
			this.Hide();
		}

		private void button8_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
