using UnityEngine;
using System;
using System.Collections.Generic;

public class DogScript : MonoBehaviour
{
    public Vector2 jumpPosition;

    Animator animator;
    bool isDead;
    Vector2 upPos;
    float delay = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector2.Distance(transform.position, jumpPosition) > 0 && !isDead)
        {
            transform.position = Vector2.MoveTowards(transform.position, jumpPosition, 4 * Time.deltaTime);
        }
        else
        {
            animator.SetTrigger("Jump");
            if (!isDead)
            {
                isDead = true;
                Destroy(gameObject, 1f);
                upPos = transform.position + transform.up;
                GameManager.instance.CallCreateDucks();
            }
            if (delay <= 0)
            {
                transform.position = Vector3.Lerp(transform.position, upPos, 10 * Time.deltaTime);
            }
            else
            {
                delay -= Time.deltaTime;   
            }
        }
    }

    /*private void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GameManager.instance.dogMiss.SetActive(true);
        }
    }*/
}
