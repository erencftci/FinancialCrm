using FinancialCrm.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace FinancialCrm
{
	public partial class FrmCategory : Form
	{
		public FrmCategory()
		{
			InitializeComponent();
		}

		FinancialCrmDbEntities1 db= new FinancialCrmDbEntities1();
		private void panel3_Paint(object sender, PaintEventArgs e)
		{

		}

		private void FrmCategory_Load(object sender, EventArgs e)
		{
			var values = db.Categories.Select(x => new
			{
				x.CategoryId,
				x.CategoryName
			}).ToList();

			
			dataGridView1.DataSource=values;
		}

		private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void btnCreateCategory_Click(object sender, EventArgs e)
		{
			Categories categories = new Categories();
			categories.CategoryName = txtCategoryTitle.Text;
			db.Categories.Add(categories);
			db.SaveChanges();
			var values = db.Categories.Select(x => new
			{
				x.CategoryId,
				x.CategoryName
			}).ToList();


			dataGridView1.DataSource = values;
		}

		private void btnRemoveCategory_Click(object sender, EventArgs e)
		{
			int id=int.Parse(txtCategoryId.Text);
			var removeValue = db.Categories.Find(id);
			db.Categories.Remove(removeValue);
			db.SaveChanges();

			var values = db.Categories.Select(x => new
			{
				x.CategoryId,
				x.CategoryName
			}).ToList();


			dataGridView1.DataSource = values;
		}

		private void btnUpdateCategory_Click(object sender, EventArgs e)
		{
			int id = int.Parse(txtCategoryId.Text);
			var updateValue = db.Categories.Find(id);
			updateValue.CategoryName = txtCategoryTitle.Text;
			updateValue.CategoryId = id;
			db.SaveChanges();

			var values = db.Categories.Select(x => new
			{
				x.CategoryId,
				x.CategoryName
			}).ToList();


			dataGridView1.DataSource = values;
		}

		private void btnBanksForm_Click(object sender, EventArgs e)
		{
			FrmBanks frm = new FrmBanks();
			frm.Show();
			this.Hide();
		}

		private void button3_Click(object sender, EventArgs e)
		{
			FrmBilling frm = new FrmBilling();
			frm.Show();
			this.Hide();
		}

		private void button6_Click(object sender, EventArgs e)
		{
			FrmDashboard frm = new FrmDashboard();
			frm.Show();
			this.Hide();
		}

		private void button8_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnCategoriesForm_Click(object sender, EventArgs e)
		{

		}

		private void button4_Click(object sender, EventArgs e)
		{
			FrmSpending frm = new FrmSpending();
			frm.Show();
			this.Hide();
		}
	}
}
