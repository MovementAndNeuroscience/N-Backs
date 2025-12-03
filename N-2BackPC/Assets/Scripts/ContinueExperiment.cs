using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEditor;

public class ContinueExperiment : MonoBehaviour
{
    public GameObject demoSession; 
    public GameObject NormalTrainingSession;
    public GameObject TextAfterTraining;
    public GameObject feedbackText;
    public GameObject virtualKeyboard;

    public GameObject block1;
    public GameObject block2;

    public GameObject star1;
    public GameObject star2;
    public GameObject star3;
    public GameObject star4;
    public GameObject star5;


    public bool block2Included = false;

    private bool enableDemo = true;
    private bool enableTraining = false;
    private bool enableBlock1 = false;
    private bool enableBlock2 = false;
    private List<float> accuracies = new List<float>();
    private int stars = 0;

    private TMP_Text textMP;
    private TMP_Text fbText;

    // Start is called before the first frame update
    void Start()
    {
        textMP = GetComponent<TMP_Text>();
        fbText = feedbackText.GetComponent<TMP_Text>(); 
    }

    // Update is called once per frame
    void Update()
    {

        if (demoSession.GetComponent<demoTrials>().allStimGiven && enableDemo == true)
        {
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().EnableEnterMode();
            PracticeText();
            enableTraining = true;

            if (Input.GetKeyDown(KeyCode.Return) && enableTraining || virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetEnter() && enableTraining)
            {
                StartCoroutine(DelayBeforeTraining(1.0f));
            }
        }

        else if (NormalTrainingSession.GetComponent<NBacktrainingSession>().allStimGiven && enableTraining == true)
        {
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().ActivateGameMode();
            accuracies.Add(NormalTrainingSession.GetComponent<NBackReactionCapture>().GetPercentACC());

            stars = (int)Mathf.Floor(accuracies[0] / 20);
            ActivateStars(stars);

            AfterPracticeText();
            enableBlock1 = true;


            if (Input.GetKeyDown(KeyCode.L) || virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetKey() == "l" && enableBlock1)
            {
                ClearText();
                TextAfterTraining.SetActive(true);
                gameObject.SetActive(false);
                enableTraining = false;
                virtualKeyboard.GetComponent<TNVirtualKeyboard>().SetKey(" ");
            }

            if (Input.GetKeyDown(KeyCode.D) || virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetKey() == "d" && enableTraining)
            {
                StartCoroutine(DelayBeforeSeondTraining(1.0f));
            }
        }
        else if (block1.GetComponent<NBacktrainingSession>().allStimGiven && enableBlock1 == true)
        {
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().EnableEnterMode();
            if (block2Included == false)
            {
                accuracies.Add(block1.GetComponent<NBackReactionCapture>().GetPercentACC());
                if (accuracies[0] < accuracies[1])
                    stars++;
                ActivateStars(stars);

                FinishingTheGameText();
                enableBlock2 = true;

                if (Input.GetKeyDown(KeyCode.Return) && enableBlock2 || virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetEnter() && enableBlock2)
                {
                    ClearText();
                    gameObject.SetActive(false);
                    enableBlock1 = false;
#if UNITY_EDITOR
                    EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
                }
            }
            if (block2Included)
            {
                accuracies.Add(block1.GetComponent<NBackReactionCapture>().GetPercentACC());
                if (accuracies[0] < accuracies[1])
                    stars++;
                ActivateStars(stars);

                AfterBlock1Text();
                enableBlock2 = true;
                if (Input.GetKeyDown(KeyCode.Return) && enableBlock2 || virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetEnter() && enableBlock2)
                {
                    StartCoroutine(DelayBeforeBlock2(1.0f));
                }

            }
        }
        else if (block2.GetComponent<NBacktrainingSession>().allStimGiven && enableBlock2 == true)
        {
            virtualKeyboard.GetComponent<TNVirtualKeyboard>().EnableEnterMode();
            accuracies.Add(block1.GetComponent<NBackReactionCapture>().GetPercentACC());
            if (accuracies[1] < accuracies[2] || accuracies[0] < accuracies[2])
                stars++;
            ActivateStars(stars);

            FinishingTheGameText();
            if (Input.GetKeyDown(KeyCode.Return) && enableBlock2 || virtualKeyboard.GetComponent<TNVirtualKeyboard>().GetEnter() && enableBlock2)
            {
                virtualKeyboard.GetComponent<TNVirtualKeyboard>().EnterReleased();
                ClearText();
                gameObject.SetActive(false);
                enableBlock2 = false;
#if UNITY_EDITOR
                EditorApplication.isPlaying = false;
#elif UNITY_WEBGL
                Application.OpenURL("https://erda.dk/vgrid/N2Back/GameEnd.html");
                Application.Unload();
                
#else
            Application.Quit();
#endif
            }
        }
    }
    IEnumerator DelayBeforeTraining(float delay)
    {
        virtualKeyboard.GetComponent<TNVirtualKeyboard>().EnterReleased(); 
        yield return new WaitForSeconds(delay);
        ClearText();
        NormalTrainingSession.SetActive(true);
        gameObject.SetActive(false);
        enableDemo = false;
    }
    IEnumerator DelayBeforeSeondTraining(float delay)
    {
        virtualKeyboard.GetComponent<TNVirtualKeyboard>().EnterReleased();
        virtualKeyboard.GetComponent<TNVirtualKeyboard>().SetKey(" ");
        yield return new WaitForSeconds(delay);
        ClearText();
        NormalTrainingSession.SetActive(true);
        NormalTrainingSession.GetComponent<NBacktrainingSession>().ResetTraining();
        gameObject.SetActive(false);
        enableTraining = true;
    }
    IEnumerator DelayBeforeBlock2(float delay)
    {
        virtualKeyboard.GetComponent<TNVirtualKeyboard>().EnterReleased();
        yield return new WaitForSeconds(delay);
        ClearText();
        block2.SetActive(true);
        gameObject.SetActive(false);
        enableBlock1 = false;
    }

