using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class PlayerControl : MonoBehaviour
{
    private float speed = 50;
    private float turnspeed = 50;
    public float horizontalinput;
    public float verticalinput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

    }

    // Update is called once per frame
    void Update()
    {
        horizontalinput = Input.GetAxis("Horizontal");
        verticalinput = Input.GetAxis("Vertical");

        transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalinput);
        transform.Rotate(Vector3.up, Time.deltaTime * turnspeed * horizontalinput);
    }
}
