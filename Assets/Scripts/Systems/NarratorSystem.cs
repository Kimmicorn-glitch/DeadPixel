
using UnityEngine;

public class NarratorSystem : MonoBehaviour
{
    public AudioSource voiceSource;
    public AudioClip[] lines;

    public void Speak(int index)
    {
        if (index >= 0 && index < lines.Length)
        {
            voiceSource.clip = lines[index];
            voiceSource.Play();
        }
    }
}
