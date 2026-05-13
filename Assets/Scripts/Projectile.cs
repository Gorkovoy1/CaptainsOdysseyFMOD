using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Durability Settings")]
    [SerializeField] private int durability = 1;
    [SerializeField] private float destructionDelay = 0.2f;
    public bool isDurableVersion = false;
    private float speed = 15.0f;
    private Rigidbody2D body;
    private Vector2 direction;
    private bool isExpiring = false;
        

    [Header("Drop Settings")]
    public GameObject[] dropPrefabs;
    public float dropChance = 0.4f;

    private void Awake()
    {
        
        body = GetComponent<Rigidbody2D>();
        direction = transform.up;

        if (isDurableVersion)
        {
            durability = 3;
        }

    }

    private void Start()
    {
        body.linearVelocity = direction * speed;
        


    }

    private void OnBecameInvisible()
    {
       
        Destroy(this.gameObject);
        
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (isExpiring) return;
                
        if (other.gameObject.CompareTag("Meteor"))
        {
            // Get exact hit point
            Vector2 hitPoint = other.gameObject.transform.position;

            // Try spawning drop
            TrySpawnDrop(hitPoint);
            
            Destroy(other.gameObject); // meteor
            
            GameManager.instance.ScoreKeeper();

            durability--;

            if (durability <= 0)
            {
                if (isDurableVersion)
                {
                    StartCoroutine(FinalDestruction());

                }

                else
                {
                    Destroy(gameObject);
                    
                }
                
                
            
            }
            
           
        }
    }

    System.Collections.IEnumerator FinalDestruction()
    {
        isExpiring = true;



        body.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = false;

        yield return new WaitForSeconds(destructionDelay);

        Destroy(gameObject);

    }


    void TrySpawnDrop(Vector2 position)
    {
        if (dropPrefabs.Length == 0) return;

        // chance check
        if (Random.value > dropChance) return;

        int index = Random.Range(0, dropPrefabs.Length);

        GameObject drop = Instantiate (dropPrefabs[index], position, Quaternion.identity);

        // optional: small random push (feels nicer)
        Rigidbody2D rb = drop.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.AddForce(Random.insideUnitCircle * 2f, ForceMode2D.Impulse);
        }

        Debug.Log("Spawned drop: " + drop.name);
    }

    

}
