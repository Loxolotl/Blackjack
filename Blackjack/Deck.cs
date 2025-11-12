using System;
using System.Collections.Generic;

public enum Suit //enum simbolov kart
{
    spade,
    hearts,
    diamond,
    club
}

public enum Rank //enum vrednosti kart
{
    ace = 1,
    two = 2,
    three = 3,
    four = 4,
    five = 5,
    six = 6,
    seven = 7,
    eight = 8,
    nine = 9,
    ten = 10,
    jack = 11,
    queen = 11,
    king = 11
}

public class Card //razred za posamezno karto, hranimo informacijo o simbolu ter vrednosti.
{
    public Suit Suit { get; private set; }
    public Rank Rank { get; private set; }

    public Card(Suit suit, Rank rank)
    {
        Suit = suit;
        Rank = rank;
    }

    public Image GetCardArt()
    {
        String path = $"cards/{Suit}/{Suit}_{Rank}.png";

        Image art = Image.FromFile(path);
        return art;
    }
}

public class Deck
{
    private Card[] cards;
    private int currentIndex;
    private Random rng = new Random();

    // Gradnik ki automatsko naredi vse karte v kupu.
    public Deck()
    {
        cards = new Card[52];
        int index = 0;

        foreach (Suit suit in Enum.GetValues(typeof(Suit)))
        {
            foreach (Rank rank in Enum.GetValues(typeof(Rank)))
            {
                cards[index++] = new Card(suit, rank);
            }
        }

        currentIndex = 0;
    }

    // Premešamo kup kart, ker vlečemo z vrha
    public void Shuffle()
    {
        for (int i = cards.Length - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }

        currentIndex = 0;
    }

    // Draw: returns next card, throws if empty
    public Card Draw()
    {
        if (currentIndex >= cards.Length)
            throw new InvalidOperationException("The deck is empty.");

        return cards[currentIndex++];
    }
}