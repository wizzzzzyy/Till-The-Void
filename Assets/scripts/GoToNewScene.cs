using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToNewScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("GoToScene" ,8);
    }//Start

    void GoToScene()
    {
        SceneManager.LoadScene("ChooseCar");
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
