using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SGenerator : MonoBehaviour
{
    public GameObject SawP;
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
            int dice = Random.Range(1, 15);
            if(dice <= this.ratio)
            {
                GameObject go = Instantiate(SawP) as GameObject;
                int py = -3;
                go.transform.position = new Vector3(-9, py, 0);
            }
        }
    }
}
