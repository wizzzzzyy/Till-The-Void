using System;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraFollow : MonoBehaviour
{ 
     public Transform target;
    Vector3 distance;
    public float followSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] [Range(0f,1f)] float lerpTime;
    [SerializeField] Color[] Mycolor;
    int colorIndex =0;
    float change =0;
    int Len;

    
    //Start is Called Before The First Frame Update
    void Start()
    {
        target = GameObject.FindWithTag("Player").transform;
        distance = target.position - transform.position;
        Len =Mycolor.Length;
    }

    // Update is called once per frame
    void Update()
    {
        if(target.position.y>=0)
        {
          Follow();  
        }

        Camera.main.backgroundColor = Color.Lerp(Camera.main.backgroundColor,Mycolor[colorIndex],lerpTime*Time.deltaTime);
        change = Mathf.Lerp(change ,1f ,lerpTime*Time.deltaTime);
        if(change>0.9f)
        {
            change = 0f;
            colorIndex++;
            colorIndex = (colorIndex >= Len) ? 0 : colorIndex;
        }
    }
    void Follow()
    {
        Vector3 currentpos = transform.position;
        Vector3 targetpos = target.position - distance;
        transform.position = Vector3.Lerp(currentpos,targetpos,followSpeed*Time.deltaTime);
    }

}
