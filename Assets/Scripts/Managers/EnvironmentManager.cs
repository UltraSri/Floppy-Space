using Unity.Properties;
using UnityEngine;

public class EnvironmentManager : MonoBehaviour
{
    [System.Serializable]
    public class Environment
    {
        public string environmentName;
        public int scoreRequired;
        public Sprite background;
    }

    [Header("Environment Settings")]
    [SerializeField] private Environment[] environments;

    [Header("References")]
    [SerializeField] private SpriteRenderer backgroundRenderer;
    [SerializeField] private SpriteRenderer nextBackgroundRenderer;

    private int currentEnvironmentIndex = -1;
    [SerializeField] private float transitionDuration = 2f;
    
    private bool isTransitioning;


    private void Update()
    {
        if(ScoreManager.Instance == null)
        return;

        int currentScore = ScoreManager.Instance.Score;

        for(int i = environments.Length - 1; i >= 0; i--)
        {
            if(currentScore >= environments[i].scoreRequired)
            {
                if(currentEnvironmentIndex != i)
                {
                    ChangeEnvironment(i);
                }

                break;
            }
        }
    }

    private void ChangeEnvironment(int index)
    {
        if(isTransitioning)
        return;

        currentEnvironmentIndex = index;
        StartCoroutine(TransitionBackground(index));

        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayEnvironmentMusic(index);
        }
        
        Debug.Log("Environment changed to: " + environments[index].environmentName);
    }

    private System.Collections.IEnumerator TransitionBackground(int index)
    {
        isTransitioning = true;

        nextBackgroundRenderer.sprite = environments[index].background;

        Color nextColor = nextBackgroundRenderer.color;
        nextColor.a = 0f;
        nextBackgroundRenderer.color = nextColor;

        float timer = 0f;

        while(timer < transitionDuration)
        {
            timer += Time.deltaTime;

            float alpha = timer / transitionDuration;

            Color currentColor = backgroundRenderer.color;
            currentColor.a = 1f - alpha;
            backgroundRenderer.color = currentColor;

            nextColor.a = alpha;
            nextBackgroundRenderer.color = nextColor;

            yield return null;
        }

        backgroundRenderer.sprite = nextBackgroundRenderer.sprite;

        Color finalColor = backgroundRenderer.color;
        finalColor.a = 1f;
        backgroundRenderer.color = finalColor;

        nextColor.a = 0f;
        nextBackgroundRenderer.color = nextColor;

        isTransitioning = false;
    }
}