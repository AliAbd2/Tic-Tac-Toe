using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe.Properties;

namespace Tic_Tac_Toe
{
    public partial class FrmTicTacToe : Form
    {

        enum enPlayer { Player1, Player2 };

        enum enWinner {  Player1, Player2, Draw };

        struct GameStatus
        {
            public enPlayer Player;
            public enWinner Winner;
            public int PlayTimes;
        }

        GameStatus status;

        public FrmTicTacToe()
        {
            InitializeComponent();

            pb11.Image = Resources.question_mark_96;
            pb12.Image = Resources.question_mark_96;
            pb13.Image = Resources.question_mark_96;
            pb21.Image = Resources.question_mark_96;
            pb22.Image = Resources.question_mark_96;
            pb23.Image = Resources.question_mark_96;
            pb31.Image = Resources.question_mark_96;
            pb32.Image = Resources.question_mark_96;
            pb33.Image = Resources.question_mark_96;

        }

        void ChangePlayer()
        {
            if (status.Player == enPlayer.Player1) status.Player = enPlayer.Player2;
            else status.Player = enPlayer.Player1;

            lblTurn.Text = status.Player.ToString();
        }

        bool IsPictureBoxEqual(PictureBox pictureBox1, PictureBox pictureBox2, PictureBox pictureBox3)
        {
            if (((pictureBox1.Tag == pictureBox2.Tag) && (pictureBox1.Tag == pictureBox3.Tag)) && ((string)pictureBox1.Tag != "?"))
            {
                pictureBox1.BackColor = Color.YellowGreen;
                pictureBox2.BackColor = Color.YellowGreen;
                pictureBox3.BackColor = Color.YellowGreen;
                return true;
            }
            return false;
        }

        bool IsWin()
        {

            if (IsPictureBoxEqual(pb11, pb12, pb13)) 
                return true;

            if (IsPictureBoxEqual(pb21, pb22, pb23))
                return true;

            if (IsPictureBoxEqual(pb31, pb32, pb33))
                return true;

            if (IsPictureBoxEqual(pb11, pb21, pb31)) 
                return true;

            if (IsPictureBoxEqual(pb12, pb22, pb32)) 
                return true;

            if (IsPictureBoxEqual(pb13, pb23, pb33)) 
                return true;

            if (IsPictureBoxEqual(pb11, pb22, pb33)) 
                return true;

            if (IsPictureBoxEqual(pb13, pb22, pb31)) 
                return true;

      
            return false;
        }

        void PordDisable()
        {
            pb11.Enabled = false;
            pb12.Enabled = false;
            pb13.Enabled = false;
            pb21.Enabled = false;
            pb22.Enabled = false;
            pb23.Enabled = false;
            pb31.Enabled = false;
            pb32.Enabled = false;
            pb33.Enabled = false;

        }

        void GameOver()
        {
            if (IsWin())
            {
                lblWinner.Text = status.Player.ToString();
                PordDisable();
                MessageBox.Show("game over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
            else if (status.PlayTimes == 9)
            {
                lblWinner.Text = "Draw";
                PordDisable();
                MessageBox.Show("game over", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        void ResetGame()
        {

            pb11.Enabled = true;
            pb11.Image = Resources.question_mark_96;
            pb11.Tag = "?";
            pb11.BackColor = Color.Transparent;

            pb12.Enabled = true;
            pb12.Image = Resources.question_mark_96;
            pb12.Tag = "?";
            pb12.BackColor = Color.Transparent;

            pb13.Enabled = true;
            pb13.Image = Resources.question_mark_96;
            pb13.Tag = "?";
            pb13.BackColor = Color.Transparent;

            pb21.Enabled = true;
            pb21.Image = Resources.question_mark_96;
            pb21.Tag = "?"; 
            pb21.BackColor = Color.Transparent;

            pb22.Enabled = true;
            pb22.Image = Resources.question_mark_96;
            pb22.Tag = "?";
            pb22.BackColor = Color.Transparent;

            pb23.Enabled = true;
            pb23.Image = Resources.question_mark_96;
            pb23.Tag = "?";
            pb23.BackColor = Color.Transparent;

            pb31.Enabled = true;
            pb31.Image = Resources.question_mark_96;
            pb31.Tag = "?";
            pb31.BackColor = Color.Transparent;

            pb32.Enabled = true;
            pb32.Image = Resources.question_mark_96;
            pb32.Tag = "?";
            pb32.BackColor = Color.Transparent;

            pb33.Enabled = true;
            pb33.Image = Resources.question_mark_96;
            pb33.Tag = "?";
            pb33.BackColor = Color.Transparent;

            status.Player = enPlayer.Player1;

            lblWinner.Text = "In Progres";
            lblTurn.Text = status.Player.ToString();

            status.PlayTimes = 0;

        }

        void ChangePicture(PictureBox pictureBox)
        {
            if (status.Player == enPlayer.Player1)
            {
                pictureBox.Image = Resources.X;
                pictureBox.Tag = "X";
                pictureBox.Enabled = false;
            }
            else
            {
                pictureBox.Image = Resources.O;
                pictureBox.Tag = "O";
                pictureBox.Enabled = false;
            }

            status.PlayTimes++;
            GameOver();
            ChangePlayer();
            
        }

        private void FrmTicTacToe_Load(object sender, EventArgs e)
        {

        }

        private void Paint_Form(object sender, PaintEventArgs e)
        {
            Color White = Color.White;

            Pen pen = new Pen(White);
            pen.Width = 10;

            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            e.Graphics.DrawLine(pen, 700, 300, 1150, 300);
            e.Graphics.DrawLine(pen, 700, 450, 1150, 450);
            e.Graphics.DrawLine(pen, 850, 150, 850, 600);
            e.Graphics.DrawLine(pen, 1000, 150, 1000, 600);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            ChangePicture((PictureBox)sender);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ResetGame();
        }
    }
}
