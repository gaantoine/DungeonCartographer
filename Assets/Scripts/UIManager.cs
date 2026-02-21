using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
//using UnityEditor.SearchService;
//using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    //variable for ActiveText text object in the UI and GameObject in the hierarchy
    public TMP_Text activeText;
    public GameObject activeTextGameObject;
    //variable for DirectionText text object in the UI and GameObject in the hierarchy
    public TMP_Text directionText;
    public GameObject directionTextGameObject;
    //boolean for determining whether or not buttons can be used
    public bool directionButtonsActive = false;
    //variables to hold references to direction buttons and pause button text
    public Button turnLeftButton;
    public Button goStraightButton;
    public Button turnRightButton;
    public Button turnAroundButton;
    public Button undoLastButton;
    public Button undoAllButton;
    public Button chooseDoorButton;
    public Button choosePathButton;
    public Button enterButton;
    public Button pauseButton;
    public TMP_Text pauseButtonText;
    //list variable to hold the lengths of each piece of text added to directionText
    private List<int> directionTextSubstringLengths = new List<int>();
    //variable to hold reference to door selection window
    public GameObject doorSelectionWindow;
    //variables to hold references to door number and door direction dropdowns
    public TMP_Dropdown doorNumberDropdown;
    public TMP_Dropdown doorDirectionDropdown;
    //variables for strings used in door selection window
    private string doorNumber;
    private string doorDirection;
    private string doorSelectionText;
    //variable to hold reference to the path selection window
    public GameObject pathSelectionWindow;
    //variables to hold references to path number and path direction dropdowns
    public TMP_Dropdown pathNumberDropdown;
    public TMP_Dropdown pathDirectionDropdown;
    //variables for strings used in the path selection window
    private string pathNumber;
    private string pathDirection;
    private string pathSelectionText;
    //boolean for tracking pause status
    bool isPaused = false;
    //variable to hold reference to pause text object
    public GameObject pauseText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onEnterButtonClicked()
    {
        /*
        Debug.Log("Enter Button Clicked");
        Debug.Log("Direction Text length is " + directionText.text.Length);
        Debug.Log("There are " + directionTextSubstringLengths.Count + " items in the list");
        Debug.Log("The list contains: ");
        for (int i = 0; i < directionTextSubstringLengths.Count; i++)
        {
            Debug.Log(directionTextSubstringLengths[i]);
        }
        */
    }

    public void onTurnLeftButtonClicked()
    {
        if (directionButtonsActive)
        {
            Debug.Log("Turn Left Button Clicked");
            if (directionText.text == string.Empty)
            {
                Debug.Log("String is empty.  Adding 9 characters");
                directionText.text += "Turn Left";
                directionTextSubstringLengths.Add(9);
            }
            else
            {
                Debug.Log("String is not empty.  Adding 11 characters");
                directionText.text += ", Turn Left";
                directionTextSubstringLengths.Add(11);
            }
        }
    }

    public void onGoStraightButtonClicked()
    {
        if (directionButtonsActive)
        {
            Debug.Log("Go Straight Button Clicked");
            if (directionText.text == string.Empty)
            {
                Debug.Log("String is empty.  Adding 11 characters");
                directionText.text += "Go Straight";
                directionTextSubstringLengths.Add(11);
            }
            else
            {
                Debug.Log("String is not empty.  Adding 13 characters");
                directionText.text += ", Go Straight";
                directionTextSubstringLengths.Add(13);
            }
        }
    }

    public void onTurnRightButtonClicked()
    {
        if (directionButtonsActive)
        {
            Debug.Log("Turn Right Button Clicked");
            if (directionText.text == string.Empty)
            {
                Debug.Log("String is empty.  Adding 10 characters");
                directionText.text += "Turn Right";
                directionTextSubstringLengths.Add(10);
            }
            else
            {
                Debug.Log("String is not empty.  Adding 12 characters");
                directionText.text += ", Turn Right";
                directionTextSubstringLengths.Add(12);
            }
        }
    }

    public void onTurnAroundButtonClicked()
    {
        if (directionButtonsActive)
        {
            Debug.Log("Turn Around Button Clicked");
            if (directionText.text == string.Empty)
            {
                Debug.Log("String is empty.  Adding 11 characters");
                directionText.text += "Turn Around";
                directionTextSubstringLengths.Add(11);
            }
            else
            {
                Debug.Log("String is not empty.  Adding 13 characters");
                directionText.text += ", Turn Around";
                directionTextSubstringLengths.Add(13);
            }
        }
    }

    public void onUndoLastButtonClicked()
    {
        if (directionText.text != string.Empty)
        {
            Debug.Log("Undo Last Button Clicked");
            Debug.Log("Removing " + directionTextSubstringLengths.Last() + " characters");
            directionText.text = directionText.text.Remove(
                directionText.text.Length - directionTextSubstringLengths.Last(),
                directionTextSubstringLengths.Last());
            directionTextSubstringLengths.RemoveAt(directionTextSubstringLengths.Count - 1);
        }
    }

    public void onUndoAllButtonClicked()
    {
        Debug.Log("Undo All Button Clicked");
        directionText.text = string.Empty;
        directionTextSubstringLengths.Clear();
    }

    public void onPauseButtonClicked()
    {
        Debug.Log("Pause Button Clicked");
        if (isPaused == false)
        {
            Time.timeScale = 0;
            isPaused = true;
            activeTextGameObject.SetActive(false);
            directionTextGameObject.SetActive(false);
            pauseText.SetActive(true);
            turnLeftButton.interactable = false;
            goStraightButton.interactable = false;
            turnRightButton.interactable = false;
            turnAroundButton.interactable = false;
            undoLastButton.interactable = false;
            undoAllButton.interactable = false;
            chooseDoorButton.interactable = false;
            choosePathButton.interactable = false;
            enterButton.interactable = false;
            pauseButtonText.text = "Unpause";
}
        else
        {
            Time.timeScale = 1;
            isPaused = false;
            activeTextGameObject.SetActive(true);
            directionTextGameObject.SetActive(true);
            pauseText.SetActive(false);
            turnLeftButton.interactable = true;
            goStraightButton.interactable = true;
            turnRightButton.interactable = true;
            turnAroundButton.interactable = true;
            undoLastButton.interactable = true;
            undoAllButton.interactable = true;
            chooseDoorButton.interactable = true;
            choosePathButton.interactable = true;
            enterButton.interactable = true;
            pauseButtonText.text = "Pause";
        }
    }

    public void onExitButtonClicked()
    {
        Application.Quit();
    }

    public void onRestartButtonClicked()
    {
        SceneManager.LoadScene(0);
    }

    public void onChooseDoorButtonClicked()
    {
        if (directionButtonsActive)
        {
            Debug.Log("Choose Door Button Clicked");
            doorSelectionWindow.SetActive(true);
            setDoorNumberText();
            setDoorDirectionText();
            turnLeftButton.interactable = false;
            goStraightButton.interactable = false;
            turnRightButton.interactable = false;
            turnAroundButton.interactable = false;
            undoLastButton.interactable = false;
            undoAllButton.interactable = false;
            chooseDoorButton.interactable = false;
            choosePathButton.interactable = false;
            enterButton.interactable = false;
        }
    }

    public void onChoosePathButtonClicked()
    {
        if (directionButtonsActive)
        {
            Debug.Log("Choose Path Button Clicked");
            pathSelectionWindow.SetActive(true);
            setPathNumberText();
            setPathDirectionText();
            turnLeftButton.interactable = false;
            goStraightButton.interactable = false;
            turnRightButton.interactable = false;
            turnAroundButton.interactable = false;
            undoLastButton.interactable = false;
            undoAllButton.interactable = false;
            chooseDoorButton.interactable = false;
            choosePathButton.interactable = false;
            enterButton.interactable = false;
        }
    }

    public void setDoorNumberText()
    {
        doorNumber = "";
        doorNumber = doorNumberDropdown.options[doorNumberDropdown.value].text.ToString();
    }

    public void setDoorDirectionText()
    {
        doorDirection = "";
        doorDirection = doorDirectionDropdown.options[doorDirectionDropdown.value].text.ToString();
    }

    public void confirmDoorSelection()
    {
        if (directionText.text == string.Empty)
        {
            doorSelectionText = "Choose Door: " + doorNumber + " on the " + doorDirection;
        }
        else
        {
            doorSelectionText = ", Choose Door: " + doorNumber + " on the " + doorDirection;
        }
        directionText.text += doorSelectionText;
        directionTextSubstringLengths.Add(doorSelectionText.Length);
        doorSelectionWindow.SetActive(false);
        turnLeftButton.interactable = true;
        goStraightButton.interactable = true;
        turnRightButton.interactable = true;
        turnAroundButton.interactable = true;
        undoLastButton.interactable = true;
        undoAllButton.interactable = true;
        chooseDoorButton.interactable = true;
        choosePathButton.interactable = true;
        enterButton.interactable = true;
    }

    public void cancelDoorSelection()
    {
        doorSelectionWindow.SetActive(false);
        turnLeftButton.interactable = true;
        goStraightButton.interactable = true;
        turnRightButton.interactable = true;
        turnAroundButton.interactable = true;
        undoLastButton.interactable = true;
        undoAllButton.interactable = true;
        chooseDoorButton.interactable = true;
        choosePathButton.interactable = true;
        enterButton.interactable = true;
    }

    public void setPathNumberText()
    {
        pathNumber = "";
        pathNumber = pathNumberDropdown.options[pathNumberDropdown.value].text.ToString();
    }

    public void setPathDirectionText()
    {
        pathDirection = "";
        pathDirection = pathDirectionDropdown.options[pathDirectionDropdown.value].text.ToString();
    }

    public void confirmPathSelection()
    {
        if (directionText.text == string.Empty)
        {
            pathSelectionText = "Choose Path: " + pathNumber + " on the " + pathDirection;
        }
        else
        {
            pathSelectionText = ", Choose Path: " + pathNumber + " on the " + pathDirection;
        }
        directionText.text += pathSelectionText;
        directionTextSubstringLengths.Add(pathSelectionText.Length);
        pathSelectionWindow.SetActive(false);
        turnLeftButton.interactable = true;
        goStraightButton.interactable = true;
        turnRightButton.interactable = true;
        turnAroundButton.interactable = true;
        undoLastButton.interactable = true;
        undoAllButton.interactable = true;
        chooseDoorButton.interactable = true;
        choosePathButton.interactable = true;
        enterButton.interactable = true;
    }

    public void cancelPathSelection()
    {
        pathSelectionWindow.SetActive(false);
        turnLeftButton.interactable = true;
        goStraightButton.interactable = true;
        turnRightButton.interactable = true;
        turnAroundButton.interactable = true;
        undoLastButton.interactable = true;
        undoAllButton.interactable = true;
        chooseDoorButton.interactable = true;
        choosePathButton.interactable = true;
        enterButton.interactable = true;
    }
}
