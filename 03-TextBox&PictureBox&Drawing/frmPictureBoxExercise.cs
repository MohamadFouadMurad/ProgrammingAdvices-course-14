using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03_TextBox_PictureBox_Drawing
{
    public partial class frmPictureBoxExercise : Form
    {
        public frmPictureBoxExercise()
        {
            InitializeComponent();
        }

        private void UpdateImageAndTitle(string itemName)
        {
            switch (itemName)
            {
            case "Boy":
                    pbImage.Image = Properties.Resources.Boy;
                    break;  
            case "Girl":
                    pbImage.Image = Properties.Resources.Girl;
                    break;
            case "Book":
                    pbImage.Image = Properties.Resources.Book;
                    break;
            case "Pen":
                    pbImage.Image = Properties.Resources.Pen;
                    break;
            }

            lblTitle.Text = itemName;
        }

        private void frmPictureBoxExercise_Load(object sender, EventArgs e)
        {
            rbBoy.Checked = true;
        }

        private void rbChecked(object sender, EventArgs e)
        {
            RadioButton rb = (RadioButton)sender;

            UpdateImageAndTitle(rb.Tag.ToString());
        }
    }
}
