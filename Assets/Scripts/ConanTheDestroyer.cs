using UnityEngine;

public class ConanTheDestroyer : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    { 
    
        if (other.gameObject.CompareTag("Meteor"))
        {
            Destroy(other.gameObject);

        }

        if (other.gameObject.CompareTag("NegativeDrop"))
        {
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("PositiveDrop"))
        {
            Destroy(other.gameObject);
        }

        if (other.gameObject.CompareTag("Clock"))
        {
            Destroy(other.gameObject);
        }

        

        Debug.Log("Object Destroyed");

    }

}
