using Unity.Mathematics;
using UnityEngine;

public class platform : MonoBehaviour
{
    public GameObject platformBlast;
    public GameObject Ruby,Star;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         int RandNumber = UnityEngine.Random.Range(1,51);
         Vector3 tempPos = transform.position;
         tempPos.y += 1.2f;
        if(RandNumber<4)
        {
            Instantiate(Star, tempPos,Star.transform.rotation);
        }

        if(RandNumber==7)
        {
            Instantiate(Ruby, tempPos,Ruby.transform.rotation);
        }


    }//Start
    public void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
           Invoke("FallDown",0.2f); 
        }
    }//OnCollisionExit
     void FallDown()
    {   
        Instantiate(platformBlast, transform.position,quaternion.identity);
        GetComponent<Rigidbody>().isKinematic =false;
        Destroy (gameObject,0.5f);
    }
}
