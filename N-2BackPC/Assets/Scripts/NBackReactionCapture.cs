using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameStatistics
{
    public string rawYesACC;
    public string rawNoACC;
    public string rawTotACC;
    public float percentYesACC;
    public float percentNoACC;
    public float percentTotACC;
    public float meanRTCorrectYes;
    public float meanRTIncorrectYes;
    public float meanRTCorrectNo;
    public float meanRTIncorrectNo;
    public float meanRTtot;
}

public class NBackReactionCapture : MonoBehaviour
{
    public GameObject config;
    public GameObject redcapCom;
    public GameObject feeedbackHeart;
    public GameObject virtualKeyboard;
    public GameObject redCross;
    public GameObject l_overlay;
    public GameObject d_overlay; 
    private int correctYesAnswers = 0;
    private int correctNoAnswers = 0;
    private int incorrectYesAnswers = 0;
    private int incorrectNoAnswers = 0;
    private List<float> msCorrectYesAnswers = new List<float>();
    private List<float> msIncorrectYesAnswers = new List<float>();
    private List<float> msCorrectNoAnswers = new List<float>();
    private List<float> msIncorrectNoAnswers = new List<float>();

    private string rawYesACC = "";
    private string rawNoACC = "";
    private string rawTotACC = "";
    private float percentYesACC = 0.0f;
    private float percentNoACC = 0.0f;
    private float percentTotACC = 0.0f;
    private float meanRTCorrectYes = 0.0f;
    private float meanRTIncorrectYes = 0.0f;
    private float meanRTCorrectNo = 0.0f;
    private float meanRTIncorrectNo = 0.0f;
    private float meanRTtot = 0.0f; 

    public int GetCorrectYesAnswers()
    { return correctYesAnswers; }
    public int GetIncorrectYesAnswers()
    { return incorrectYesAnswers; }
    public int GetCorrectNoAnswers()
    { return correctNoAnswers; }
    public int GetIncorrectNoAnswers()
    { return incorrectNoAnswers; }
    public List<float> GetMsCorrectYesAnswers()
    { return msCorrectYesAnswers; }
    public List<float> GetMsIncorrectYesAnswers()
    { return msIncorrectYesAnswers; }
    public List<float> GetMsCorrectNoAnswers()
    { return msCorrectNoAnswers; }
    public List<float> GetMsIncorrectNoAnswers()
    { return msIncorrectNoAnswers; }
    public float GetPercentACC()
    { return percentTotACC; }

