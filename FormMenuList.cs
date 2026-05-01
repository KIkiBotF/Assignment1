using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment1
{
    public partial class FormMenuList : Form
    {
        public FormMenuList()
        {
            InitializeComponent();
        }

        private void FormMenuList_Load(object sender, EventArgs e)
        {

        }

        private void btnGetFood_Click(object sender, EventArgs e)
        {
            lstFoodItem.Items.Clear();

            if (chkAppetizers.Checked)
                lstFoodItem.Items.Add(chkAppetizers.Text);

            if (chkBurger.Checked)
                lstFoodItem.Items.Add(chkBurger.Text);

            if (chkSalad.Checked)
                lstFoodItem.Items.Add(chkSalad.Text);

            if (chkButtonBurger.Checked)
                lstFoodItem.Items.Add(chkButtonBurger.Text);

            if (chkDessert.Checked)
                lstFoodItem.Items.Add(chkDessert.Text);
        }

        private void btnGetHot_Click(object sender, EventArgs e)
        {
            lstHotDrink.Items.Clear();

            foreach (var item in clbHotDrinks.CheckedItems)
            {
                lstHotDrink.Items.Add(item);
            }
        }

        private void btnGetIced_Click(object sender, EventArgs e)
        {
            lstIcedDrink.Items.Clear();

            foreach (var item in clbIcedDrinks.CheckedItems)
            {
                lstIcedDrink.Items.Add(item);
            }
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
           FormCheckOut checkout = new FormCheckOut();
           checkout.Show();
            this.Hide();
        }

        private void grpIced_Enter(object sender, EventArgs e)
        {

        }
    }
}
