using System.Collections.Generic;
using UnityEngine;

public class SoundScript : MonoBehaviour
{
    public List<AudioClip> audioClips;
    public AudioSource audio_sfx;
    public AudioSource audio_musica;

    public void PlayAudioSalto()
    {
        audio_sfx.PlayOneShot(audioClips[0]);
    }

    public void PlayAudioFruta()
    {
        audio_sfx.PlayOneShot(audioClips[1]);
    }

    public void PlayAudioDano()
    {
        audio_sfx.PlayOneShot(audioClips[2]);
    }

    public void PlayAudioEnemyDestroy()
    {
        audio_sfx.PlayOneShot(audioClips[3]);
    }

    public void PlayAudioPlayerDies()
    {
        audio_sfx.PlayOneShot(audioClips[4]);
    }

    public void PlayAudioTrampolin()
    {
        audio_sfx.PlayOneShot(audioClips[5]);
    }

    public void PlayAudioMeta()
    {
        if (audio_musica != null) audio_musica.Stop();
        audio_sfx.PlayOneShot(audioClips[6]);
    }
    
    public void PlayAudioEnterLevel()
    {
        audio_sfx.PlayOneShot(audioClips[7]);
    }
    public void PlayAudioMoveLevel()
    {
        audio_sfx.PlayOneShot(audioClips[8]);
    }
}