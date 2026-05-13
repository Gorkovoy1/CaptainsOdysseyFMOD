using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class AgeManager : MonoBehaviour

{
    public static AgeManager instance { get; private set; }

    public GameObject[] ageStates;

    public int currentAge = 2;

    public GameObject portraitDefault;
    public GameObject portraitBaby;
    public GameObject portraitOld;
    public GameObject portraitYoung;

    


    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetAge(currentAge);

    }

    private void Update()
    {
        if (currentAge == 2)
        {
            portraitDefault.SetActive(true);
            portraitBaby.SetActive(false);
            portraitOld.SetActive(false);
            portraitYoung.SetActive(false);
            MusicManagerFMOD.instance.SetAgeState();


        }

        if (currentAge == 3)
        {
            portraitOld.SetActive(true);
            portraitDefault.SetActive(false);
            portraitBaby.SetActive(false);
            portraitYoung.SetActive(false);
            MusicManagerFMOD.instance.SetAgeState();
        }

        if (currentAge == 1)
        {
            portraitYoung.SetActive(true);
            portraitBaby.SetActive(false);
            portraitOld.SetActive(false);
            portraitDefault.SetActive(false);
            MusicManagerFMOD.instance.SetAgeState();
        }

        if (currentAge == 0)
        {
            portraitBaby.SetActive(true);
            portraitOld.SetActive(false);
            portraitYoung.SetActive(false);
            portraitDefault.SetActive(false);
            MusicManagerFMOD.instance.SetAgeState();

        }
    }

    void SetAge(int index)
    {
       

       


            index = Mathf.Clamp(index, 0, ageStates.Length - 1);


            for (int i = 0; i < ageStates.Length; i++)
            {

                ageStates[i].SetActive(i == index);

            }

            currentAge = index;

            Object.FindAnyObjectByType<CaptainBlaster>().UpdateSpeedFromAge();

      
        
       
    }

    public void GetCurrentAgeIndex()
    { 
    
    
    }

    public void AgeUp()
    {
        if (currentAge >= 3)
            return;

        else
        {
            SoundManagerFMOD.instance.PlayRewindSFX();
            SetAge(currentAge + 1);

        }
        
    }

    public void AgeDown()
    {
        if (currentAge <= 0)
            return;

        else
        {

            SoundManagerFMOD.instance.PlayRewindSFX();
            SetAge(currentAge - 1);

        }

        
    }


    public float GetSpeedMultiplier()
    {
        switch (currentAge)
        {
            case 0: return 1.9f; // baby
            case 1: return 1.6f; // young
            case 2: return 1.0f; // default
            case 3: return 0.5f; // old (slow)
            default: return 1f;
        }
    }



}






