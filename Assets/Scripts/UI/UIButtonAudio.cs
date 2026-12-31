using UnityEngine;

public class UIButtonAudio : MonoBehaviour
{
    public void PlayClick()
    {
        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
}
