using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelLoading : MonoBehaviour
{
    public GameObject loadingScene;
    public Slider slider1;
    public void LoadLevel(int sceneInd)
    {
        StartCoroutine(LoadASynchronously(sceneInd));   
    }
    IEnumerator LoadASynchronously(int sceneInd)
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneInd);
        loadingScene.SetActive(true);
        while(!op.isDone)
        {
            float progress = Mathf.Clamp01(op.progress / 0.9f);
            slider1.value = progress;

            yield return null;
        }
    }
}
