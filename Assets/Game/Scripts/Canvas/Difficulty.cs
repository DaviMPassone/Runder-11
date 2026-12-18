using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.EventSystems;

public class Difficulty : MonoBehaviour
{
    [SerializeField] private Image uiFill;
    [SerializeField] private TextMeshProUGUI uiText;

    public float time;

    public float secToIncreaseDifficulty = 10f;

    public bool Pause;

    private void Start()
    {
        // Being(duration);
    }

    void Update()
    {
        // StartCoroutine(UpdateTimer());
        if (time <= 11 && time >= 0)
        {
            if (!Pause)
            {
                // uiText.text = $"{remainingDuration / 60:00} : {remainingDuration % 60:00}";
                // int min = Mathf.FloorToInt(remainingDuration / 60);
                time += Time.deltaTime * 0.1f;
                // int sec = Mathf.FloorToInt(time % 60);


                int sec = Mathf.FloorToInt(time % 60);
                // int sec = Mathf.FloorToInt(time % 60);


                // int textValue = Mathf.FloorToInt(superSec / secToIncreaseDifficulty);
                uiText.text = string.Format("{0:00}", sec);
                // uiFill.fillAmount = Mathf.InverseLerp(0, time, sec);
                uiFill.fillAmount = Mathf.InverseLerp(0, 11, time);
                // yield return new WaitForSeconds(1f);
            }
            // yield return null;
        }
        OnEnd();
    }

    // private void Being(int Second)
    // {
    //     remainingDuration = Second;
    //     StartCoroutine(UpdateTimer());
    // }

    // private IEnumerator UpdateTimer()
    // {
    //     while (time <= 11 && time >= 0)
    //     {
    //         if (!Pause)
    //         {
    //             // uiText.text = $"{remainingDuration / 60:00} : {remainingDuration % 60:00}";
    //             // int min = Mathf.FloorToInt(remainingDuration / 60);
    //             time += Time.deltaTime;
    //             // int sec = Mathf.FloorToInt(time % 60);
    //             int superSec = Mathf.FloorToInt(time % 60);
    //             // int textValue = Mathf.FloorToInt(superSec / secToIncreaseDifficulty);
    //             uiText.text = string.Format("{0}", superSec);
    //             uiFill.fillAmount = Mathf.InverseLerp(0, time, superSec);
    //             yield return new WaitForSeconds(1f);
    //         }
    //         yield return null;
    //     }
    //     OnEnd();
    // }

    private void OnEnd()
    {
        
    }
}
