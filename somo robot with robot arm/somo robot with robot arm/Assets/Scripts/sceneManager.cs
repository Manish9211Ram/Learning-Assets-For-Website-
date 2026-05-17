using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class sceneManager : MonoBehaviour
{

    public void LoadIndexScene()
    {
        SceneManager.LoadScene(0);
    }

    public void LoadLearnigScene()
    {
        SceneManager.LoadScene(1);
    }
    public void LoadAnimationScene()
    {
        SceneManager.LoadScene(2);
    }
    public void loadTestIndexScene()
    {
        SceneManager.LoadScene(3);
    }

    public void loadAssessmentScene()
    {
        SceneManager.LoadScene(4);
    }
}
