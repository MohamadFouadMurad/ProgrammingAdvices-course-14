using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _07_LinkLable
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbInstructor.SelectedIndex = 0;
        }

        private void cbInstructor_SelectedIndexChanged(object sender, EventArgs e)
        {
            llWebSite.LinkVisited = false;

            switch (cbInstructor.Text)
            {
                case "Dr.Abu had-houd":
                    pbInstructor.Image = Properties.Resources.AbuHadhoud;
                    lblName.Text = "Dr.Abu had-houd";
                    llWebSite.Text = "ProgrammingAdvices";
                    llWebSite.Tag = "https://programmingadvices.com";
                    break;

                case "Youtube":
                    pbInstructor.Image = Properties.Resources.YoutubeLogo;
                    lblName.Text = "Youtube";
                    llWebSite.Text = "Youtube";
                    llWebSite.Tag = "https://www.youtube.com/";
                    break;

                case "AI(gemini)":
                    pbInstructor.Image = Properties.Resources.GeminiLogo;
                    lblName.Text = "AI(gemini)";
                    llWebSite.Text = "AI(gemini)";
                    llWebSite.Tag = "https://gemini.google.com/";
                    break;
            }
        }

        private void llWebSite_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            llWebSite.LinkVisited = true;

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = llWebSite.Tag.ToString(),
                UseShellExecute = true
            });
        }
    }
}