using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _09_DateTime_Controls
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(dateTimePicker1.Value.ToShortDateString());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(dateTimePicker1.Value.ToLongDateString());
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            label1.Text = dateTimePicker1.Text + Environment.NewLine;
            label1.Text += dateTimePicker1.Value.ToString("dd/MM/yyyy") + Environment.NewLine;
            label1.Text += dateTimePicker1.Value.ToString("yyyy/MM/dd") + Environment.NewLine;
            label1.Text += dateTimePicker1.Value.ToString("ddd/MMM/yyyy") + Environment.NewLine;
            label1.Text += dateTimePicker1.Value.ToString("dddd , dd-MMM-yyyy") + Environment.NewLine;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (Form frm = new frmMonthCalandar())
            {
                frm.ShowDialog();
            }

            this.Close();
        }
    }
}