    public bool RecordReaction(int firstStim, int secondStim, float timer, int blockNo)
    {
        if((Input.GetKeyDown(KeyCode.D) && firstStim == secondStim )|| (virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetKey() == "d" && firstStim == secondStim))
        {
            d_overlay.SetActive(true); 
            correctYesAnswers++;
            msCorrectYesAnswers.Add(timer);
            if (blockNo == 0)
            {
                feeedbackHeart.SetActive(true);
                redCross.SetActive(false);
            }
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().SetKey(" ");
            return true;
        }
        else if ((Input.GetKeyDown(KeyCode.D) && firstStim != secondStim )|| (virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetKey() == "d" && firstStim != secondStim))
        {
            d_overlay.SetActive(true);
            incorrectNoAnswers++;
            msIncorrectNoAnswers.Add(timer);
            if(blockNo == 0)
            { 
                feeedbackHeart.SetActive(false);
                redCross.SetActive(true);
            }
            
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().SetKey(" ");
            return true; 
        }
        else if((Input.GetKeyDown(KeyCode.L) && firstStim != secondStim )|| (virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetKey() == "l" && firstStim != secondStim))
        {
            l_overlay.SetActive(true);

            correctNoAnswers++;
            msCorrectNoAnswers.Add(timer);
            if(blockNo == 0)
            {
                feeedbackHeart.SetActive(true);
                redCross.SetActive(false);
            }
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().SetKey(" ");
            return true;
        }
        else if ((Input.GetKeyDown(KeyCode.L) && firstStim == secondStim )|| (virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetKey() == "l" && firstStim == secondStim))
        {
            l_overlay.SetActive(true);

            incorrectYesAnswers++;
            msIncorrectYesAnswers.Add(timer);
            if (blockNo == 0)
            {
                feeedbackHeart.SetActive(false);
                redCross.SetActive(true);
            }
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().SetKey(" ");
            return true;
        }
        return false;
    }
    public void CalculateReactionMatrics(int totalStim)
    {
        var totCorrect = correctYesAnswers + correctNoAnswers;
        var totIncorrect = incorrectYesAnswers + incorrectNoAnswers;
        rawYesACC = "Correct Yes : " + correctYesAnswers + " / Incorrect Yes : " + incorrectYesAnswers;
        rawNoACC = "Correct No : " + correctNoAnswers + " / Incorrect No : " + incorrectNoAnswers;
        rawTotACC = "Correct : " + totCorrect + " / Incorrect : " + totIncorrect;
        var totalYesAnswers = correctYesAnswers + incorrectYesAnswers;
        var totalNoAnswers = correctNoAnswers + incorrectNoAnswers;
        var totalCorrectAnswers = correctYesAnswers + correctNoAnswers;
        
        percentYesACC = ((float)correctYesAnswers / totalYesAnswers) * 100.0f;
        percentNoACC = ((float)correctNoAnswers / totalNoAnswers) * 100.0f;
        percentTotACC = ((float)totalCorrectAnswers / (totalYesAnswers + totalNoAnswers)) * 100.0f;

        float corrYesSum = 0.0f; 
        float corrNoSum = 0.0f;
        float incorrYesSum = 0.0f;
        float incorrNoSum = 0.0f;

        foreach (var reaction in msCorrectYesAnswers)
        {
            corrYesSum += reaction;
            meanRTCorrectYes = corrYesSum / msCorrectYesAnswers.Count;
        }
        foreach (var reaction in msIncorrectYesAnswers)
        {
            incorrYesSum += reaction;
            meanRTIncorrectYes = incorrYesSum / msIncorrectYesAnswers.Count;
        }
        foreach (var reaction in msCorrectNoAnswers)
        {
            corrNoSum += reaction;
            meanRTCorrectNo = corrNoSum / msCorrectNoAnswers.Count;
        }
        foreach (var reaction in msIncorrectNoAnswers)
        {
            incorrNoSum += reaction;
            meanRTIncorrectNo = incorrNoSum / msIncorrectNoAnswers.Count;
        }

        meanRTtot = ((meanRTCorrectYes * msCorrectYesAnswers.Count) + (meanRTIncorrectYes * msIncorrectYesAnswers.Count) + (meanRTCorrectNo * msCorrectNoAnswers.Count) + (meanRTIncorrectNo * msIncorrectNoAnswers.Count)) / (totalNoAnswers + totalYesAnswers); 
    }
    public void SaveAndPublishReactions(string subjectId, int blockNo, bool enableREDCap, bool enableFileSaver)
    {
        if(enableFileSaver)
        {
            GetComponent<FileSaver>().SaveFile(subjectId, blockNo, rawYesACC, rawNoACC, rawTotACC,
            percentYesACC, percentNoACC, percentTotACC, meanRTCorrectYes, meanRTIncorrectYes,
            meanRTCorrectNo, meanRTIncorrectNo, meanRTtot);
        }

        if (enableREDCap)
        {
            var gamestatjson = GameStatToJson(rawYesACC, rawNoACC, rawTotACC,
            percentYesACC, percentNoACC, percentTotACC, meanRTCorrectYes, meanRTIncorrectYes,
            meanRTCorrectNo, meanRTIncorrectNo, meanRTtot);

            int id = int.Parse(subjectId);
            string event_name = "";
            if (blockNo == 0)
            {
                event_name = "training_block_arm_1";
            }
            else if (blockNo == 1)
            {
                event_name = "block1_arm_1";
            }
            else if (blockNo == 2)
            {
                event_name = "block2_arm_1";
            }
            REDCapCommunicator communicator = redcapCom.GetComponent<REDCapCommunicator>();
            string apikey = config.GetComponent<REDCapN2BackKey>().GetApiKey();

            communicator.SendREDCapData(gamestatjson, id, event_name, apikey,
        rawYesACC, rawNoACC, rawTotACC, percentYesACC, percentNoACC, percentTotACC, meanRTCorrectYes,
         meanRTIncorrectYes, meanRTCorrectNo, meanRTIncorrectNo, meanRTtot);

        }
    }



    private string GameStatToJson(string rawYesACC, string rawNoACC, string rawTotACC,
        float percentYesACC, float percentNoACC, float percentTotACC, float meanRTCorrectYes, float meanRTIncorrectYes,
        float meanRTCorrectNo, float meanRTIncorrectNo, float meanRTtot)
    {
        GameStatistics gamestat = new GameStatistics();
        gamestat.rawYesACC = rawYesACC;
        gamestat.rawNoACC = rawNoACC;
        gamestat.rawTotACC = rawTotACC;
        gamestat.percentYesACC = percentYesACC;
        gamestat.percentNoACC = percentNoACC;
        gamestat.percentTotACC = percentTotACC;
        gamestat.meanRTCorrectYes = meanRTCorrectYes;
        gamestat.meanRTIncorrectYes = meanRTIncorrectYes;
        gamestat.meanRTCorrectNo = meanRTCorrectNo;
        gamestat.meanRTIncorrectNo = meanRTIncorrectNo;
        gamestat.meanRTtot = meanRTtot;
        return JsonUtility.ToJson(gamestat); 
    }
}

