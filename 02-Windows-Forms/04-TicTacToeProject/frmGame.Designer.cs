namespace _04_TicTacToeProject
{
    partial class frmGame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGame));
            this.pbCell1 = new System.Windows.Forms.PictureBox();
            this.pbCell2 = new System.Windows.Forms.PictureBox();
            this.pbCell3 = new System.Windows.Forms.PictureBox();
            this.pbCell4 = new System.Windows.Forms.PictureBox();
            this.pbCell7 = new System.Windows.Forms.PictureBox();
            this.pbCell5 = new System.Windows.Forms.PictureBox();
            this.pbCell6 = new System.Windows.Forms.PictureBox();
            this.pbCell8 = new System.Windows.Forms.PictureBox();
            this.pbCell9 = new System.Windows.Forms.PictureBox();
            this.btnRestart = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTurn = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblWinner = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell9)).BeginInit();
            this.SuspendLayout();
            // 
            // pbCell1
            // 
            this.pbCell1.BackColor = System.Drawing.Color.Transparent;
            this.pbCell1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCell1.Image = global::_04_TicTacToeProject.Properties.Resources.Gemini_Generated_Image_b38f18128b4b5523;
            this.pbCell1.Location = new System.Drawing.Point(410, 70);
            this.pbCell1.Name = "pbCell1";
            this.pbCell1.Size = new System.Drawing.Size(90, 90);
            this.pbCell1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCell1.TabIndex = 0;
            this.pbCell1.TabStop = false;
            this.pbCell1.Tag = "?";
            this.pbCell1.Click += new System.EventHandler(this.frmGame_Click);
            // 
            // pbCell2
            // 
            this.pbCell2.BackColor = System.Drawing.Color.Transparent;
            this.pbCell2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCell2.Image = ((System.Drawing.Image)(resources.GetObject("pbCell2.Image")));
            this.pbCell2.Location = new System.Drawing.Point(520, 70);
            this.pbCell2.Name = "pbCell2";
            this.pbCell2.Size = new System.Drawing.Size(90, 90);
            this.pbCell2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCell2.TabIndex = 1;
            this.pbCell2.TabStop = false;
            this.pbCell2.Tag = "?";
            this.pbCell2.Click += new System.EventHandler(this.frmGame_Click);
            // 
            // pbCell3
            // 
            this.pbCell3.BackColor = System.Drawing.Color.Transparent;
            this.pbCell3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCell3.Image = ((System.Drawing.Image)(resources.GetObject("pbCell3.Image")));
            this.pbCell3.Location = new System.Drawing.Point(630, 70);
            this.pbCell3.Name = "pbCell3";
            this.pbCell3.Size = new System.Drawing.Size(90, 90);
            this.pbCell3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCell3.TabIndex = 2;
            this.pbCell3.TabStop = false;
            this.pbCell3.Tag = "?";
            this.pbCell3.Click += new System.EventHandler(this.frmGame_Click);
            // 
            // pbCell4
            // 
            this.pbCell4.BackColor = System.Drawing.Color.Transparent;
            this.pbCell4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCell4.Image = ((System.Drawing.Image)(resources.GetObject("pbCell4.Image")));
            this.pbCell4.Location = new System.Drawing.Point(410, 180);
            this.pbCell4.Name = "pbCell4";
            this.pbCell4.Size = new System.Drawing.Size(90, 90);
            this.pbCell4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCell4.TabIndex = 3;
            this.pbCell4.TabStop = false;
            this.pbCell4.Tag = "?";
            this.pbCell4.Click += new System.EventHandler(this.frmGame_Click);
            // 
            // pbCell7
            // 
            this.pbCell7.BackColor = System.Drawing.Color.Transparent;
            this.pbCell7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCell7.Image = ((System.Drawing.Image)(resources.GetObject("pbCell7.Image")));
            this.pbCell7.Location = new System.Drawing.Point(410, 290);
            this.pbCell7.Name = "pbCell7";
            this.pbCell7.Size = new System.Drawing.Size(90, 90);
            this.pbCell7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCell7.TabIndex = 4;
            this.pbCell7.TabStop = false;
            this.pbCell7.Tag = "?";
            this.pbCell7.Click += new System.EventHandler(this.frmGame_Click);
            // 
            // pbCell5
            // 
            this.pbCell5.BackColor = System.Drawing.Color.Transparent;
            this.pbCell5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCell5.Image = ((System.Drawing.Image)(resources.GetObject("pbCell5.Image")));
            this.pbCell5.Location = new System.Drawing.Point(520, 180);
            this.pbCell5.Name = "pbCell5";
            this.pbCell5.Size = new System.Drawing.Size(90, 90);
            this.pbCell5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCell5.TabIndex = 5;
            this.pbCell5.TabStop = false;
            this.pbCell5.Tag = "?";
            this.pbCell5.Click += new System.EventHandler(this.frmGame_Click);
            // 
            // pbCell6
            // 
            this.pbCell6.BackColor = System.Drawing.Color.Transparent;
            this.pbCell6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCell6.Image = ((System.Drawing.Image)(resources.GetObject("pbCell6.Image")));
            this.pbCell6.Location = new System.Drawing.Point(630, 180);
            this.pbCell6.Name = "pbCell6";
            this.pbCell6.Size = new System.Drawing.Size(90, 90);
            this.pbCell6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCell6.TabIndex = 6;
            this.pbCell6.TabStop = false;
            this.pbCell6.Tag = "?";
            this.pbCell6.Click += new System.EventHandler(this.frmGame_Click);
            // 
            // pbCell8
            // 
            this.pbCell8.BackColor = System.Drawing.Color.Transparent;
            this.pbCell8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCell8.Image = ((System.Drawing.Image)(resources.GetObject("pbCell8.Image")));
            this.pbCell8.Location = new System.Drawing.Point(520, 290);
            this.pbCell8.Name = "pbCell8";
            this.pbCell8.Size = new System.Drawing.Size(90, 90);
            this.pbCell8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCell8.TabIndex = 7;
            this.pbCell8.TabStop = false;
            this.pbCell8.Tag = "?";
            this.pbCell8.Click += new System.EventHandler(this.frmGame_Click);
            // 
            // pbCell9
            // 
            this.pbCell9.BackColor = System.Drawing.Color.Transparent;
            this.pbCell9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pbCell9.Image = ((System.Drawing.Image)(resources.GetObject("pbCell9.Image")));
            this.pbCell9.Location = new System.Drawing.Point(630, 290);
            this.pbCell9.Name = "pbCell9";
            this.pbCell9.Size = new System.Drawing.Size(90, 90);
            this.pbCell9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbCell9.TabIndex = 8;
            this.pbCell9.TabStop = false;
            this.pbCell9.Tag = "?";
            this.pbCell9.Click += new System.EventHandler(this.frmGame_Click);
            // 
            // btnRestart
            // 
            this.btnRestart.BackColor = System.Drawing.Color.DarkOrange;
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnRestart.FlatAppearance.BorderSize = 2;
            this.btnRestart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Orange;
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestart.ForeColor = System.Drawing.Color.White;
            this.btnRestart.Location = new System.Drawing.Point(109, 311);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(210, 32);
            this.btnRestart.TabIndex = 9;
            this.btnRestart.Text = "Restart Game";
            this.btnRestart.UseVisualStyleBackColor = false;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(140, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 40);
            this.label1.TabIndex = 10;
            this.label1.Text = "Turn";
            // 
            // lblTurn
            // 
            this.lblTurn.AutoSize = true;
            this.lblTurn.BackColor = System.Drawing.Color.Transparent;
            this.lblTurn.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTurn.ForeColor = System.Drawing.Color.OliveDrab;
            this.lblTurn.Location = new System.Drawing.Point(162, 150);
            this.lblTurn.Name = "lblTurn";
            this.lblTurn.Size = new System.Drawing.Size(87, 23);
            this.lblTurn.TabIndex = 11;
            this.lblTurn.Text = "Player 1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Gold;
            this.label3.Location = new System.Drawing.Point(140, 193);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 37);
            this.label3.TabIndex = 12;
            this.label3.Text = "Winner";
            // 
            // lblWinner
            // 
            this.lblWinner.AutoSize = true;
            this.lblWinner.BackColor = System.Drawing.Color.Transparent;
            this.lblWinner.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinner.ForeColor = System.Drawing.Color.OliveDrab;
            this.lblWinner.Location = new System.Drawing.Point(162, 247);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.Size = new System.Drawing.Size(120, 23);
            this.lblWinner.TabIndex = 13;
            this.lblWinner.Text = "In Progress";
            // 
            // frmGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::_04_TicTacToeProject.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblWinner);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblTurn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRestart);
            this.Controls.Add(this.pbCell9);
            this.Controls.Add(this.pbCell8);
            this.Controls.Add(this.pbCell6);
            this.Controls.Add(this.pbCell5);
            this.Controls.Add(this.pbCell7);
            this.Controls.Add(this.pbCell4);
            this.Controls.Add(this.pbCell3);
            this.Controls.Add(this.pbCell2);
            this.Controls.Add(this.pbCell1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tic-Tac-Toe Game";
            this.Click += new System.EventHandler(this.frmGame_Click);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmGame_Paint);
            ((System.ComponentModel.ISupportInitialize)(this.pbCell1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCell9)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbCell1;
        private System.Windows.Forms.PictureBox pbCell2;
        private System.Windows.Forms.PictureBox pbCell3;
        private System.Windows.Forms.PictureBox pbCell4;
        private System.Windows.Forms.PictureBox pbCell7;
        private System.Windows.Forms.PictureBox pbCell5;
        private System.Windows.Forms.PictureBox pbCell6;
        private System.Windows.Forms.PictureBox pbCell8;
        private System.Windows.Forms.PictureBox pbCell9;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTurn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblWinner;
    }
}