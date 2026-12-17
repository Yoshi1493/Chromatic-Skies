using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using static CoroutineHelper;

public class LevelLoader : MonoBehaviour
{
    Animator animator;

    IEnumerator sceneTransitionCoroutine;
    public event Action SceneTransitionAction;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
    }

    public void LoadScene(int sceneIndex)
    {
        if (sceneTransitionCoroutine != null)
        {
            StopCoroutine(sceneTransitionCoroutine);
        }

        sceneTransitionCoroutine = RunSceneTransition(sceneIndex);
        StartCoroutine(sceneTransitionCoroutine);
    }

    IEnumerator RunSceneTransition(int sceneIndex)
    {
        animator.SetTrigger("Start");
        SceneTransitionAction?.Invoke();

        yield return null;
        yield return WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);

        if (sceneIndex >= 0)
        {
            SceneManager.LoadScene(sceneIndex);
        }
        else if (sceneIndex == -1)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();        
#endif
        }
    }
}