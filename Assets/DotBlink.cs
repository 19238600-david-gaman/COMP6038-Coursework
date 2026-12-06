using UnityEngine;

public class DotBlink : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("Blink", 0.75f, 0.75f);
    }

    // Update is called once per frame
    void Blink()
    {
        GetComponent<UnityEngine.UI.Image>().enabled = !GetComponent<UnityEngine.UI.Image>().enabled;
    }
}
