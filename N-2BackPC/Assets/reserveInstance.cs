using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class reserveInstance : MonoBehaviour
{
    public GameObject redcapCommunicator;
    public GameObject config;
    public string event_name;
    public string instrumentName;
    public string redcap_time_fieldName;

    private bool enableTimestamp = true; 
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (enableTimestamp)
        {
            StartCoroutine(SendEntryTimeToREDCapWrapper());
            enableTimestamp = false;
        }

    }

    public IEnumerator SendEntryTimeToREDCapWrapper()
    {
        yield return new WaitForSeconds(0.2f);
            
        var id = int.Parse(redcapCommunicator.GetComponent<REDCapCommunicator>().subject_ID);
        var apikey = config.GetComponent<REDCapN2BackKey>().GetApiKey();
        redcapCommunicator.GetComponent<REDCapCommunicator>().SendEntryTimeToREDCap(id, event_name, apikey, redcap_time_fieldName);
    }
}
