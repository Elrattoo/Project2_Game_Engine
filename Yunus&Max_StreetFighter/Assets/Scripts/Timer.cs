using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
   [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float timeRemaining = 60f;
    // Update is called once per frame
    void Update()
    {

        //Update timer only Secounds
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.Round(timeRemaining).ToString();
        }
        else
        {
            timerText.text = "Time's Up!";
            //Rround Winner
            // Call for next Round
        }

    }
}
