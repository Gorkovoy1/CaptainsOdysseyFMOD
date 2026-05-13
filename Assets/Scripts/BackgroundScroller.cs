using UnityEngine;

public class Background : MonoBehaviour
{
    private float scrollSpeed = -10.0f;
    private float lowerYValue = -20.0f;
    private float upperYValue = 40.0f;


    // Update is called once per frame
    void Update()
    {
        transform.Translate(0f, scrollSpeed * Time.deltaTime, 0f);

        if (transform.position.y <= lowerYValue )

            transform.Translate(0f, upperYValue, 0f);
    }
}
