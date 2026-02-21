using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Failure : MonoBehaviour
{
    //variables for ActiveText text object in the UI
    private GameObject activeTextObject;
    private TMP_Text activeText;
    //variable for path to related text file
    private string filePath;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        activeTextObject = GameObject.FindGameObjectWithTag("ActiveText");
        activeText = activeTextObject.GetComponent<TMP_Text>();
        //set the filepath to the associated text file based on the name of the game object
        string[] nameSubStrings = gameObject.name.Split('(');
        filePath = Application.streamingAssetsPath + "/" + nameSubStrings[0] + ".txt";
        Debug.Log(filePath);
        //call the coroutine
        StartCoroutine(DisplayFailureResults(filePath, 20.0f));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //coroutine to set the text of ActiveText then wait for a specified amount of seconds before triggering another piece of text
    private IEnumerator DisplayFailureResults(string inputFilePath, float timeToDisplay)
    {
        List<string> displayTextLines = File.ReadAllLines(inputFilePath).ToList();
        string textToDisplay = string.Empty;
        foreach (string line in displayTextLines)
        {
            textToDisplay += line;
        }
        activeText.text = textToDisplay;
        yield return new WaitForSeconds(timeToDisplay);
        Destroy(gameObject);
    }
}
