using UnityEngine;
using TMPro;
using System.Collections;

public class Countdown : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    [SerializeField] float remainingTime = 99f;
    public float introCountdownDelay;
    private bool isCountingDown = false;
    
    

    private void Start()
    {
        introCountdownDelay = GameManager.instance.introDelay;

        if (introCountdownDelay > 0)
        {
            StartCoroutine(CountdownDelay());

        }

        else
        {
            isCountingDown = true; 
        
        }
    }

    IEnumerator CountdownDelay()
    {

     yield return new WaitForSeconds(introCountdownDelay);

     isCountingDown = true;

        
    }

    void Update()
    {
        if (!isCountingDown) return;
        
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;

            countdownText.text = Mathf.CeilToInt(remainingTime).ToString();

        }

        if (GameManager.instance.timeScore >= 5)
        {
           isCountingDown=false;
        
        }

        if (GameManager.instance.timeScore <= 5 && remainingTime <= 0)
        {
            GameManager.instance.TimeIsUp();
                           
        }
        

        
        
        
    }


 

}
