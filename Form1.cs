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
    public partial class Form1 : Form
    {
        // ✅ ADDED VARIABLES (using Resources instead of file path)
        int index = 0;
        Image[] images = {
            Properties.Resources.cafe1,
            Properties.Resources.cafe2,
            Properties.Resources.cafe3
        };

        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            picCafe.Image = images[index];
        }

        private void btnNextImage_Click_1(object sender, EventArgs e)
        {
            index++;
            if (index >= images.Length)
                index = 0;

            picCafe.Image = images[index];
        }

        private void btnPrevImage_Click_1(object sender, EventArgs e)
        {
            index--;
            if (index < 0)
                index = images.Length - 1;

            picCafe.Image = images[index];
        }

        private void btnChangeColor_Click_1(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(
                rnd.Next(256),
                rnd.Next(256),
                rnd.Next(256)
            );
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            FormMenuList menu = new FormMenuList();
            menu.Show();
            this.Hide();
        }
    }
}