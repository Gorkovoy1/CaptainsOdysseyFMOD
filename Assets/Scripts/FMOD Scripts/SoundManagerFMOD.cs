using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class SoundManagerFMOD : MonoBehaviour
{
    public static SoundManagerFMOD instance;
    public EventReference buttonClickSFX;
    public EventReference explosionSFX;
    public EventReference projectileDefaultSFX;
    public EventReference projectileOldSFX;
    public EventReference projectileTeenSFX;
    public EventReference projectileBabySFX;
    public EventReference projectileClockSFX;
    public EventReference healSFX;
    public EventReference clockDropSFX;
    public EventReference captainDeathSFX;
    public EventReference captainDamageSFX;
    public EventReference bossSpawnSFX;
    public EventReference bossDamageSFX;
    public EventReference bossDeathSFX;
    public EventReference rewindSFX;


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

    public void PlayButtonClickSFX()
    {
        RuntimeManager.PlayOneShot(buttonClickSFX);
    }

    public void PlayExplosionSFX()
    {
        RuntimeManager.PlayOneShot(explosionSFX);

    }

    public void PlayProjectileDefaultSFX()
    {
        RuntimeManager.PlayOneShot(projectileDefaultSFX);

    }

    public void PlayProjectileOldSFX()
    {
        RuntimeManager.PlayOneShot(projectileOldSFX);
    }

    public void PlayProjectileTeenSFX()
    {
        RuntimeManager.PlayOneShot(projectileTeenSFX);

    }

    public void PlayProjectileBabySFX()
    {
        RuntimeManager.PlayOneShot(projectileBabySFX);

    }

    public void PlayProjectileClock()
    {
        RuntimeManager.PlayOneShot(projectileClockSFX);
    
    }

    public void PlayHealSFX()

    {
        RuntimeManager.PlayOneShot(healSFX);
    }

    public void PlayClockDropSFX()
    {
        RuntimeManager.PlayOneShot(clockDropSFX);
    
    }

    public void PlayCaptainDeathSFX()

    {
        RuntimeManager.PlayOneShot(captainDeathSFX);
    
    }

    public void PlayCaptainDamageSFX()
    {
        RuntimeManager.PlayOneShot(captainDamageSFX);
    
    }

    public void PlayRewindSFX()
    
    {
        
        RuntimeManager.PlayOneShot(rewindSFX);
    
    }

    public void PlayBossDamageSFX()
    {
        RuntimeManager.PlayOneShot(bossDamageSFX);
    
    }

    public void PlayBossDeathSFX()
    {
        RuntimeManager.PlayOneShot(bossDeathSFX);
    }


}
