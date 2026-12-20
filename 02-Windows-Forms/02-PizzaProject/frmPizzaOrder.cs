using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02_PizzaProject
{
    public partial class frmPizzaOrder : Form
    {
        public frmPizzaOrder()
        {
            InitializeComponent();
        }

        private void SetOrderControlsEnabled( bool isEnabled)
        {
            gbPizzaSize.Enabled = isEnabled;
            gbCrustType.Enabled = isEnabled;
            gbToppings.Enabled = isEnabled;
            gbWhereToEat.Enabled = isEnabled;
            btnOrderPizza.Enabled = isEnabled;
            nudQuantity.Enabled = isEnabled;
        }

        private bool ConfirmAction(string Message,string Title)
        {
            return MessageBox.Show(Message, Title, MessageBoxButtons.OKCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK;
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (ConfirmAction("Are you sure?", "Confirm Order"))
            {
                MessageBox.Show("Order confirmed!", "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SetOrderControlsEnabled(false);
            }
        }

        private void ResetForm()
        {
            rbMediumSize.Checked = true;
            rbThinCrust.Checked = true;
            rbEatIn.Checked = true;
            chkExtraCheese.Checked = false;
            chkOnion.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkTomatoes.Checked = false;
            chkGreenPeppers.Checked = false;
            nudQuantity.Value = 1;
            lblDiscounts.Visible = false;
            SetOrderControlsEnabled(true);
            UpdateSizeLabel();
            UpdateCrustLabel();
            UpdateToppingsLabel();
            UpdateWhereToEatLabel();
            UpdateQuantityLabel();
        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            if (ConfirmAction("Are you sure you want to reset the form?", "Confirm Reset"))
            {
                ResetForm();
                MessageBox.Show("Form reset!", "Form Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void frmPizzaOrder_Load(object sender, EventArgs e)
        {
            ResetForm();
        }

        private double CalculateSizePrice()
        {
            if(rbSmallSize.Checked)
            {
                return Convert.ToDouble(rbSmallSize.Tag);
            }
            else if (rbMediumSize.Checked)
            {
                return Convert.ToDouble(rbMediumSize.Tag);
            }
            else if (rbLargeSize.Checked)
            {
                return Convert.ToDouble(rbLargeSize.Tag);
            }
            else
            {
                return 0;
            }
        }

        private double CalculateCrustPrice()
        {
            if (rbThinCrust.Checked)
            {
                return Convert.ToDouble(rbThinCrust.Tag);
            }
            else if (rbThickCrust.Checked)
            {
                return Convert.ToDouble(rbThickCrust.Tag);
            }
            else
            {
                return 0;
            }
        }

        private double CalculateToppingsPrice()
        {
            double toppingsPrice = 0;
            if (chkExtraCheese.Checked)
            {
                toppingsPrice += Convert.ToDouble(chkExtraCheese.Tag);
            }
            if (chkOnion.Checked)
            {
                toppingsPrice += Convert.ToDouble(chkOnion.Tag);
            }
            if (chkMushrooms.Checked)
            {
                toppingsPrice += Convert.ToDouble(chkMushrooms.Tag);
            }
            if (chkOlives.Checked)
            {
                toppingsPrice += Convert.ToDouble(chkOlives.Tag);
            }
            if (chkTomatoes.Checked)
            {
                toppingsPrice += Convert.ToDouble(chkTomatoes.Tag);
            }
            if (chkGreenPeppers.Checked)
            {
                toppingsPrice += Convert.ToDouble(chkGreenPeppers.Tag);
            }
            return toppingsPrice;
        }

        private double CalculateSubTotalPrice()
        {
            return  ( CalculateSizePrice() + CalculateCrustPrice() + CalculateToppingsPrice() ) * Convert.ToDouble(nudQuantity.Value);
        }

        private double CalculateDiscountedRate()
        {
            if(nudQuantity.Value >= 9)
            {
                return 0.50;
            }

            if(nudQuantity.Value >= 6)
            {
                return 0.35;
            }
            
            if(nudQuantity.Value >= 3)
            {
                return 0.10;
            }
                return 0;
        }

        private double CalculateTotalPrice()
        {
            double SubTotal = CalculateSubTotalPrice();
            double DiscountedRate = CalculateDiscountedRate();
            return SubTotal - (SubTotal * DiscountedRate);
        }

        private void UpdateTotalPriceLabel()
        {
            lblTotalPrice.Text = $"${CalculateTotalPrice():0.00}";
        }

        private void UpdateSizeLabel()
        {
            if (rbSmallSize.Checked)
            {
                lblChosenSize.Text = "Small";
            }
            else if (rbMediumSize.Checked)
            {
                lblChosenSize.Text = "Medium";
            }
            else
            {
                lblChosenSize.Text = "Large";
            }

            UpdateTotalPriceLabel();
        }

        private void UpdateCrustLabel()
        {
            if (rbThinCrust.Checked)
            {
                lblChosenCrust.Text = "Thin";
            }
            else
            {
                lblChosenCrust.Text = "Thick";
            }

            UpdateTotalPriceLabel();
        }

        private void UpdateToppingsLabel()
        {
            string Toppings = "";

            if (chkExtraCheese.Checked)
            {
                Toppings += "Extra Cheese, ";
            }
            if (chkOnion.Checked)
            {
                Toppings += "Onion, ";
            }
            if (chkMushrooms.Checked)
            {
                Toppings += "Mushrooms, ";
            }
            if (chkOlives.Checked)
            {
                Toppings += "Olives, ";
            }
            if (chkTomatoes.Checked)
            {
                Toppings += "Tomatoes, ";
            }
            if (chkGreenPeppers.Checked)
            {
                Toppings += "Green Peppers, ";
            }

            if (Toppings.Length > 0)
            {
                Toppings = Toppings.Substring(0, Toppings.Length - 2);
            }
            else
            {
                Toppings = "No Toppings";
            }

            lblChosenToppings.Text = Toppings;

            UpdateTotalPriceLabel();
        }

        private void UpdateWhereToEatLabel()
        { 
            lblChosenWhereToEat.Text = rbEatIn.Checked ? "Eat In" : "Take Out";
        }

        private void Size_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSizeLabel();
        }

        private void Crust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrustLabel();
        }

        private void WhereToEat_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEatLabel();
        }

        private void Toppings_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsLabel();
        }

        private void UpdateQuantityLabel()
        {
            lblChosenQuantity.Text = nudQuantity.Value.ToString();
            UpdateTotalPriceLabel();
        }

        private void UpdateDiscountLabel()
        {
            double DiscountedRate = CalculateDiscountedRate();

            if (DiscountedRate > 0)
            {
                lblDiscounts.Visible = true;
                lblDiscounts.Text = $"{DiscountedRate * 100}% OFF";
            }
            else
            {
                lblDiscounts.Visible = false;
            }
        }

        private void nudQuantityNumber_ValueChanged(object sender, EventArgs e)
        {
            UpdateQuantityLabel();
            UpdateDiscountLabel();
        }

        private void btnShowDiscounts_Click(object sender, EventArgs e)
        {
            using (frmDiscounts frm = new frmDiscounts())
            {
                frm.ShowDialog();
            }
        }
    }
}