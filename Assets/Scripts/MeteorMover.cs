using UnityEngine;

public class MeteorMover : MonoBehaviour
{
    private float fallSpeed = -12.0f;
    private Rigidbody2D body;


    private void Awake()
    {
       body = GetComponent<Rigidbody2D>(); 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body.linearVelocity = new Vector2 (0f, fallSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
