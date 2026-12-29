using _04_TicTacToeProject.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _04_TicTacToeProject
{
    public partial class frmGame : Form
    {
        public frmGame()
        {
            InitializeComponent();
            Cells = new PictureBox[] { pbCell1, pbCell2, pbCell3, pbCell4, pbCell5, pbCell6, pbCell7, pbCell8, pbCell9 };
        }

        PictureBox[] Cells;
        enum enPlayer{Player1,Player2}
        enum enWinner { Player1, Player2, Draw}

        struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
        }

        enPlayer PlayerTurn = enPlayer.Player1;
        stGameStatus GameStatus;

        private void frmGame_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Color gridColor = Color.FromArgb(210, 248, 245, 255);

            using (Pen pen = new Pen(gridColor, 5))
            {
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;


                int startX = 400;
                int startY = 60;
                int cellSize = 110;
                int boardSize = cellSize * 3;

                //e.Graphics.DrawRectangle(pen, startX, startY, boardSize, boardSize);

                e.Graphics.DrawLine(pen, startX + cellSize, startY, startX + cellSize, startY + boardSize);
                e.Graphics.DrawLine(pen, startX + (cellSize * 2), startY, startX + (cellSize * 2), startY + boardSize);

                e.Graphics.DrawLine(pen, startX, startY + cellSize, startX + boardSize, startY + cellSize);
                e.Graphics.DrawLine(pen, startX, startY + (cellSize * 2), startX + boardSize, startY + (cellSize * 2));
            }

        }

        bool CheckValue(PictureBox pb1, PictureBox pb2, PictureBox pb3)
        {
            if (pb1.Tag.ToString() != "?" && pb1.Tag == pb2.Tag && pb2.Tag == pb3.Tag)
            {
                pb1.BackColor = Color.GreenYellow;
                pb2.BackColor = Color.GreenYellow;
                pb3.BackColor = Color.GreenYellow;
                return true;
            }
            return false;
        }

        bool Winner()
        {
            // Check rows
            if(CheckValue(pbCell1, pbCell2, pbCell3))
                return true;
            if (CheckValue(pbCell4, pbCell5, pbCell6))
                return true;
            if (CheckValue(pbCell7, pbCell8, pbCell9))
                return true;

            //check columns
            if (CheckValue(pbCell1, pbCell4, pbCell7))
                return true;

            if (CheckValue(pbCell2, pbCell5, pbCell8))
                return true;

            if (CheckValue(pbCell3, pbCell6, pbCell9))
                return true;



            //check diagonals
            if (CheckValue(pbCell1, pbCell5, pbCell9))
                return true;

            if (CheckValue(pbCell3, pbCell5, pbCell7))
                return true;



            // No winner found
            return false;
        }

        bool CheckDraw()
        {
            foreach (PictureBox cell in Cells)
            {
                if (cell.Tag.ToString() == "?")
                {
                    return false;
                }
            }

            return true;
        }

        void DisableCells()
        {
            foreach (PictureBox cell in Cells)
            {
                cell.Enabled = false;
            }
        }

        void CheckWinner()
        {
            if (Winner())
            {
                GameStatus.GameOver = true;
                DisableCells();
                lblTurn.Text = "Game Over";

                if (PlayerTurn == enPlayer.Player1)
                {
                    GameStatus.Winner = enWinner.Player1;
                    lblWinner.Text = "Player 1";
                    MessageBox.Show("Player 1 wins!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    GameStatus.Winner = enWinner.Player2;
                    lblWinner.Text = "Player 2";
                    MessageBox.Show("Player 2 wins!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (CheckDraw())
            {
                GameStatus.Winner = enWinner.Draw;
                GameStatus.GameOver = true;
                lblTurn.Text = "Game Over";
                lblWinner.Text = "Draw";
                DisableCells();
                MessageBox.Show("It's a draw!", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void ChangeImage(PictureBox pb)
        {
            if (pb.Tag.ToString() == "?")
            {
                switch(PlayerTurn)
                {
                    case enPlayer.Player1:
                        pb.Image = Properties.Resources.x;
                        pb.Tag = "X";
                        CheckWinner();
                        if (!GameStatus.GameOver)
                        {
                            PlayerTurn = enPlayer.Player2;
                            lblTurn.Text = "Player 2";
                        }
                        break;

                    case enPlayer.Player2:
                        pb.Image = Properties.Resources.O;
                        pb.Tag = "O";
                        CheckWinner();
                        if (!GameStatus.GameOver)
                        {
                            PlayerTurn = enPlayer.Player1;
                            lblTurn.Text = "Player 1";
                        }
                        break;
                }
            }
            else
            {
                MessageBox.Show("This cell is already occupied. Please choose another cell.", "Invalid Move", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void frmGame_Click(object sender, EventArgs e)
        {
            ChangeImage((PictureBox)sender);
        }

        void ResetCells()
        {
            foreach(PictureBox cell in Cells)
            {
                cell.Tag = "?";
                cell.Enabled = true;
                cell.BackColor = Color.Transparent;
                cell.Image = Properties.Resources.Gemini_Generated_Image_b38f18128b4b5523;
            }
        }

        void Reset()
        {
            lblTurn.Text = "Player 1";
            PlayerTurn = enPlayer.Player1;
            lblWinner.Text = "In Progress";
            GameStatus.GameOver = false;
            ResetCells();
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
           if( MessageBox.Show("The game will be restarted.", "Restart Game", MessageBoxButtons.OKCancel,MessageBoxIcon.Information,MessageBoxDefaultButton.Button2) == DialogResult.OK)
            {
                Reset();
            }
        }
    }
}