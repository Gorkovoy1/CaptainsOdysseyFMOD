using System.Collections; //needed for TMPro elements
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem; //needed for player input
using UnityEngine.UI; // needed for UI elements
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{   
        
    public static GameManager instance { get; private set; }

    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject meteorPrefab;
    private float spawnXlimit = 13.0f;
    private float firstSpawn = 1.0f;
    private float repeatingSpawnDelay = 0.5f;
    private int playerScore = 0;
    public int timeScore = 0;
    public GameObject missionCompletePanel;
    public TextMeshProUGUI scoreText, timeScoreText, finalScoreFailed;
    public GameObject announcementPanel;
    public float introDelay = 5f;
    public GameObject missionFailedPanel;
    public GameObject gameOverPanel;
    public GameObject pauseMenuPanel;
    public bool bossStarted = false;
    public int clocks = 5;
    
    
   
    private void Awake()
    {
        if (instance != null & instance != this)
        { 
            Destroy(this);
        }
        else
        {
            instance = this;
        }
    }

    IEnumerator SetGameObjective()

    {
        announcementPanel.SetActive(true);
        yield return new WaitForSeconds(introDelay);
        
        announcementPanel.SetActive(false);
        StartSpawningMeteors();



    }


    void Start()
    {
        Time.timeScale = 1.0f;
        StartCoroutine(SetGameObjective());

        MusicManagerFMOD.instance.PlayMissionMusic();

       
    }

    public void StartSpawningMeteors()
    {
       
        Invoke("Spawn", Random.Range(firstSpawn, repeatingSpawnDelay));

    }

    // Update is called once per frame
    void Update()
    {

        finalScoreFailed.text = timeScore.ToString();
       


        if (pauseMenuPanel.activeInHierarchy)
         announcementPanel.SetActive(false );

        if (!bossStarted && timeScore >= 5)
        {

            StartBoss();
        
        }

        BossIsStillAlive();

    }

    private void Spawn()
    {
      float random = Random.Range(-spawnXlimit, spawnXlimit);
        Vector3 spawnPos = new Vector3(random, transform.position. y, transform.position.z);
        Instantiate(meteorPrefab, spawnPos, Quaternion.identity);
        Invoke("Spawn", Random.Range(firstSpawn, repeatingSpawnDelay));

    }

    private void StartBoss()
    {
        bossStarted = true;
        MusicManagerFMOD.instance.PlayBossMusic();

        CancelInvoke(nameof(Spawn));

        GameObject[] meteors = GameObject.FindGameObjectsWithTag("Meteor");

        foreach (GameObject m in meteors)
        {
            Destroy(m);
        }

       boss.SetActive(true);
       


    }

    public void BossDefeated()
    {

        missionCompletePanel.SetActive(true);
        SoundManagerFMOD.instance.PlayBossDeathSFX();
        MusicManagerFMOD.instance.PlayMissionMusic();
        
        
    
    }

    public void ScoreKeeper()
    {
        playerScore++;// short-hand for: playerScore = playerScore + 1;
        //Debug.Log("Player score = " + playerScore);
        scoreText.text = "Score: " + playerScore.ToString("D3");

        


    }

    public void TimeScoreKeeper()

    {
        
        if (bossStarted)
        {
            timeScore = clocks;

        }

        else
        {
            timeScore++;

        }

        timeScoreText.text = "Time Collected: " + timeScore.ToString("D3");



    }


    public void GameOver()

    { 
        gameOverPanel.gameObject.SetActive(true);

        Time.timeScale = 0;
    
    }

    public void TimeIsUp()
    {
        if (timeScore >= 5 && !bossStarted)
        {
            StartBoss();
            return;
        }
        
        if (timeScore < 5)
        
        {
            missionFailedPanel.SetActive(true);
            Time.timeScale = 0;
            
        }

                   
    }

    public bool TryUseClock()
    {
        Debug.Log("TryUseClock called. bossActive: " + bossStarted + " clocks: " + clocks);
        if (!bossStarted) return false;

        if (clocks > 0)
        {
            clocks--;
            Debug.Log("Clock used!");
            return true;
        }

        return false;
    }

    public void BossIsStillAlive()
    {
        GameObject[] projectiles = GameObject.FindGameObjectsWithTag("Projectile");
        
        if (clocks == 0 && projectiles.Length == 0)
        {
            if (boss != null && boss.GetComponent<BossMovement>().bossHealth > 0 )
            
            
                GameOver();
        
        }
    
    }
    

}
