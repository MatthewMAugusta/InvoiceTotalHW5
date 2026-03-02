namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string customerType = txtCustomerType.Text;
            decimal subtotal = Convert.ToDecimal(txtSubtotal.Text);
            decimal discountPct = 0m;

            /*
            if (customerType == "R") || (customerType == "r")
            {
                if (subtotal >= 500) {
                    discountPct = .3m;
                }
                else if (subtotal >= 250) && (subtotal < 500) {
                    discountPct = .25m;
                }
            }
            else if (customerType == "C") || (customerType == "c")
            {
                discountPct = .2m;
            }
            else if (customerType == "T") || (customerType == "t")
            {
                if (subtotal < 500)
                {
                    discountPct = .4m;
                }
                else if (subtotal >= 500)
                {
                    discountPct = .5m;
                }
            }
            else
            {
                discountPct = .1m;
            }
            */ /*
            switch (customerType)
            {
                case "R":
                    if (subtotal >= 500)
                    {
                        discountPct = .3m;
                    }
                    else if (subtotal >= 250) && (subtotal < 500) {
                        discountPct = .25m;
                    }
                    break;
                case "C":
                    discountPct = .2m;
                    break;
                case "T":
                    if (subtotal < 500)
                    {
                        discountPct = .4m;
                    }
                    else if (subtotal >= 500)
                    {
                        discountPct = .5m;
                    }
                    break;
            }
            */
            switch (customerType)
            {
                case "R":
                    discountPct = .3m;
                    break;
                case "C":
                    discountPct = .2m;
                    break;
                case "T":
                    discountPct = .5m;
                    break;
                default:
                    discountPct = .1m;
                    break;
            }

            decimal discountAmt = subtotal * discountPct;
            decimal invoiceTotal = subtotal - discountAmt;

            txtDiscountPct.Text = discountPct.ToString("p1");
            txtDiscountAmt.Text = discountAmt.ToString("c");
            txtTotal.Text = invoiceTotal.ToString("c");

            txtCustomerType.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}