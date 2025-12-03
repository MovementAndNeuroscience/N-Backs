using System.Collections.Generic;
using UnityEngine;

public class NBackStimMotor : MonoBehaviour
{
    public GameObject bike;
    public GameObject car;
    public GameObject cloud;
    public GameObject curtlery;
    public GameObject eye;
    public GameObject globe;
    public GameObject headset;
    public GameObject key;
    public GameObject node;
    public GameObject plane; 

    public void HidAllStimulus()
    {
        bike.SetActive(false);
        car.SetActive(false);
        cloud.SetActive(false);
        curtlery.SetActive(false);
        eye.SetActive(false);
        globe.SetActive(false);
        headset.SetActive(false);
        key.SetActive(false);
        node.SetActive(false);
        plane.SetActive(false);
    }

    public void showStimuli(int StimNumber, bool state)
    {
        switch (StimNumber)
        {
            case 1:
                bike.SetActive(state);
                break;
            case 2:
                car.SetActive(state);
                break;
            case 3:
                cloud.SetActive(state);
                break;
            case 4:
                curtlery.SetActive(state);
                break;
            case 5:
                eye.SetActive(state);
                break;
            case 6:
                globe.SetActive(state);
                break;
            case 7:
                headset.SetActive(state);
                break;
            case 8:
                key.SetActive(state);
                break;
            case 9:
                node.SetActive(state);
                break;
            case 10:
                plane.SetActive(state);
                break;
            default:
                break;
        }
    }
    public List<int> RandomizeStimOrder(int totStim, int noMatch, int yesMatch, int nBack)
    {
        int forceYesMatch = Random.Range(3, 6);
        int noMatchesFound = 0; 
        List<int> order = new List<int>();
        for (int i = 0; i < totStim; i++)
        {
            if (i < nBack)
                order.Add(Random.Range(1, 11));
            if (i >= nBack)
            {
                order = FindNextStim(ref noMatch, ref yesMatch, ref noMatchesFound, order, i, nBack, forceYesMatch); 
            }
        }
        return order;
    }

    private static List<int> FindNextStim(ref int noMatch, ref int yesMatch, ref int noMatchesFound, List<int> order, int i,int nBack, int forceYesMatch)
    {
        int nextStim = Random.Range(1, 11);

        if (order[i - nBack] != nextStim && noMatch != 0 && noMatchesFound != forceYesMatch)
        {
            noMatch--;
            noMatchesFound++;
            order.Add(nextStim);
            return order;
        }
        else if (order[i - nBack] == nextStim && yesMatch != 0)
        {
            yesMatch--;
            noMatchesFound = 0; 
            order.Add(nextStim);
            return order;
        }
        else
        {
            order = FindNextStim(ref noMatch, ref yesMatch, ref noMatchesFound,order, i, nBack, forceYesMatch);
            return order;
        }
    }
}
