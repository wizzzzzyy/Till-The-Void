 using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class Item : MonoBehaviour
{
   public GameObject StarBlast,RubyBlast;
    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0f,100f,0f)*Time.deltaTime);
    }//Update    
     private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if(gameObject.tag == "Star")
            {
                GameManager.instance.GetStar();
                Instantiate(StarBlast,transform.position, Quaternion.identity);
            }
            if(gameObject.tag == "Ruby")
            {
                GameManager.instance.GetRuby();
                Instantiate(RubyBlast,transform.position,Quaternion.identity);
            }
            Destroy(gameObject);
        }
    }
}
