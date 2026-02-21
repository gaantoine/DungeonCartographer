using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class AskForDirections : MonoBehaviour
{
    //variables for ActiveText text object in the UI
    private GameObject activeTextObject;
    private TMP_Text activeText;
    //variables for DirectionText text object in the UI
    private GameObject directionTextObject;
    private TMP_Text directionText;
    //variable for path to related text file
    private string filePath;
    //variable for references to UI Manager
    private GameObject uiManagerGameObject;
    private UIManager uiManager;
    //variable to reference Enter button
    private GameObject enterButtonObject;
    private Button enterButton;
    //variable for display time of the text for each quest step
    public float displayTime;
    //variable for correct directions
    public string correctDirections;
    //variable for the next potential Quest Step objects to be instantiated
    public GameObject CorrectDirectionStep;
    public GameObject IncorrectDirectionStep;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activeTextObject = GameObject.FindGameObjectWithTag("ActiveText");
        activeText = activeTextObject.GetComponent<TMP_Text>();
        directionTextObject = GameObject.FindGameObjectWithTag("DirectionText");
        directionText = directionTextObject.GetComponent<TMP_Text>();
        uiManagerGameObject = GameObject.FindGameObjectWithTag("UIManager");
        uiManager = uiManagerGameObject.GetComponent<UIManager>();
        enterButtonObject = GameObject.FindGameObjectWithTag("EnterButton");
        enterButton = enterButtonObject.GetComponent<Button>();
        enterButton.onClick.AddListener(validateAnswer);
        //set the filepath to the associated text file based on the name of the game object
        string[] nameSubStrings = gameObject.name.Split('(');
        filePath = Application.streamingAssetsPath + "/" + nameSubStrings[0] + ".txt";
        Debug.Log(filePath);
        //call the coroutine
        StartCoroutine(PromptForDirections(filePath, displayTime));
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("n"))
        {
            validateAnswer();
        }
    }

    //coroutine to set the text of ActiveText then wait for a specified amount of seconds before triggering another piece of text
    private IEnumerator PromptForDirections(string inputFilePath, float timeToDisplay)
    {
        List<string> displayTextLines = File.ReadAllLines(inputFilePath).ToList();
        string textToDisplay = string.Empty;
        foreach (string line in displayTextLines)
        {
            textToDisplay += line;
        }
        activeText.text = textToDisplay;
        directionText.text = "";
        uiManager.directionButtonsActive = true;
        //directionTextObject.SetActive(true);
        yield return new WaitForSeconds(timeToDisplay);
        validateAnswer();
    }

    public void validateAnswer()
    {
        if (directionText.text == correctDirections)
        {
            Instantiate(CorrectDirectionStep);
        }
        else
        {
            Instantiate(IncorrectDirectionStep);
        }
        uiManager.directionButtonsActive = false;
        //directionTextObject.SetActive(false);
        directionText.text = "";
        Destroy(gameObject);
    }
}
