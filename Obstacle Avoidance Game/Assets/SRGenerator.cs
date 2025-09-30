using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SRGenerator : MonoBehaviour
{
    public GameObject spikerightP;
    float span = 1.0f;
    float delta = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;
            GameObject go = Instantiate(spikerightP) as GameObject;
            int py = Random.Range(-3, 5);
            go.transform.position = new Vector3(-9, py, 0);
        }
    }
}
