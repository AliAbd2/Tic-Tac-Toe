namespace Tic_Tac_Toe
{
    partial class FrmTicTacToe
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
            this.label1 = new System.Windows.Forms.Label();
            this.pb11 = new System.Windows.Forms.PictureBox();
            this.pb12 = new System.Windows.Forms.PictureBox();
            this.pb13 = new System.Windows.Forms.PictureBox();
            this.pb21 = new System.Windows.Forms.PictureBox();
            this.pb31 = new System.Windows.Forms.PictureBox();
            this.pb23 = new System.Windows.Forms.PictureBox();
            this.pb22 = new System.Windows.Forms.PictureBox();
            this.pb32 = new System.Windows.Forms.PictureBox();
            this.pb33 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTurn = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblWinner = new System.Windows.Forms.Label();
            this.btnRestartGame = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pb11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb21)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb31)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb23)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb22)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb32)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb33)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(638, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(555, 64);
            this.label1.TabIndex = 0;
            this.label1.Tag = "1";
            this.label1.Text = "Tic-Tac-Toe Game";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pb11
            // 
            this.pb11.Location = new System.Drawing.Point(727, 169);
            this.pb11.Name = "pb11";
            this.pb11.Size = new System.Drawing.Size(93, 106);
            this.pb11.TabIndex = 1;
            this.pb11.TabStop = false;
            this.pb11.Tag = "?";
            this.pb11.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pb12
            // 
            this.pb12.Location = new System.Drawing.Point(875, 169);
            this.pb12.Name = "pb12";
            this.pb12.Size = new System.Drawing.Size(93, 106);
            this.pb12.TabIndex = 2;
            this.pb12.TabStop = false;
            this.pb12.Tag = "?";
            this.pb12.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pb13
            // 
            this.pb13.Location = new System.Drawing.Point(1024, 169);
            this.pb13.Name = "pb13";
            this.pb13.Size = new System.Drawing.Size(93, 106);
            this.pb13.TabIndex = 3;
            this.pb13.TabStop = false;
            this.pb13.Tag = "?";
            this.pb13.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pb21
            // 
            this.pb21.Location = new System.Drawing.Point(727, 323);
            this.pb21.Name = "pb21";
            this.pb21.Size = new System.Drawing.Size(93, 106);
            this.pb21.TabIndex = 4;
            this.pb21.TabStop = false;
            this.pb21.Tag = "?";
            this.pb21.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pb31
            // 
            this.pb31.Location = new System.Drawing.Point(727, 478);
            this.pb31.Name = "pb31";
            this.pb31.Size = new System.Drawing.Size(93, 106);
            this.pb31.TabIndex = 5;
            this.pb31.TabStop = false;
            this.pb31.Tag = "?";
            this.pb31.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pb23
            // 
            this.pb23.Location = new System.Drawing.Point(1024, 323);
            this.pb23.Name = "pb23";
            this.pb23.Size = new System.Drawing.Size(93, 106);
            this.pb23.TabIndex = 6;
            this.pb23.TabStop = false;
            this.pb23.Tag = "?";
            this.pb23.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pb22
            // 
            this.pb22.Location = new System.Drawing.Point(875, 323);
            this.pb22.Name = "pb22";
            this.pb22.Size = new System.Drawing.Size(93, 106);
            this.pb22.TabIndex = 7;
            this.pb22.TabStop = false;
            this.pb22.Tag = "?";
            this.pb22.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pb32
            // 
            this.pb32.Location = new System.Drawing.Point(875, 478);
            this.pb32.Name = "pb32";
            this.pb32.Size = new System.Drawing.Size(93, 106);
            this.pb32.TabIndex = 8;
            this.pb32.TabStop = false;
            this.pb32.Tag = "?";
            this.pb32.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // pb33
            // 
            this.pb33.Location = new System.Drawing.Point(1024, 478);
            this.pb33.Name = "pb33";
            this.pb33.Size = new System.Drawing.Size(93, 106);
            this.pb33.TabIndex = 9;
            this.pb33.TabStop = false;
            this.pb33.Tag = "?";
            this.pb33.Click += new System.EventHandler(this.PictureBox_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Gold;
            this.label2.Location = new System.Drawing.Point(130, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 75);
            this.label2.TabIndex = 10;
            this.label2.Text = "Turn";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblTurn
            // 
            this.lblTurn.AutoSize = true;
            this.lblTurn.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTurn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblTurn.Location = new System.Drawing.Point(100, 178);
            this.lblTurn.Name = "lblTurn";
            this.lblTurn.Size = new System.Drawing.Size(208, 55);
            this.lblTurn.TabIndex = 11;
            this.lblTurn.Text = "Player 1";
            this.lblTurn.Click += new System.EventHandler(this.label3_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Yellow;
            this.label3.Location = new System.Drawing.Point(81, 250);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(227, 73);
            this.label3.TabIndex = 12;
            this.label3.Text = "winner";
            this.label3.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(400, 507);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "label4";
            // 
            // lblWinner
            // 
            this.lblWinner.Font = new System.Drawing.Font("Microsoft Tai Le", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWinner.ForeColor = System.Drawing.Color.Lime;
            this.lblWinner.Location = new System.Drawing.Point(64, 337);
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.Size = new System.Drawing.Size(267, 70);
            this.lblWinner.TabIndex = 14;
            this.lblWinner.Text = "In progres";
            this.lblWinner.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRestartGame
            // 
            this.btnRestartGame.BackColor = System.Drawing.Color.Black;
            this.btnRestartGame.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.btnRestartGame.Font = new System.Drawing.Font("Microsoft YaHei", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRestartGame.ForeColor = System.Drawing.Color.White;
            this.btnRestartGame.Location = new System.Drawing.Point(75, 444);
            this.btnRestartGame.Name = "btnRestartGame";
            this.btnRestartGame.Size = new System.Drawing.Size(245, 76);
            this.btnRestartGame.TabIndex = 15;
            this.btnRestartGame.Text = "Restart Game";
            this.btnRestartGame.UseVisualStyleBackColor = false;
            this.btnRestartGame.Click += new System.EventHandler(this.button1_Click);
            // 
            // FrmTicTacToe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1385, 704);
            this.Controls.Add(this.pb21);
            this.Controls.Add(this.btnRestartGame);
            this.Controls.Add(this.lblWinner);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblTurn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pb33);
            this.Controls.Add(this.pb32);
            this.Controls.Add(this.pb22);
            this.Controls.Add(this.pb23);
            this.Controls.Add(this.pb31);
            this.Controls.Add(this.pb13);
            this.Controls.Add(this.pb12);
            this.Controls.Add(this.pb11);
            this.Controls.Add(this.label1);
            this.Name = "FrmTicTacToe";
            this.Text = "Tic Tac Toe";
            this.Load += new System.EventHandler(this.FrmTicTacToe_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Paint_Form);
            ((System.ComponentModel.ISupportInitialize)(this.pb11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb21)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb31)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb23)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb22)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb32)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb33)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pb11;
        private System.Windows.Forms.PictureBox pb12;
        private System.Windows.Forms.PictureBox pb13;
        private System.Windows.Forms.PictureBox pb21;
        private System.Windows.Forms.PictureBox pb31;
        private System.Windows.Forms.PictureBox pb23;
        private System.Windows.Forms.PictureBox pb22;
        private System.Windows.Forms.PictureBox pb32;
        private System.Windows.Forms.PictureBox pb33;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTurn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnRestartGame;
        private System.Windows.Forms.Label lblWinner;
    }
}

