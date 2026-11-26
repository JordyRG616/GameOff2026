using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private List<AudioClip> audioClips;
    [Space]
    [SerializeField] private int repeat = 1;
    [SerializeField] private float interval;
    [SerializeField] private bool maxInstance;


    public async void Play()
    {
        if(audioSource.isPlaying && maxInstance)
            return;
        
        if (audioClips.Count > 0)
        {
            var clip = audioClips.GetRandom();
            audioSource.clip = clip;
        }

        if(gameObject.activeInHierarchy)
            StartCoroutine(PlaySound());
    }

    private IEnumerator PlaySound()
    {
        for (int i = 0; i < repeat; i++)
        {
            audioSource.Play();
            
            yield return new WaitForSeconds(interval);
        }
    }
}
