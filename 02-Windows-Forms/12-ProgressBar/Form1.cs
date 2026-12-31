using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _12_ProgressBar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= 10; i++)
            {
               Thread.Sleep(500);

               progressBar1.Value += 10;
               label1.Text = ( ( (float)progressBar1.Value / progressBar1.Maximum ) * 100) + "%";

               progressBar1.Refresh();
               label1.Refresh();

                if (progressBar1.Value == progressBar1.Maximum)
                {
                    button1.Enabled = false;
                    break;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            label1.Text = "0%";
            button1.Enabled = true;
        }
    }
}