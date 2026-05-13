using UnityEngine;

public class Explosion : MonoBehaviour

{
    AudioSource source;
    
    public float lifetime = 0.2f;

  
    void Start()
    {
        
        Destroy(gameObject, lifetime);
        
    }

}
