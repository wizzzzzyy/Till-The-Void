using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class CarAnim : MonoBehaviour
{
    [SerializeField] Vector3 FinalPosition;
    Vector3 InitialPosition;

    public void Awake()
    {
        InitialPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position,FinalPosition,0.8f);
        transform.Rotate(new Vector3(0f,10f,0f)*Time.deltaTime);
    }//Update

    public void OnDisable()
    {
        transform.position = InitialPosition;   
        transform.rotation = quaternion.Euler(0f,180f,0f); 
    }
}
