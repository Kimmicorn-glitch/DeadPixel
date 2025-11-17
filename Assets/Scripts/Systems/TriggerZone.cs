
using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    public int narratorLineIndex;
    public bool triggerOnce = true;
    private bool hasTriggered = false;
    public NarratorSystem narrator;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && (!hasTriggered || !triggerOnce))
        {
            narrator.Speak(narratorLineIndex);
            hasTriggered = true;
        }
    }
}
