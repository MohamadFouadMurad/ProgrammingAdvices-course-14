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
    public partial class frmDrawing : Form
    {
        public frmDrawing()
        {
            InitializeComponent();
        }

        private void frmDrawing_Load(object sender, PaintEventArgs e)
        {
            Color Black = Color.FromArgb(255, 0, 0, 0);
            Pen pen = new Pen(Black, 10);

            //pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Square;

            //e.Graphics.DrawLine(pen, 100, 100, 100, 200);
            //e.Graphics.DrawEllipse(pen, 100, 100, 100, 100);
            //e.Graphics.DrawRectangle(pen, 100, 200, 100, 100);


            e.Graphics.DrawLine(pen, 500, 100, 700, 500);
            e.Graphics.DrawLine(pen, 500, 100, 300, 500);
            e.Graphics.DrawLine(pen, 150, 250, 850, 250);
            e.Graphics.DrawLine(pen, 150, 250, 700, 500);
            e.Graphics.DrawLine(pen, 850, 250, 300, 500);
        }
    }
}
