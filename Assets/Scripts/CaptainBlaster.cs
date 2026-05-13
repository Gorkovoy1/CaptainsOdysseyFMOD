using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using System.Collections;
using FMODUnity;
using FMOD.Studio;
public class CaptainBlaster : MonoBehaviour

{
    [SerializeField] private GameObject[] projectilePrefabs;
    [SerializeField] private GameObject clockProjectilePrefab;
    public int health = 3;
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;
    public GameObject captainBlaster;
    [SerializeField] private float baseSpeed = 10.0f;
    private float playerSpeed;
    private Vector3 currentPos;
    private float horizontal;
    private float xBoundary = 15.0f;
    private float fireCoolDown = 0.5f;
    private float lastFireTime;
    public GameObject explosionGameOver;

    private SpriteRenderer[] renderers;
    private Color[] originalColors;

    private bool isImmune = false;

    public GameObject sparksPrefab;

    


    private void Awake()
    {
        RefreshRenderers();
  
    }

    public void RefreshRenderers()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>(true);

        originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].color;
     
     }

    public void ActivePulse()
    {
        if (!isImmune)

            StartCoroutine(PulseRoutine());


    }

    IEnumerator PulseRoutine()
    {
        isImmune = true;

        float duration = 7f;
        float timer = 0f;
        

        while (timer < duration)
        {
            foreach (var r in renderers)
                r.color = Color.green;

            yield return new WaitForSeconds(0.1f);

            for (int i = 0; i < renderers.Length; i++)
                renderers[i].color = originalColors[i];

            yield return new WaitForSeconds(0.1f);

            timer += 0.4f;
        }

        isImmune = false;

    }

    public bool IsImmune()

    { 
        return isImmune;
    
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    // Update is called once per frame
    void Update()
    {

        transform.Translate(horizontal * playerSpeed * Time.deltaTime, 0F, 0F);
        //clamp to x boundary
        currentPos = transform.position;
        currentPos.x = Mathf.Clamp(currentPos.x, -xBoundary, xBoundary);
        transform.position = currentPos;


        if (health >= 3)
        {
            heart1.SetActive(true);
            heart2.SetActive(true);
            heart3.SetActive(true);

        }

        if (health == 2)

        {
            heart1.SetActive(false);
            heart2.SetActive(true);
            heart3.SetActive(true);
        }

        if (health == 1)
        {
            heart1.SetActive(false);
            heart2.SetActive(false);
            heart3.SetActive(true);


        }

        if (health <= 0)
        {
            heart1.SetActive(false);
            heart2.SetActive(false);
            heart3.SetActive(false);
        }

        if (health <= 0)

        {
            SoundManagerFMOD.instance.PlayCaptainDeathSFX();    
            captainBlaster.SetActive(false);
            GameManager.instance.GameOver();
            Instantiate(explosionGameOver, transform.position, Quaternion.identity);
        }

        if (GameManager.instance.bossStarted == true)
        {


        }

    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;
     
    }

    public void Fire(InputAction.CallbackContext context)

    {
              
        if ((context.performed) && Time.time >= lastFireTime + fireCoolDown)

        {
            //Debug.Log("just fired a projectule");

            FireProjectile();
            lastFireTime = Time.time;

        }


    }
    private void FireProjectile()
    {

                
        if (GameManager.instance.bossStarted)
        {
            GameManager.instance.TryUseClock();
            GameManager.instance.TimeScoreKeeper();
        }
        int ageIndex = AgeManager.instance.currentAge;

        if (ageIndex < 0 || ageIndex >= projectilePrefabs.Length)
        {
            ageIndex = 2;

        }

        GameObject projectileToSpawn = projectilePrefabs [ageIndex];

        if (GameManager.instance.bossStarted)
        {
            projectileToSpawn = clockProjectilePrefab;
            
        }

       





        Vector3 spawnPos = transform.position;
        spawnPos += new Vector3(0f, 2f, 0f);

        Instantiate(projectileToSpawn, spawnPos, Quaternion.identity);

    }

    private void OnTriggerEnter2D(Collider2D other)

    {
        if (other.gameObject.CompareTag("Meteor"))
        {
           
           TakeDamage(1);
           Destroy(other.gameObject);
           Instantiate(sparksPrefab, transform.position, Quaternion.identity);
           
        }

        if (other.gameObject.CompareTag("Clock"))
        {
            SoundManagerFMOD.instance.PlayClockDropSFX();
            GameManager.instance.TimeScoreKeeper();
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("PositiveDrop"))

        {
            Heal(1);
            if (!isImmune)
            {
                
                AgeManager.instance.AgeUp();
                ActivePulse();

            }
            Destroy(other.gameObject);

        }

        if (other.gameObject.CompareTag("NegativeDrop"))

        {
            Heal(1);

            if (!isImmune)
            {
             
                AgeManager.instance.AgeDown();
                ActivePulse();
            }
            Destroy(other.gameObject);

        }




    }

    void TakeDamage(int damage)
    {
        health -= damage;
        SoundManagerFMOD.instance.PlayCaptainDamageSFX();

    }

    void Heal(int heal)
    { 
        

        if (health >= 3)
            return;

        health += heal;

        SoundManagerFMOD.instance.PlayHealSFX();

        if (health > 3)
            health = 3;
                
        
          

    }

    public void UpdateSpeedFromAge()
    {
        float multiplier = AgeManager.instance.GetSpeedMultiplier();
        playerSpeed = baseSpeed * multiplier;
    }

    


}
