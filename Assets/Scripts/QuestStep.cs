using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class QuestStep : MonoBehaviour
{
    //variables for ActiveText text object in the UI
    private GameObject activeTextObject;
    private TMP_Text activeText;
    //variable to reference Enter button
    private GameObject enterButtonObject;
    private Button enterButton;
    //variable for path to related text file
    private string filePath;
    //variable for display time of the text for each quest step
    public float displayTime;
    //variable for the next Quest Step object to be instantiated
    public GameObject NextQuestStep;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activeTextObject = GameObject.FindGameObjectWithTag("ActiveText");
        activeText = activeTextObject.GetComponent<TMP_Text>();
        enterButtonObject = GameObject.FindGameObjectWithTag("EnterButton");
        enterButton = enterButtonObject.GetComponent<Button>();
        enterButton.onClick.AddListener(setupNextQuestStep);
        //set the filepath to the associated text file based on the name of the game object
        string[] nameSubStrings = gameObject.name.Split('(');
        filePath = Application.streamingAssetsPath + "/" + nameSubStrings[0] + ".txt";
        Debug.Log(filePath);
        //call the coroutine
        StartCoroutine(DisplayNextQuestStep(filePath, displayTime));
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("n"))
        {
            setupNextQuestStep();
        }
    }

    //coroutine to set the text of ActiveText then wait for a specified amount of seconds before triggering another piece of text
    private IEnumerator DisplayNextQuestStep(string inputFilePath, float timeToDisplay)
    {
        List<string> displayTextLines = File.ReadAllLines(inputFilePath).ToList();
        string textToDisplay = string.Empty;
        foreach (string line in displayTextLines)
        {
            textToDisplay += line;
        }
        activeText.text = textToDisplay;
        yield return new WaitForSeconds(timeToDisplay);
        setupNextQuestStep();
    }

    public void setupNextQuestStep()
    {
        Instantiate(NextQuestStep);
        Destroy(gameObject);
    }
}
