using System;
using System.Collections.Generic;
using System.Text;

namespace Blackjack
{
    internal class Opponent
    {
        private int threshold;
        public bool ShouldHit(int currentScore)
        {
            return currentScore < threshold;
        }

        public int readScore(Board board)
        {
            return board.getScore();
        }

        public Opponent(int threshold)
        {
            this.threshold = threshold;
        }

        public bool hit(Board board, Deck deck) { 
            if (ShouldHit(readScore(board))) {
                board.AddCard(deck.Draw());
                return true;
            }
            else {
                return false;
            }
        }
    }
}
