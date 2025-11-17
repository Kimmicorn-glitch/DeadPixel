
using UnityEngine;
using UnityEngine.SceneManagement;

public class GlitchManager : MonoBehaviour
{
    public float glitchTime = 12f;
    public AudioSource glitchAudio;
    public Animator screenAnimator;

    void Start()
    {
        Invoke("TriggerGlitch", glitchTime);
    }

    void TriggerGlitch()
    {
        glitchAudio.Play();
        screenAnimator.SetTrigger("Glitch");

        Invoke("LoadEnding", 3.5f);
    }

    void LoadEnding()
    {
        SceneManager.LoadScene("GlitchEnding");
    }
}
