using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StoryMachine : MonoBehaviour
{
    public Text inputRequestDisplay;

    public Text storyDisplay;

    public GameObject storyPanel;
    public GameObject inputPanel;

    public string storyPartial;

    public string storyTemplate;

    void Start()
    {
        NewStory();
    }

    public void NewStory()
    {
        TextAsset story = Resources.Load<TextAsset>("StoryTemplate");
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
        storyTemplate = storyTemplate.Remove(0, nextInputIndex+1);
        AskForInput();
    }

    private void AskForInput()
    {
        int endInputIndex = storyTemplate.IndexOf('/');
        string inputRequest = storyTemplate.Remove(endInputIndex);
        inputRequestDisplay.text = "Give me a " + inputRequest + ":";
        storyTemplate = storyTemplate.Remove(0, endInputIndex+1);
    }

    public void AddToStory(string addition)
    {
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
