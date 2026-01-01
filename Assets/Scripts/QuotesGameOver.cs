using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class QuotesGameOver : MonoBehaviour
{
    public TextMeshProUGUI quote; //reference to a TMP object
    public string displayQuote; //string variable

    // Start is called before the first frame update
    void Start()
    {
        QuoteList(); //calls the quoteList method
        quote.SetText(displayQuote); //Sets the quote variable to the value of displayQuote
    }

    public void QuoteList()
    {
        string[] quotes = new string[8] { "Git Gud Scrub", "Don't worry, that death was totally from the lag. Not from your own incompetance", "Your Mother is a hampster and your Father smells of elderberries", "Oscar said he'll shoot your dog if you keep dying", "Cheese is defined as a food made from the pressed curds of milk, firm and elastic or soft and semi-liquid in texture", "INSERT DEATH QUOTE HERE - Note: This is intentional and not a placeholder quote.", "There's always a bigger fish - Qui Gon Jinn", "Out of the 8 billion people in the world, there's probably one person worse than you"};
        //Creates an array with a length of 8 and denotes each of the elements
        displayQuote = quotes[Random.Range(0, quotes.Length)];
        //Sets displayQuote to a random element from the Quotes array
    }
}
