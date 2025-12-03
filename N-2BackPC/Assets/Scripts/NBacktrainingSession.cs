using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class NBacktrainingSession : MonoBehaviour
{
    private float timer = 0.0f;
    private float grandClock = 0.0f;
    
    private int stimCounter = 0;
    
    private bool activatePause = false;
    private string subjectId = "";
    private bool sendfeedback = true;
    private bool recordReaction = true; 
    private List<int> stimulusOrder = new List<int>();
    private bool enableKeyboard = true;
    private bool stimulusOrderChecked = false;
    private float percentOfImageShown = 0.0f;
    private float feedbackTimer = 0.0f; 

    public bool allStimGiven = false;
    public int blockNo = 0;
    public bool enableREDCap = false;
    public bool enableFileSaver = false; 
    public int allowedYes = 6;
    public int allowedNo = 14;
    public int totalStim = 21;
    public int n_backs = 1;
    public GameObject FeedbackHeart;
    public GameObject virtualKeyboard;
    public GameObject redCross; 
    public GameObject progressSlider;
    public GameObject l_overlay;
    public GameObject d_overlay;
    // Start is called before the first frame update
    void Start()
    {
        stimulusOrder = GetComponent<NBackStimMotor>().RandomizeStimOrder(totalStim, allowedNo, allowedYes, n_backs); 
    }

    // Update is called once per frame
    void Update()
    {
        if (stimulusOrderChecked == false)
        {
            while (stimulusOrder.Count == 0)
            {
                stimulusOrder = GetComponent<NBackStimMotor>().RandomizeStimOrder(totalStim, allowedNo, allowedYes, n_backs);
            }
            stimulusOrderChecked = true; 
        }

        if(enableKeyboard)
        {
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().ActivateGameMode();
            GetComponent<FeedbackChanger>().setFeedbackValue(percentOfImageShown);
            progressSlider.SetActive(true);
            enableKeyboard = false;
        }

        timer += Time.deltaTime;
        grandClock += Time.deltaTime;

        if (timer < 0.5f && activatePause == false)
        {
            GetComponent<NBackStimMotor>().showStimuli(stimulusOrder[stimCounter], true);
            activatePause = true;
        }

        if (timer > 0.5f && timer < 3.5f && activatePause)
        {
            GetComponent<NBackStimMotor>().HidAllStimulus();
        }

        if (timer < 3.5f && recordReaction && stimCounter >= n_backs)
        {

            if (blockNo == 1 || blockNo == 0)
            {
                var reactiongiven = GetComponent<NBackReactionCapture>().RecordReaction(stimulusOrder[stimCounter - n_backs], stimulusOrder[stimCounter], timer, blockNo);
                if (reactiongiven)
                {
                    recordReaction = false;
                    feedbackTimer = timer;
                }
            }
            if (blockNo == 2)
            {
                var reactiongiven = GetComponent<NBackReactionCaptureBlock2>().RecordReaction(stimulusOrder[stimCounter - n_backs], stimulusOrder[stimCounter], timer);
                if (reactiongiven)
                {
                    recordReaction = false;
                    feedbackTimer = timer;
                }
            }
        }
        if (timer - feedbackTimer > 0.3)
        {
            l_overlay.SetActive(false);
            d_overlay.SetActive(false);
        }
        // ret så feedback kommer frem 
        if (timer - feedbackTimer > 1.0)
        {
            FeedbackHeart.SetActive(false);
            redCross.SetActive(false);
        }

        if (timer > 3.5f && activatePause && stimCounter != totalStim)
        {
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().SetKey(" ");
            feedbackTimer = 0.0f; 
            activatePause = false;
            timer = 0.0f; 
            recordReaction = true;
            stimCounter++;
            percentOfImageShown = float.Parse(stimCounter.ToString()) / float.Parse((totalStim-1).ToString());
            GetComponent<FeedbackChanger>().setFeedbackValue(percentOfImageShown);
            FeedbackHeart.SetActive(false);
            redCross.SetActive(false);

            if (stimCounter == totalStim)
                timer = 4.0f;
        }
        else if (stimCounter == totalStim && timer > 3.9f && sendfeedback)
        {
            if (blockNo == 1 || blockNo == 0)
            {
                GetComponent<NBackReactionCapture>().CalculateReactionMatrics(totalStim);
                GetComponent<NBackReactionCapture>().SaveAndPublishReactions(subjectId, blockNo, enableREDCap, enableFileSaver);
                allStimGiven = true;
                sendfeedback = false;
                progressSlider.SetActive(false);
            }
            if (blockNo == 2)
            {
                GetComponent<NBackReactionCaptureBlock2>().CalculateReactionMatrics(totalStim);
                GetComponent<NBackReactionCaptureBlock2>().SaveAndPublishReactions(subjectId, blockNo, enableREDCap, enableFileSaver);
                allStimGiven = true;
                sendfeedback = false;
                progressSlider.SetActive(false);
            }

        }
    }
    public void setSubjectID(string subId)
    {
        subjectId = subId;
    }

    public void ResetTraining()
    {
        stimulusOrder.Clear();
        stimCounter = 0;
        allowedNo = 14;
        allowedYes = 6;
        sendfeedback = true;
        timer = 0.0f;
        allStimGiven = false;
        recordReaction = true;
        enableKeyboard = true;
        stimulusOrder = GetComponent<NBackStimMotor>().RandomizeStimOrder(totalStim, allowedNo, allowedYes, n_backs);
    }
}
