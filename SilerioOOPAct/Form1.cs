using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SilerioOOPAct
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            CenterPanel();
            this.Resize += (s, e) => CenterPanel();
        }

        private void CenterPanel()
        {
            groupBox1.Left = (this.ClientSize.Width - groupBox1.Width)/2;
            groupBox1.Top = (this.ClientSize.Height - groupBox1.Height)/2;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnCompute_Click(object sender, EventArgs e)
        {
            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
           
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            
        }

        private void btnCompute_Click_1(object sender, EventArgs e)
        {
            int quantity;
            double price, cash;

            if (!int.TryParse(txbQuantity.Text, out quantity) ||
                    !double.TryParse(txbPrice.Text, out price) ||
                            !double.TryParse(txbCash.Text, out cash))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            double total = quantity * price;
            double change = cash - total;

            lbTA.Text = "" + total.ToString("N2");
            lbChange.Text = "" + change.ToString("N2");

            if (cash < total)
            {
                MessageBox.Show("Cash received is not enough.");
                return;
            }

            string receipt =
                "Name: " + txbName.Text + "\n" +
                "Date: " + dtpDate.Value.ToString("MM/dd/yyyy") + "\n" +
                "--------------------------------\n" +
                "Product: " + txbPName.Text + "\n" +
                "Quantity: " + quantity + "\n" +
                "Price: " + price.ToString("N2") + "\n" +
                "--------------------------------\n" +
                "Total Amount: " + total.ToString("N2") + "\n" +
                "Cash Received: " + cash.ToString("N2") + "\n" +
                "Change: " + change.ToString("N2");
            MessageBox.Show(receipt, "Receipt Information");
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txbName.Clear();
            txbPName.Clear();
            txbQuantity.Clear();
            txbPrice.Clear();
            txbCash.Clear();

            lbTA.Text = "0.00";
            lbChange.Text = "0.00";

            txbName.Focus();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
