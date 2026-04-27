using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class SelectCar : MonoBehaviour
{
    public static SelectCar instance;
    [SerializeField] Button PrevBtn;
    [SerializeField] Button NextBtn;
    [SerializeField] Button UseBtn;
    [SerializeField] GameObject BuyPanel;

    int Currentcar;
    String OwnCarIndex;
    Color RedColor =new Color(1f,0.1f,0.1f,1f);
    Color GreenColor =new Color(0.5f,1f,0.4f,1f);
    int HaveStars, HaveRuby;
    int CarValue =700;
    [Header("BuyPanel")]
    public Text HaveStarText;
    public Text HaveRubyText;
    public Button BuyCarBtn; 
    public Text NeedMoreText; 
    public Button ClosePanelBtn;
    public Button BuyStars_Ruby_btn;


    private void Awake()
    {
        if(instance=null)
        {
            instance =this;
        }
        ChangeCar(0);
    }//Awake

    private void Start()
    {
        HaveStars = PlayerPrefs.GetInt("TotalStar");
        HaveRuby = PlayerPrefs.GetInt("TotalRuby");
        
    }

    void ChoooseCar(int _index)
    {
        PrevBtn.interactable = (_index!=0);
        NextBtn.interactable = (_index!=transform.childCount-1);
        for (int i = 0; i < transform.childCount; i++)
        {
            string CarNo = "CarNo"+i;
            if(i==0)
            {
                PlayerPrefs.SetInt(CarNo,1);
            }
            transform.GetChild(i).gameObject.SetActive(i == _index);
        }
    
    }

    public void ChangeCar(int _Change)
    {
        Currentcar += _Change;
        ChoooseCar(Currentcar);
        OwnCarIndex ="CarNo"+Currentcar;
        if(PlayerPrefs.GetInt(OwnCarIndex)==1)
        {
            UseBtn.GetComponent<Image>().color = GreenColor;
            UseBtn.GetComponentInChildren<Text>().text = "SELECT";
        }
        else
        {
            UseBtn.GetComponent<Image>().color = RedColor;
            UseBtn.GetComponentInChildren<Text>().text = "BUY";
        }
    }//ChangeCar



    public void USeBtnClick()
    {
        if(PlayerPrefs.GetInt(OwnCarIndex)==1)
        {
            PlayerPrefs.SetInt("SelectCar",Currentcar);
            SceneManager.LoadScene("Level");
        }
        else
        {
            BuyPanel.SetActive(true);

            HaveStarText.text ="YouHave" + HaveStars + "Stars";
            HaveRubyText.text ="YouHave" + HaveRuby + "Ruby";
            
            if(HaveStars<CarValue)
            {
                int NeedStarInt = CarValue - HaveStars;
                BuyCarBtn.interactable = false;
                NeedMoreText.text = NeedStarInt +"More Star Needed";
            }
            else
            {
                 BuyCarBtn.interactable = true;
                 NeedMoreText.text = "Value : "+CarValue+"stars";
            }
            if(HaveRuby<1)
            {
                BuyStars_Ruby_btn.interactable = false;
            }
            
            PrevBtn.interactable = false;
            NextBtn.interactable = false;
            UseBtn.interactable = false;
            
        }
    }//UseBtnClick

    public void ClosePanel()
    {
         BuyPanel.SetActive(false);
         PrevBtn.interactable = true;
         NextBtn.interactable = true;
         UseBtn.interactable = true;
    }

    public void BuyStars()
    {
       HaveRuby += -1;
       HaveStars+= 10;
       PlayerPrefs.SetInt("TotalStar" , HaveStars);
       PlayerPrefs.SetInt("TotalRuby" , HaveRuby); 
       SetText();
    }//BuyStar
    void SetText()
    {
        BuyPanel.SetActive(true);

        HaveStarText.text ="You Have" + HaveStars + "Stars";
        HaveRubyText.text ="You Have" + HaveRuby + "Ruby";   
        if(HaveStars<CarValue)
        {
            int NeedStarInt = CarValue -HaveStars;
            BuyCarBtn.interactable = false;
            NeedMoreText.text = NeedStarInt +"More Star Needed";
        }
        if(HaveRuby<1)
        {
            BuyStars_Ruby_btn.interactable = false;
        }
            
            PrevBtn.interactable = false;
            NextBtn.interactable = false;
            UseBtn.interactable = false;
    }//setText
    public void BuyThisCar()
    {
        PlayerPrefs.SetInt(OwnCarIndex, 1);
        HaveStars -= CarValue;
        PlayerPrefs.SetInt("TotalStar",HaveStars);
        int currentMinOne =Currentcar-1;
        ChangeCar(currentMinOne);
        ClosePanel();
    }//BuyThisCar
}

