using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateExperiment : MonoBehaviour
{

    public GameObject stimuliController;
    public GameObject VirtualKeyboard;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        VirtualKeyboard.GetComponent<TNVirtualKeyboard>().EnableEnterMode();
        if (Input.GetKeyDown(KeyCode.Return) || VirtualKeyboard.GetComponent<TNVirtualKeyboard>().GetEnter())
        {
            StartCoroutine(DelayBeforePresentation(1.0f));
        }
        
    }
    IEnumerator DelayBeforePresentation(float delay)
    {
        VirtualKeyboard.GetComponent<TNVirtualKeyboard>().EnterReleased();
        yield return new WaitForSeconds(delay);
        stimuliController.SetActive(true);
        this.gameObject.SetActive(false);
    }


}
