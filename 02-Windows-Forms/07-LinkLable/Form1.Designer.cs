namespace _07_LinkLable
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cbInstructor = new System.Windows.Forms.ComboBox();
            this.pbInstructor = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.llWebSite = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pbInstructor)).BeginInit();
            this.SuspendLayout();
            // 
            // cbInstructor
            // 
            this.cbInstructor.FormattingEnabled = true;
            this.cbInstructor.Items.AddRange(new object[] {
            "Dr.Abu had-houd",
            "Youtube",
            "AI(gemini)"});
            this.cbInstructor.Location = new System.Drawing.Point(222, 58);
            this.cbInstructor.Name = "cbInstructor";
            this.cbInstructor.Size = new System.Drawing.Size(281, 21);
            this.cbInstructor.TabIndex = 0;
            this.cbInstructor.SelectedIndexChanged += new System.EventHandler(this.cbInstructor_SelectedIndexChanged);
            // 
            // pbInstructor
            // 
            this.pbInstructor.Image = global::_07_LinkLable.Properties.Resources.AbuHadhoud;
            this.pbInstructor.Location = new System.Drawing.Point(222, 115);
            this.pbInstructor.Name = "pbInstructor";
            this.pbInstructor.Size = new System.Drawing.Size(279, 208);
            this.pbInstructor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbInstructor.TabIndex = 1;
            this.pbInstructor.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(222, 360);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(222, 402);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Link:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(289, 363);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(109, 17);
            this.lblName.TabIndex = 4;
            this.lblName.Text = "Dr.Abu had-houd";
            // 
            // llWebSite
            // 
            this.llWebSite.AutoSize = true;
            this.llWebSite.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llWebSite.Location = new System.Drawing.Point(280, 402);
            this.llWebSite.Name = "llWebSite";
            this.llWebSite.Size = new System.Drawing.Size(132, 17);
            this.llWebSite.TabIndex = 5;
            this.llWebSite.TabStop = true;
            this.llWebSite.Tag = "https://programmingadvices.com";
            this.llWebSite.Text = "ProgrammingAdvices";
            this.llWebSite.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llWebSite_LinkClicked);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.llWebSite);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbInstructor);
            this.Controls.Add(this.cbInstructor);
            this.Name = "Form1";
            this.Text = "LinkLabel";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbInstructor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbInstructor;
        private System.Windows.Forms.PictureBox pbInstructor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.LinkLabel llWebSite;
    }
}

