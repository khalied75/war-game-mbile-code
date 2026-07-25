using UnityEngine;

public class FotsSteps : MonoBehaviour
{
    [SerializeField]
    private AudioSource AudioSource;
    [Header("Footsteps sources")]
    [SerializeField]
    private AudioClip[] audioClips;

    private AudioClip getAudioclip() 
    {
        return audioClips[Random.Range(0,audioClips.Length)]; 
    }

    public void step()
    {
        AudioClip clip = getAudioclip();
        AudioSource.PlayOneShot(clip);
        
    }
}
