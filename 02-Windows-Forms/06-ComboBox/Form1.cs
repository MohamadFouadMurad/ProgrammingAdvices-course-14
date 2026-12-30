using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06_ComboBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.Text.ToLower())
            {
                case "pen":
                    pbImage.Image = Properties.Resources.Pen;
                    lblTitle.Text = "PEN";
                    break;
                case "boy":
                    pbImage.Image = Properties.Resources.Boy;
                    lblTitle.Text = "BOY";
                    break;
                case "girl":
                    pbImage.Image = Properties.Resources.Girl;
                    lblTitle.Text = "GIRL";
                    break;
                case "book":
                    pbImage.Image = Properties.Resources.Book;
                    lblTitle.Text = "BOOK";
                    break;
            }
        }
    }
}
