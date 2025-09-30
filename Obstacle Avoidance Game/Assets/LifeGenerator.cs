using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeGenerator : MonoBehaviour
{
    public GameObject Life;
    float span = 1.0f;
    float delta = 0;
    int ratio = 2;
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
            int dice = Random.Range(1, 14);
            if (dice <= this.ratio)
            {
                GameObject go = Instantiate(Life) as GameObject;
                int px = Random.Range(-8, 9);
                int py = Random.Range(-3, 4);
                go.transform.position = new Vector3(px, py, 0);
            }
        }
    }
}
