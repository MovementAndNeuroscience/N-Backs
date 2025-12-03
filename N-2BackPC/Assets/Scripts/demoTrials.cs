using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class demoTrials : MonoBehaviour
{
    private float pausetimer = 0.0f;
    private int stimCounter = 0;
    
    private bool activatePause = false;
    private List<int> stimulusOrder = new List<int>();
    private bool startTrial = true;
    public float percentOfImageShown = 0.0f; 

    public bool allStimGiven = false;
    public int allowedYes = 3;
    public int allowedNo = 7;
    public int totalStim = 12;
    public int nBack = 2;
    public GameObject heart;
    public GameObject VirtualKeyboard;
    public GameObject redCross;
    public GameObject progressSlider;
    public GameObject d_overlay;
    public GameObject l_overlay;


    // Start is called before the first frame update
    void Start()
    {
        stimulusOrder = GetComponent<NBackStimMotor>().RandomizeStimOrder(totalStim, allowedNo, allowedYes, nBack);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(startTrial)
        {
            VirtualKeyboard.GetComponent<TNVirtualKeyboard>().ActivateGameMode();
            GetComponent<FeedbackChanger>().setFeedbackValue(percentOfImageShown);
            progressSlider.SetActive(true);
            startTrial = false;
        }
        
        if (activatePause == false)
        {
            GetComponent<NBackStimMotor>().showStimuli(stimulusOrder[stimCounter], true);
            if (Input.GetKeyDown(KeyCode.L) || (VirtualKeyboard.GetComponent<TNVirtualKeyboard>().GetKey() == "l"))
            {
                activatePause = true;
                FeedbackOnTraining(stimulusOrder, stimCounter, false, nBack);
                l_overlay.SetActive(true);
            }
            if (Input.GetKeyDown(KeyCode.D) || (VirtualKeyboard.GetComponent<TNVirtualKeyboard>().GetKey() == "d"))
            {
                activatePause = true;
                FeedbackOnTraining(stimulusOrder, stimCounter, true, nBack);
                d_overlay.SetActive(true);
            }
            VirtualKeyboard.GetComponent<TNVirtualKeyboard>().SetKey(" ");
        }

        if (activatePause && stimCounter != totalStim)
        {
            GetComponent<NBackStimMotor>().HidAllStimulus();

            pausetimer += Time.fixedDeltaTime;
            if (pausetimer > 0.3)
            {
                l_overlay.SetActive(false);
                d_overlay.SetActive(false);
            }
            if (pausetimer > 1.0)
            {
                heart.SetActive(false);
                redCross.SetActive(false);
            }
                if (pausetimer > 3.0)
            {
                heart.SetActive(false);
                redCross.SetActive(false);
                activatePause = false;
                pausetimer = 0;
                stimCounter++;
                percentOfImageShown = float.Parse(stimCounter.ToString()) / float.Parse((totalStim-1).ToString());
                GetComponent<FeedbackChanger>().setFeedbackValue(percentOfImageShown);
                if (stimCounter == totalStim && activatePause == false)
                {
                    allStimGiven = true;
                    progressSlider.SetActive(false);
                }
            }
        } 
    }
    private void FeedbackOnTraining(List<int> stimulusOrder, int stimCounter, bool dPressed, int nbacks)
    {
        if (stimCounter >= nbacks)
        {
            if(dPressed && stimulusOrder[stimCounter] == stimulusOrder[stimCounter-nbacks])
            {
                heart.SetActive(true); 
            }
            else if (!dPressed && stimulusOrder[stimCounter] != stimulusOrder[stimCounter -nbacks])
            {
                heart.SetActive(true);
            }
            else
            {
                redCross.SetActive(true);
                heart.SetActive(false);
            }
        }
    }
}
