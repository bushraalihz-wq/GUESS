using UnityEngine;
using TMPro;

public class Number : MonoBehaviour
{
    int Min = 1;
    int Max = 1000;
    int Guess = 500;

    public TextMeshProUGUI guessText;

    void Start()
    {
        Max = Max + 1;
        UpdateGuessDisplay();
    }

    public void OnPressHigher()
    {
        Min = Guess;
        NextGuess();
    }

    public void OnPressLower()
    {
        Max = Guess;
        NextGuess();
    }

    void NextGuess()
    {
        Guess = (Min + Max) / 2;
        UpdateGuessDisplay();
    }

    void UpdateGuessDisplay()
    {
        guessText.text = Guess.ToString();
    }
}