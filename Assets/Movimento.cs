using UnityEngine;

public class Movimento : MonoBehaviour
{
    bool pulando = false;
    int inicioPulo = 0;
    int frameAtual= 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        frameAtual = frameAtual+ 1;

        if (Input.GetKey("d"))
        {
            this.transform.Translate(0.01f, 0, 0);
        }

        if (Input.GetKey("a")) {
            
            this.transform.Translate(-0.01f, 0, 0);
        }
    }
}
