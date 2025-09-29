using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StoryMachineExtra : MonoBehaviour
{
    public Text inputRequestDisplay;

    public Text storyDisplay;

    public GameObject storyPanel;
    public GameObject inputPanel;

    public string storyPartial;

    public string storyTemplate;

    // Start new //

    public Dictionary<int, string> savedPairs = new();

    private int numToSave = -1;

    // End new //

    public void NewStory(string storyName)
    {
        // Tweak //
        TextAsset story = Resources.Load<TextAsset>("Templates/" + storyName);
        storyTemplate = story.text;
        storyPartial = "";
        inputPanel.SetActive(true);
        storyPanel.SetActive(false);
        ReadRemainingStory();
    }

    private void ReadRemainingStory()
    {
        int nextInputIndex = storyTemplate.IndexOf('/');
        if (nextInputIndex < 0)
        {
            EndStory();
            return;
        }
        storyPartial += storyTemplate.Remove(nextInputIndex);
        storyTemplate = storyTemplate.Remove(0, nextInputIndex + 1);
        AskForInput();
    }

    private void AskForInput()
    {
        int endInputIndex = storyTemplate.IndexOf('/');
        string inputRequest = storyTemplate.Remove(endInputIndex);

        // Start new //
        storyTemplate = storyTemplate.Remove(0, endInputIndex + 1);

        foreach (char inputChar in inputRequest)
        {
            if (Char.IsNumber(inputChar))
            {
                int key = int.Parse(inputChar.ToString());
                if (savedPairs.ContainsKey(key))
                {
                    AddToStory(savedPairs[key]);
                    return;
                }

                numToSave = key;
                
                inputRequest = inputRequest.Replace(inputChar.ToString(), "");
                break;
            }
        }

        inputRequestDisplay.text = "Give me a " + inputRequest + ":";
        // End new //
    }

    public void AddToStory(string addition)
    {
        // Start new //
        if (numToSave != -1)
        {
            savedPairs.Add(numToSave, addition);
            numToSave = -1;
        }
        // End new //

        storyPartial += addition;
        ReadRemainingStory();
    }

    public void EndStory()
    {
        storyPartial += storyTemplate;
        storyDisplay.text = storyPartial;
        inputPanel.SetActive(false);
        storyPanel.SetActive(true);
    }
}


public static class Char
{
    public static bool IsLetter(char input)
    {
        return Alphabet.all.Contains(input);
    }

    public static bool IsNumber(char input)
    {
        return Numeral.all.Contains(input);
    }

    public static class Alphabet
    {
        public readonly static string allLower = Vowel.lower + Consonant.lower;
        public readonly static string allUpper = Vowel.upper + Consonant.upper;
        public readonly static string all = allLower + allUpper;

        public class Vowel
        {
            public readonly static string lower = "aeiou";
            public readonly static string upper = lower.ToUpper();
            public readonly static string all = lower + upper;
        }

        public class Consonant
        {
            public readonly static string lower = "bcdfghjklmnpqrstvwxy";
            public readonly static string upper = lower.ToUpper();
            public readonly static string all = lower + upper;
        }
    }

    public static class Numeral
    {
        public readonly static string all = "0123456789";
    }
}