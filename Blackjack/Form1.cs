namespace Blackjack
{
    public partial class Form1 : Form
    {

        new Deck player_deck = new Deck();
        new Board player_board = new Board();
        public int player_score = 0;
        public int dealer_score = 0;
        new Deck dealer_deck = new Deck();
        new Board dealer_board = new Board();
        new Opponent dealer = new Opponent(17);

        public Form1()
        {
            InitializeComponent();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (player_board.GetCard(0) != null)
            {
                card1.Image = player_board.GetCard(0).GetCardArt();
            }
            if (player_board.GetCard(1) != null)
            {
                card2.Image = player_board.GetCard(1).GetCardArt();
            }
            if (player_board.GetCard(2) != null)
            {
                card3.Image = player_board.GetCard(2).GetCardArt();
            }
            if (player_board.GetCard(3) != null)
            {
                card4.Image = player_board.GetCard(3).GetCardArt();
            }
            if (player_board.GetCard(4) != null)
            {
                card5.Image = player_board.GetCard(4).GetCardArt();
            }
            if (player_board.GetCard(5) != null)
            {
                card6.Image = player_board.GetCard(5).GetCardArt();
            }
            if (player_board.GetCard(6) != null)
            {
                card7.Image = player_board.GetCard(6).GetCardArt();
            }
            player_board.getScore();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            player_board.AddCard(player_deck.Draw());
            panel1.Invalidate();
            score.Text = "Score: " + player_board.getScore().ToString();
            if (player_board.getScore() > 21)
            {
                winLoss.Text = "You busted!";
                button2.Text = "Restart";
                button1.Enabled = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            player_deck.Shuffle();
            dealer_deck.Shuffle();
        }

        private void score_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (button2.Text == "Restart")
            {
                Application.Restart();
            }
            else
            {
                player_score = player_board.getScore();
                DealerTurn();
            }
        }



        private void determineWinner()
        {

            if (dealer_score > 21 || player_score > dealer_score)
            {
                winLoss.Text = "You win!";
            }
            else if (dealer_score == player_score)
            {
                winLoss.Text = "It's a tie!";
            }
            else
            {
                winLoss.Text = "Dealer wins!";

            }

            button2.Text = "Restart";


        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

            if (dealer_board.GetCard(0) != null)
            {
                eCard1.Image = dealer_board.GetCard(0).GetCardArt();
            }
            if (dealer_board.GetCard(1) != null)
            {
                eCard2.Image = dealer_board.GetCard(1).GetCardArt();
            }
            if (dealer_board.GetCard(2) != null)
            {
                eCard3.Image = dealer_board.GetCard(2).GetCardArt();
            }
            if (dealer_board.GetCard(3) != null)
            {
                eCard4.Image = dealer_board.GetCard(3).GetCardArt();
            }
            if (dealer_board.GetCard(4) != null)
            {
                eCard5.Image = dealer_board.GetCard(4).GetCardArt();
            }
            if (dealer_board.GetCard(5) != null)
            {
                eCard6.Image = dealer_board.GetCard(5).GetCardArt();
            }
            if (dealer_board.GetCard(6) != null)
            {
                eCard7.Image = dealer_board.GetCard(6).GetCardArt();
            }
        }
        private void DealerTurn()
        {
            button1.Enabled = false;
            while (dealer.hit(dealer_board, dealer_deck))
            {
                panel3.Refresh();
                eScore.Text = "Score: " + dealer_board.getScore().ToString();
            }
            
            dealer_score = dealer_board.getScore();
            panel3.Invalidate();
            determineWinner();
        }
    }
}
