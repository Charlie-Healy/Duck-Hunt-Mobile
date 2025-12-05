using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class DuckScript : MonoBehaviour
{

    public float speed;
    Vector3 target;

    float activeTime = 10;
    Animator animator;
    SpriteRenderer spriteRenderer;
    Rigidbody2D rb;
    bool isDead;
    bool isStartFalling;

    public AudioClip hitSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

        if (!isDead)
        {
            if (Vector3.Distance(transform.position, target) > 0)
            {
                transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            }
            else
            {
                if (transform.position.x > 8 || transform.position.x <-8 || transform.position.y > 4)
                {
                    Destroy(gameObject);
                }

                SetTarget();

            }

            if (activeTime > 0)
            {
                activeTime -= Time.deltaTime;
            }

            UpdateSprite();
        }
        else
        {
            if (isStartFalling)
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position - transform.up, 10 * Time.deltaTime);
            }
        }

    }

    public void Timeup()
    {
        speed *= 1.2f;
        target = transform.position + new Vector3(0, 20, 0);
    }

    private void OnMouseDown()
    {
        if (!isDead)
        {
            StartCoroutine(Dead());

            // notify GameManager that a duck was hit
            if (GameManager.instance != null)
            {
                GameManager.instance.HitDuck();
            }
        } 
    }

    IEnumerator Dead()
    {
        isDead = true;
        animator.SetTrigger("Die");
        yield return new WaitForSeconds(0.4f);
        isStartFalling = true;

        if(isDead == true)
        {
           AudioSource.PlayClipAtPoint(hitSound, Camera.main.transform.position);
        }
    }

    public void UpdateSprite()
    {
        if ((transform.position.x - target.x > 0))
        {
            transform.localScale = new Vector3(-5f, 5f, 5f);
        }
        else
        {
            transform.localScale = new Vector3(5f, 5f, 5f);
        }

        if (Mathf.Abs(transform.position.x - target.x) < 1)
        {
            animator.SetInteger("Fly", 2);
        }
        else if(Mathf.Abs(transform.position.y - target.y) < 1)
        {
            animator.SetInteger("Fly", 0);
        }
        else
        {
            animator.SetInteger("Fly", 1);
        }


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        SetTarget();
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, target);
    }

    public void SetTarget()
    {
        if(activeTime > 0)
        {
           target = target + new Vector3(Random.Range(-12, 12), Random.Range(-12, 12), 0);
            if (target.x > 8)
            {
                target.x = 8;
            }
            if (target.x < -8)
            {
                target.x = -8;
            }
            if (target.y > 4)
            {
                target.y = 4;
            }
            if (target.y < -2)
            {
                target.y = 2;
            }
        }
    }

}
