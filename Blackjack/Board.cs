using System;
using System.Collections.Generic;
using System.Text;

namespace Blackjack
{
    internal class Board
    {
        private Card[] cards;
        private int index = 0;

        public Board(int capacity = 10)
        {
            cards = new Card[capacity];
        }

        internal void AddCard(Card card)
        {
            cards[index] = card;
            index++;
        }

        internal Card GetCard(int v)
        {
            
            return cards[v];
        }

        internal int getScore()
        {
            int total = 0;
            int aceCount = 0;
            foreach (Card card in cards)
            {
                if (card != null)
                {
                    total += (int)card.Rank;
                    if (card.Rank == Rank.ace)
                    {
                        aceCount++;
                    }
                }
            }
            // Adjust for aces
            while (aceCount > 0 && total + 10 <= 21)
            {
                total += 10;
                aceCount--;
            }
            return total;
        }
    }
}
