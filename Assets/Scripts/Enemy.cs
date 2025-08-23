using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float radius = 0.5f;
    public float nowPosi;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nowPosi = this.transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(transform.position.x, nowPosi + Mathf.PingPong(Time.time/3, 0.3f), transform.position.z);
        // íeÇ∆é©ï™ÇÃè’ìÀîªíË
        foreach (GameObject bullet in GameObject.FindGameObjectsWithTag("Bullet"))
        {
            float distance = Vector3.Distance(transform.position, bullet.transform.position);
            if (distance < radius)
            {
                Destroy(bullet);
                Destroy(gameObject);
            }
        }
    }
}