    private void PracticeText()
    {
        textMP.text = "Pause \nDer er en træningsrunde mere \nGør dig klar \nsvar så hurtigt og præcist du kan \nTryk på <color=green>Enter</color> når du er klar";
    }
    private void AfterPracticeText()
    {
        textMP.text = "Pause \nGodt Gået \nVil du spille en træningsrunde mere? <B>D</B> = ja / <B>L</B> = nej";
    }
    private void AfterBlock1Text()
    {
        textMP.text = "Pause \nGodt Gået \nLad os gør det sammen én gang til.\nTryk på <color=green>Enter</color> for at starte";
    }
    private void FinishingTheGameText()
    {
        textMP.text = "TAK – Nu er du færdig! \nTryk på Enter for at afslutte";
    }
    private void ClearText()
    {
        textMP.text = "";
    }
    private void ActivateStars(int stars)
    {
        switch (stars)
        {
            case 1:
                star1.SetActive(true);
                feedbackText.SetActive(true);
                fbText.text = "Fint arbejde, du har klaret det til 1 stjerne"; 
                break;

            case 2:
                star1.SetActive(true);
                star2.SetActive(true);
                feedbackText.SetActive(true);
                fbText.text = "Flot gjort, du har klaret det til 2 stjerner";
                break;

            case 3:
                star1.SetActive(true);
                star2.SetActive(true);
                star3.SetActive(true);
                feedbackText.SetActive(true);
                fbText.text = "Godt gået du har klaret det til 3 stjerner";
                break;

            case 4:
                star1.SetActive(true);
                star2.SetActive(true);
                star3.SetActive(true);
                star4.SetActive(true);
                feedbackText.SetActive(true);
                fbText.text = "Fantastisk du har klaret det til 4 stjerner";
                break;

            case 5:
                star1.SetActive(true);
                star2.SetActive(true);
                star3.SetActive(true);
                star4.SetActive(true);
                star5.SetActive(true);
                feedbackText.SetActive(true);
                fbText.text = "Fremragende du har klaret det til 5 stjerner";
                break;

            case 0:
                star1.SetActive(false);
                star2.SetActive(false);
                star3.SetActive(false);
                star4.SetActive(false);
                star5.SetActive(false);
                feedbackText.SetActive(false);
                break;

            default:
                star1.SetActive(true);
                star2.SetActive(true);
                star3.SetActive(true);
                star4.SetActive(true);
                star5.SetActive(true);
                break;
        }
    }
}
