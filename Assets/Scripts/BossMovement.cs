using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;

public class BossMovement : MonoBehaviour

{
    [SerializeField] private Transform bossPathParent;

    [SerializeField] private Transform[] pointsArray;
    
    [SerializeField] private float bossSpeed;
    
    private int bossPathIndex;

    public int bossHealth = 5;

    public GameObject boss;

    public GameObject explosionPrefab;
    public float explosionDuration = 2.0f;



    private void Awake()
    {
        bossSpeed = 30.0f;
        bossPathIndex = 0;
    }

    void Start()
    {
        transform.position = pointsArray[bossPathIndex].transform.position;
    }


    void Update()
    {
        PathToFollow();

        if (bossHealth <= 0)

        {
           
           GameManager.instance.BossDefeated();
           Destroy(gameObject);
        }



    }

    private void PathToFollow()
    
    {
        transform.position = Vector2.MoveTowards(transform.position, pointsArray[bossPathIndex].transform.position, bossSpeed * Time.deltaTime);

        if (transform.position == pointsArray[bossPathIndex].transform.position)
        {
            bossPathIndex += 1;
        }

        if (bossPathIndex == pointsArray.Length)
        {
            GenerateNewPath();
            bossPathIndex = 0;
        }
              
      
    }

    private void GenerateNewPath()
    {

        foreach (Transform child in bossPathParent)
        
        {
            child.transform.position = new Vector3(Random.Range(-13, 13), Random.Range(3, 6), 0f);
        
        }
    
    
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.activeSelf)
        {
            Destroy(other.gameObject);
            SoundManagerFMOD.instance.PlayExplosionSFX();
            BossTakesDamage();
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(explosion, explosionDuration);
        }
      
    }

    private void BossTakesDamage()

    {
        bossHealth = bossHealth - 1;
        SoundManagerFMOD.instance.PlayBossDamageSFX();
            
    }


}
