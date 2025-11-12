namespace Blackjack
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            card7 = new PictureBox();
            card6 = new PictureBox();
            card5 = new PictureBox();
            card4 = new PictureBox();
            card3 = new PictureBox();
            card2 = new PictureBox();
            card1 = new PictureBox();
            pictureBox2 = new PictureBox();
            button1 = new Button();
            panel3 = new Panel();
            eCard1 = new PictureBox();
            eCard2 = new PictureBox();
            eCard3 = new PictureBox();
            eCard4 = new PictureBox();
            eCard5 = new PictureBox();
            eCard6 = new PictureBox();
            eCard7 = new PictureBox();
            score = new Label();
            eScore = new Label();
            button2 = new Button();
            winLoss = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)card7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)card6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)card5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)card4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)card3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)card2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)card1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)eCard1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eCard2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eCard3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eCard4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eCard5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eCard6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)eCard7).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.deck_1;
            pictureBox1.Location = new Point(12, 313);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(152, 206);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(card7);
            panel1.Controls.Add(card6);
            panel1.Controls.Add(card5);
            panel1.Controls.Add(card4);
            panel1.Controls.Add(card3);
            panel1.Controls.Add(card2);
            panel1.Controls.Add(card1);
            panel1.Location = new Point(170, 313);
            panel1.Name = "panel1";
            panel1.Size = new Size(1029, 209);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // card7
            // 
            card7.BackColor = Color.Transparent;
            card7.Image = Properties.Resources.card_slot;
            card7.Location = new Point(885, 3);
            card7.Name = "card7";
            card7.Size = new Size(141, 203);
            card7.SizeMode = PictureBoxSizeMode.Zoom;
            card7.TabIndex = 6;
            card7.TabStop = false;
            // 
            // card6
            // 
            card6.BackColor = Color.Transparent;
            card6.Image = Properties.Resources.card_slot;
            card6.Location = new Point(738, 3);
            card6.Name = "card6";
            card6.Size = new Size(141, 203);
            card6.SizeMode = PictureBoxSizeMode.Zoom;
            card6.TabIndex = 5;
            card6.TabStop = false;
            // 
            // card5
            // 
            card5.BackColor = Color.Transparent;
            card5.Image = Properties.Resources.card_slot;
            card5.Location = new Point(591, 3);
            card5.Name = "card5";
            card5.Size = new Size(141, 203);
            card5.SizeMode = PictureBoxSizeMode.Zoom;
            card5.TabIndex = 4;
            card5.TabStop = false;
            // 
            // card4
            // 
            card4.BackColor = Color.Transparent;
            card4.Image = Properties.Resources.card_slot;
            card4.Location = new Point(444, 3);
            card4.Name = "card4";
            card4.Size = new Size(141, 203);
            card4.SizeMode = PictureBoxSizeMode.Zoom;
            card4.TabIndex = 3;
            card4.TabStop = false;
            // 
            // card3
            // 
            card3.BackColor = Color.Transparent;
            card3.Image = Properties.Resources.card_slot;
            card3.Location = new Point(297, 3);
            card3.Name = "card3";
            card3.Size = new Size(141, 203);
            card3.SizeMode = PictureBoxSizeMode.Zoom;
            card3.TabIndex = 2;
            card3.TabStop = false;
            // 
            // card2
            // 
            card2.BackColor = Color.Transparent;
            card2.Image = Properties.Resources.card_slot;
            card2.Location = new Point(150, 3);
            card2.Name = "card2";
            card2.Size = new Size(141, 203);
            card2.SizeMode = PictureBoxSizeMode.Zoom;
            card2.TabIndex = 1;
            card2.TabStop = false;
            // 
            // card1
            // 
            card1.BackColor = Color.Transparent;
            card1.Image = Properties.Resources.card_slot;
            card1.Location = new Point(3, 3);
            card1.Name = "card1";
            card1.Size = new Size(141, 203);
            card1.SizeMode = PictureBoxSizeMode.Zoom;
            card1.TabIndex = 0;
            card1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.deck_1;
            pictureBox2.Location = new Point(1047, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(152, 209);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // button1
            // 
            button1.Font = new Font("Comic Sans MS", 24F);
            button1.Location = new Point(320, 252);
            button1.Name = "button1";
            button1.Size = new Size(141, 55);
            button1.TabIndex = 4;
            button1.Text = "Hit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(eCard1);
            panel3.Controls.Add(eCard2);
            panel3.Controls.Add(eCard3);
            panel3.Controls.Add(eCard4);
            panel3.Controls.Add(eCard5);
            panel3.Controls.Add(eCard6);
            panel3.Controls.Add(eCard7);
            panel3.Location = new Point(12, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(1029, 209);
            panel3.TabIndex = 7;
            panel3.Paint += panel3_Paint;
            // 
            // eCard1
            // 
            eCard1.BackColor = Color.Transparent;
            eCard1.Image = Properties.Resources.card_slot;
            eCard1.Location = new Point(885, 3);
            eCard1.Name = "eCard1";
            eCard1.Size = new Size(141, 203);
            eCard1.SizeMode = PictureBoxSizeMode.Zoom;
            eCard1.TabIndex = 6;
            eCard1.TabStop = false;
            // 
            // eCard2
            // 
            eCard2.BackColor = Color.Transparent;
            eCard2.Image = Properties.Resources.card_slot;
            eCard2.Location = new Point(738, 3);
            eCard2.Name = "eCard2";
            eCard2.Size = new Size(141, 203);
            eCard2.SizeMode = PictureBoxSizeMode.Zoom;
            eCard2.TabIndex = 5;
            eCard2.TabStop = false;
            // 
            // eCard3
            // 
            eCard3.BackColor = Color.Transparent;
            eCard3.Image = Properties.Resources.card_slot;
            eCard3.Location = new Point(591, 3);
            eCard3.Name = "eCard3";
            eCard3.Size = new Size(141, 203);
            eCard3.SizeMode = PictureBoxSizeMode.Zoom;
            eCard3.TabIndex = 4;
            eCard3.TabStop = false;
            // 
            // eCard4
            // 
            eCard4.BackColor = Color.Transparent;
            eCard4.Image = Properties.Resources.card_slot;
            eCard4.Location = new Point(444, 3);
            eCard4.Name = "eCard4";
            eCard4.Size = new Size(141, 203);
            eCard4.SizeMode = PictureBoxSizeMode.Zoom;
            eCard4.TabIndex = 3;
            eCard4.TabStop = false;
            // 
            // eCard5
            // 
            eCard5.BackColor = Color.Transparent;
            eCard5.Image = Properties.Resources.card_slot;
            eCard5.Location = new Point(297, 3);
            eCard5.Name = "eCard5";
            eCard5.Size = new Size(141, 203);
            eCard5.SizeMode = PictureBoxSizeMode.Zoom;
            eCard5.TabIndex = 2;
            eCard5.TabStop = false;
            // 
            // eCard6
            // 
            eCard6.BackColor = Color.Transparent;
            eCard6.Image = Properties.Resources.card_slot;
            eCard6.Location = new Point(150, 3);
            eCard6.Name = "eCard6";
            eCard6.Size = new Size(141, 203);
            eCard6.SizeMode = PictureBoxSizeMode.Zoom;
            eCard6.TabIndex = 1;
            eCard6.TabStop = false;
            // 
            // eCard7
            // 
            eCard7.BackColor = Color.Transparent;
            eCard7.Image = Properties.Resources.card_slot;
            eCard7.Location = new Point(3, 3);
            eCard7.Name = "eCard7";
            eCard7.Size = new Size(141, 203);
            eCard7.SizeMode = PictureBoxSizeMode.Zoom;
            eCard7.TabIndex = 0;
            eCard7.TabStop = false;
            // 
            // score
            // 
            score.AutoSize = true;
            score.Font = new Font("Comic Sans MS", 22F);
            score.Location = new Point(12, 268);
            score.Name = "score";
            score.Size = new Size(136, 42);
            score.TabIndex = 8;
            score.Text = "Score: 0";
            score.TextAlign = ContentAlignment.MiddleCenter;
            score.Click += score_Click;
            // 
            // eScore
            // 
            eScore.AutoSize = true;
            eScore.Font = new Font("Comic Sans MS", 22F);
            eScore.Location = new Point(1047, 224);
            eScore.Name = "eScore";
            eScore.Size = new Size(136, 42);
            eScore.TabIndex = 9;
            eScore.Text = "Score: 0";
            eScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button2
            // 
            button2.Font = new Font("Comic Sans MS", 24F);
            button2.Location = new Point(761, 252);
            button2.Name = "button2";
            button2.Size = new Size(141, 55);
            button2.TabIndex = 10;
            button2.Text = "Call";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // winLoss
            // 
            winLoss.AutoSize = true;
            winLoss.Font = new Font("Comic Sans MS", 26F);
            winLoss.ImageAlign = ContentAlignment.TopCenter;
            winLoss.Location = new Point(491, 255);
            winLoss.Name = "winLoss";
            winLoss.Size = new Size(242, 49);
            winLoss.TabIndex = 11;
            winLoss.Text = "                      ";
            winLoss.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1211, 546);
            Controls.Add(winLoss);
            Controls.Add(button2);
            Controls.Add(eScore);
            Controls.Add(score);
            Controls.Add(panel3);
            Controls.Add(button1);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            MinimumSize = new Size(800, 585);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)card7).EndInit();
            ((System.ComponentModel.ISupportInitialize)card6).EndInit();
            ((System.ComponentModel.ISupportInitialize)card5).EndInit();
            ((System.ComponentModel.ISupportInitialize)card4).EndInit();
            ((System.ComponentModel.ISupportInitialize)card3).EndInit();
            ((System.ComponentModel.ISupportInitialize)card2).EndInit();
            ((System.ComponentModel.ISupportInitialize)card1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)eCard1).EndInit();
            ((System.ComponentModel.ISupportInitialize)eCard2).EndInit();
            ((System.ComponentModel.ISupportInitialize)eCard3).EndInit();
            ((System.ComponentModel.ISupportInitialize)eCard4).EndInit();
            ((System.ComponentModel.ISupportInitialize)eCard5).EndInit();
            ((System.ComponentModel.ISupportInitialize)eCard6).EndInit();
            ((System.ComponentModel.ISupportInitialize)eCard7).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private PictureBox pictureBox2;
        private PictureBox card3;
        private PictureBox card2;
        private PictureBox card1;
        private Button button1;
        private PictureBox card7;
        private PictureBox card6;
        private PictureBox card5;
        private PictureBox card4;
        private Panel panel3;
        private PictureBox eCard1;
        private PictureBox eCard2;
        private PictureBox eCard3;
        private PictureBox eCard4;
        private PictureBox eCard5;
        private PictureBox eCard6;
        private PictureBox eCard7;
        private Label score;
        private Label eScore;
        private Button button2;
        private Label winLoss;
    }
}
