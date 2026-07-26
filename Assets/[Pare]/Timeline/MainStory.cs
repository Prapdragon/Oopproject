using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class MainStory : MonoBehaviour
{
    private void OnEnable()
    {
        //Only specifying the sceneName or sceneBuildIndex will load the Scene with the Single mode
        SceneManager.LoadScene("GameCoverSence2", LoadSceneMode.Single);
    }
}
