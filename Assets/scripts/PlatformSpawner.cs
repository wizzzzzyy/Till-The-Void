using System.Collections;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public GameObject platform;

    public Transform lastPlatform;
    Vector3 lastpos;
    Vector3 newpos;

    public bool stop;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      lastpos =  lastPlatform.position; 
      StartCoroutine(Spawnplatforms());
      
    }//Start

    void GeneratePos()
    {
        newpos = lastpos;
        int rand = Random.Range(0,2);
        if(rand >0)
        {
        newpos.x += 2f;
        }
        else
    {
       newpos.z += 2f;
    }
    }
    IEnumerator Spawnplatforms()
  {
    while(!stop)
    {
      GeneratePos();
      Instantiate(platform,newpos,Quaternion.identity);
      lastpos = newpos;
       yield return new WaitForSeconds(0.2f); 
    }
  }
}
