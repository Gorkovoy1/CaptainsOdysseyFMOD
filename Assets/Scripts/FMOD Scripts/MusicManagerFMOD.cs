using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class MusicManagerFMOD : MonoBehaviour
{
    public static MusicManagerFMOD instance;

    public EventReference menuMusic;
    public EventReference missionMusic;
    public EventReference bossMusic;

    private EventInstance currentMusic;
    public int currentAgeStateMusic;


    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public void PlayMissionMusic()
    {
        
        StopMusic();

        currentMusic = RuntimeManager.CreateInstance(missionMusic);
        currentMusic.start();

    }
    
    
    public void PlayMenuMusic()


    {
        StopMusic();
        currentMusic = RuntimeManager.CreateInstance(menuMusic);
        currentMusic.start();
        
    
    }

    public void PlayBossMusic()
    {
        StopMusic();
        currentMusic = RuntimeManager.CreateInstance(bossMusic);
        currentMusic.start();
    
    }

    public void StopMusic()

    {

        if (currentMusic.isValid())
        {
            currentMusic.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            currentMusic.release();
        }
    
    }

    public void SetAgeState()
    {
        currentAgeStateMusic = Mathf.Clamp(currentAgeStateMusic, 0, 3);

        currentAgeStateMusic = AgeManager.instance.currentAge;

        currentMusic.setParameterByName("AgeStatePitch", currentAgeStateMusic);

        Debug.Log("Music Age State: " + currentAgeStateMusic);
    }




}