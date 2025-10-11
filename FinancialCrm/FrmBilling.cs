using FinancialCrm.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace FinancialCrm
{
	public partial class FrmBilling : Form
	{
		public FrmBilling()
		{
			InitializeComponent();
		}

		FinancialCrmDbEntities1 db=new FinancialCrmDbEntities1();
		private void panel2_Paint(object sender, PaintEventArgs e)
		{

		}

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void panel3_Paint(object sender, PaintEventArgs e)
		{

		}

		private void FrmBilling_Load(object sender, EventArgs e)
		{
			var values = db.Bills.ToList();
			dataGridView1.DataSource = values;

		}

		private void btnBillList_Click(object sender, EventArgs e)
		{
			var values = db.Bills.ToList();
			dataGridView1.DataSource = values;
		}

		private void btnCreateBill_Click(object sender, EventArgs e)
		{
			string title = txtBillTitle.Text;
			decimal amount=decimal.Parse(txtBillAmount.Text);
			string period=txtBillPeriod.Text;

			Bills bills = new Bills();
			bills.BillTitle = title;
			bills.BillAmount = amount;
			bills.BillPeriod = period;
			db.Bills.Add(bills);
			db.SaveChanges();
			MessageBox.Show("Ödeme başarılı şekilde sisteme eklendi.","Ödeme ve Faturalar",MessageBoxButtons.OK,MessageBoxIcon.Information);

			var values = db.Bills.ToList();
			dataGridView1.DataSource = values;
		}

		private void btnRemoveBill_Click(object sender, EventArgs e)
		{
			int id= int.Parse(txtBillId.Text);
			var removeValue = db.Bills.Find(id);
			db.Bills.Remove(removeValue);
			db.SaveChanges();

			MessageBox.Show("Ödeme başarılı şekilde sistemden silindi.", "Ödeme ve Faturalar", MessageBoxButtons.OK, MessageBoxIcon.Information);

			var values = db.Bills.ToList();
			dataGridView1.DataSource = values;
		}

		private void btnUpdateBill_Click(object sender, EventArgs e)
		{
			string title = txtBillTitle.Text;
			decimal amount = decimal.Parse(txtBillAmount.Text);
			string period = txtBillPeriod.Text;
			int id=int.Parse(txtBillId.Text);

			var values=db.Bills.Find(id);


			values.BillTitle = title;
			values.BillAmount = amount;
			values.BillPeriod = period;
			db.SaveChanges();
			MessageBox.Show("Ödeme başarılı şekilde sistemde güncellendi.", "Ödeme ve Faturalar", MessageBoxButtons.OK, MessageBoxIcon.Information);

			var values2 = db.Bills.ToList();
			dataGridView1.DataSource = values2;


		}

		private void btnBanksForm_Click(object sender, EventArgs e)
		{
			FrmBanks frm = new FrmBanks();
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

		private void button1_Click(object sender, EventArgs e)
		{
			FrmCategory frm = new FrmCategory();
			frm.Show();
			this.Hide();
		}

		private void button3_Click(object sender, EventArgs e)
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
