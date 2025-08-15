using System;
using System.Collections.Generic;

static bool IsRevealed(char[] revealed, string secret)
{
    for (int i = 0; i < secret.Length; i++)
        if (revealed[i] != secret[i]) return false;
    return true;
}

string[] words =
{
    "school", "programming", "summer", "holiday", "family",
    "sadness", "friendship", "gratitude", "healing", "therapy"
};

string secret = words[Random.Shared.Next(words.Length)].ToUpperInvariant();
char[] revealed = new char[secret.Length];
for (int i = 0; i < revealed.Length; i++) revealed[i] = '_';

var wrongLetters = new SortedSet<char>();
var guessedLetters = new HashSet<char>();
int guessesLeft = 10;

while (guessesLeft > 0 && !IsRevealed(revealed, secret))
{
    Console.WriteLine("\n=== HANGMAN ===");
    Console.WriteLine($"Word: {string.Join(" ", revealed)}");
    Console.WriteLine($"Wrong letters: {(wrongLetters.Count == 0 ? "(none)" : string.Join(" ", wrongLetters))}");
    Console.WriteLine($"Guesses left: {guessesLeft}");
    Console.Write("Guess a single letter OR the whole word: ");
    string input = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

    if (input.Length == 0)
    {
        Console.WriteLine("Empty guess. Try again.");
        continue;
    }

    if (input.Length > 1)
    {
        if (input == secret)
        {
            for (int i = 0; i < secret.Length; i++) revealed[i] = secret[i];
            break;
        }
        guessesLeft--;
        Console.WriteLine("Nope! That is not the word.");
        continue;
    }

    char guess = input[0];
    if (!char.IsLetter(guess))
    {
        Console.WriteLine("Please enter letters only.");
        continue;
    }

    if (guessedLetters.Contains(guess))
    {
        Console.WriteLine($"You already tried '{guess}'. It doesn't cost a guess.");
        continue;
    }
    guessedLetters.Add(guess);

    bool any = false;
    for (int i = 0; i < secret.Length; i++)
    {
        if (secret[i] == guess)
        {
            revealed[i] = guess;
            any = true;
        }
    }

    if (!any)
    {
        wrongLetters.Add(guess);
        guessesLeft--;
        Console.WriteLine($"No '{guess}' in the word.");
    }
    else
    {
        Console.WriteLine($"Nice! '{guess}' is in the word.");
    }
}

Console.WriteLine("\n=== GAME OVER ===");
if (IsRevealed(revealed, secret))
    Console.WriteLine($"You won! The word was: {secret}");
else
    Console.WriteLine($"You lost. The word was: {secret}");
