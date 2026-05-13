using UnityEngine;

public class Meteor : MonoBehaviour
{
   
    public GameObject explosionPrefab;
    public float explosionDuration = 2.0f;


    private void Awake()
    {
       
    }

    public void OnTriggerEnter2D(Collider2D other)
    
    {
        if (other.gameObject.CompareTag("Projectile"))
        { 

           
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            SoundManagerFMOD.instance.PlayExplosionSFX();
            

            Destroy(explosion, explosionDuration);

            Destroy(gameObject);

        }

    }

}
