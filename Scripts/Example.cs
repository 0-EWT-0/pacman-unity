using UnityEngine;

public class Example : MonoBehaviour
{
    void Awake()
    {

    }

    void Start()
    {

    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            this.GetComponent<SpriteRenderer>().color = Color.red;
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            this.GetComponent<SpriteRenderer>().color = Color.green;
        }
    }
}
