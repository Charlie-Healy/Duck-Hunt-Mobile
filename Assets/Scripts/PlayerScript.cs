using System;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public AudioClip shootSound;
    [SerializeField] public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //this.transform.position = Input.mousePosition;
        Vector3 mousePos = Input.mousePosition;

        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Left Mouse clicked");
            //animator.SetTrigger("Shoot");
            AudioSource.PlayClipAtPoint(shootSound, Camera.main.transform.position);
        }
    }

    public void ShootDog()
    {

    }
}
