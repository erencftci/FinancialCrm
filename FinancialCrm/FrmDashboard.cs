using FinancialCrm.Models;
using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
namespace FinancialCrm
{
	public partial class FrmDashboard : Form
	{
		public FrmDashboard()
		{
			InitializeComponent();
		}
		FinancialCrmDbEntities1 db = new FinancialCrmDbEntities1();
		int count = 0;
		private void panel2_Paint(object sender, PaintEventArgs e)
		{

		}

		private void panel5_Paint(object sender, PaintEventArgs e)
		{

		}

		private void panel3_Paint(object sender, PaintEventArgs e)
		{

		}

		private void groupBox1_Enter(object sender, EventArgs e)
		{

		}

		private void panel4_Paint(object sender, PaintEventArgs e)
		{

		}

		private void panel1_Paint(object sender, PaintEventArgs e)
		{

		}

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void lblTotalBalance_Click(object sender, EventArgs e)
		{

		}

		private void FrmDashboard_Load(object sender, EventArgs e)
		{
			var totalBalance = db.Banks.Sum(x => x.BankBalance);
			lblTotalBalance.Text = totalBalance.ToString()+" ₺";

			var lastBankProcessAmount=db.BankProcesses.OrderByDescending(x=>x.ProcessDate).Take(1).Select(y=>y.Amount).FirstOrDefault();
			lblLastBankProcessAmount.Text = lastBankProcessAmount.ToString() + " ₺";

			//Chart 1 Kodları 
			var bankData = db.Banks.Select(x => new
			{
				x.BankTitle,
				x.BankBalance
			}).ToList();
			chart1.Series.Clear();
			var series = chart1.Series.Add("Gelen Para");
			foreach(var item in bankData)
			{
				series.Points.AddXY(item.BankTitle, item.BankBalance);
			}

			//Chart 2 Kodları 

			var billData=db.Bills.Select(x=>new
			{
				x.BillTitle,
				x.BillAmount
			}).ToList();
			chart2.Series.Clear();
			var series2 = chart2.Series.Add("Faturalar");
			series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Area;
			foreach (var item in billData)
			{
				series2.Points.AddXY(item.BillTitle, item.BillAmount);
			}
		}

		private void timer1_Tick(object sender, EventArgs e)
		{
			count++;
			if(count%4==1)
			{
				var elektrikFaturasi= db.Bills.Where(x => x.BillTitle == "Elektrik Faturası").Select(y => y.BillAmount).FirstOrDefault();
				lblBillTitle.Text = "Elektrik Faturası";
				lblBillAmount.Text=elektrikFaturasi.ToString()+" ₺";
			}

			if (count % 4 == 2)
			{
				var elektrikFaturasi = db.Bills.Where(x => x.BillTitle == "Doğalgaz Faturası").Select(y => y.BillAmount).FirstOrDefault();
				lblBillTitle.Text = "Doğalgaz Faturası";
				lblBillAmount.Text = elektrikFaturasi.ToString() + " ₺";
			}

			if (count % 4 == 3)
			{
				var elektrikFaturasi = db.Bills.Where(x => x.BillTitle == "Su Faturası").Select(y => y.BillAmount).FirstOrDefault();
				lblBillTitle.Text = "Su Faturası";
				lblBillAmount.Text = elektrikFaturasi.ToString() + " ₺";
			}

			if (count % 4 == 0)
			{
				var elektrikFaturasi = db.Bills.Where(x => x.BillTitle == "İnternet Faturası").Select(y => y.BillAmount).FirstOrDefault();
				lblBillTitle.Text = "İnternet Faturası";
				lblBillAmount.Text = elektrikFaturasi.ToString() + " ₺";
			}

		}

		private void lblLastBankProcessAmount_Click(object sender, EventArgs e)
		{

		}

		private void label3_Click(object sender, EventArgs e)
		{

		}

		private void label5_Click(object sender, EventArgs e)
		{

		}

		private void button2_Click(object sender, EventArgs e)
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

		private void button8_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		private void btnBillForm2_Click(object sender, EventArgs e)
		{
			FrmSpending frm = new FrmSpending();
			frm.Show();
			this.Hide();
		}

		private void chart1_Click(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{
			FrmCategory frm = new FrmCategory();
			frm.Show();
			this.Hide();
		}
	}
}
