using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    public float jumpForce = 680.0f;
    public float walkForec = .0f;
    public float maxWalkSpeed = 2.0f;
    Animator animator;
    public int jumpCount = 2;

    // Start is called before the first frame update    
    void Start()
    {
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.animator = GetComponent<Animator>();

    }
    private void OnCollisionEnter2D(Collision2D col) //바닥에 닿았을 때 점프카운트 초기화.
    {
        jumpCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (jumpCount < 2)
            {
                this.rigid2D.AddForce(transform.up * this.jumpForce);
                this.animator.SetTrigger("Jump Trigger");
                jumpCount++;
            }

        }
        int key = 0;
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;

        float speedx = Mathf.Abs(this.rigid2D.velocity.x);

        if (speedx < this.maxWalkSpeed)
        {
            this.rigid2D.AddForce(transform.right * key * this.walkForec);
        }

        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }
        if (this.rigid2D.velocity.y == 0)
        {
            this.animator.speed = speedx / 2;
        }
        else
        {
            this.animator.speed = 1.0f;
        }
    }
}
