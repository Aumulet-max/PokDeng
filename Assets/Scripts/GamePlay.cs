using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Card
{
    public enum Suit { Hearts, Diamonds, Clubs, Spades }
    public enum Rank { Ace = 1, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King }

    public Suit suit;
    public Rank rank;
    public Sprite sprite;

    public Card(Suit s, Rank r, Sprite sprite)
    {
        this.suit = s;
        this.rank = r;
        this.sprite = sprite;

    }

    public int GetValue()
    {
        if (rank >= Rank.Jack) return 0;
        return (int)rank;
    }

    public string GetCardName()
    {
        return $"{rank} of {suit}";

    }
}
public class GamePlay : MonoBehaviour
{

    private List<Card> deck = new List<Card>();
    private List<Card> playerHand = new List<Card>();
    private List<Card> dealerHand = new List<Card>();

    [Header("Ui References")]
    public Button butDeal;
    public Image[] imgHands = new Image[4];
    public TextMeshProUGUI txtResult;

    [Header("Card Sprites")]
    public Sprite[] cardSprites = new Sprite[52];
    public Sprite cardBackSprite;

    void CreateDeck()
    {
        deck.Clear();
        for (int suit = 0; suit < 4; suit++)
        {
            for (int rank = 1; rank <= 13; rank++)
            {
                int spriteIndex = suit * 13 + (rank - 1);
                deck.Add(new Card((Card.Suit)suit, (Card.Rank)rank, cardSprites[spriteIndex]));

            }
        }

        void ShuffleDeck()
        {
            for (int i = 0; i < deck.Count; i++)
            {
                Card temp = deck[i];
                int randomIndex = Random.Range(0, deck.Count);
                deck[i] = deck[randomIndex];
                deck[randomIndex] = temp;
            }
        }

        void DealCards()
        {
            playerHand.Clear();
            dealerHand.Clear();

            if (deck.Count > 0)
            {
                for (int i = 0; i < 2; i++)
                {
                    playerHand.Add(deck[0]);
                    imgHands[i].sprite = playerHand[0].sprite;
                    deck.RemoveAt(0);
                }
                for (int i = 0; i < 2; i++)
                {
                    dealerHand.Add(deck[0]);
                    imgHands[i].sprite = dealerHand[0].sprite;
                    deck.RemoveAt(0);
                }
            }

            Debug.Log(playerHand[0].GetCardName() + " " + playerHand[1].GetValue());
            Debug.Log(dealerHand[0].GetCardName() + " " + dealerHand[1].GetValue());

            int playerValue = playerHand[0].GetValue() + playerHand[1].GetValue();
            int dealerValue = dealerHand[0].GetValue() + dealerHand[1].GetValue();

            playerValue = playerValue % 10;
            dealerValue = dealerValue % 10;

            if (playerValue > dealerValue)
            {
                txtResult.text = "Player Wins!";
            }
            else if (playerValue < dealerValue)
            {
                txtResult.text = "Dealer Wins!";
            }
            else
            {
                txtResult.text = "It's a Tie!";
            }

            deck.Clear();
            CreateDeck();
            ShuffleDeck();
        }


        void Start()
        {
            CreateDeck();
            ShuffleDeck();
            butDeal.onClick.AddListener(DealCards);


            /*
            Debug.Log(deck[0].GetCardName() + " " + deck[0].GetValue());
            Debug.Log(deck[23].GetCardName() + " " + deck[23].GetValue());
            Debug.Log(deck[51].GetCardName() + " " + deck[51].GetValue());
            */
        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}

    
