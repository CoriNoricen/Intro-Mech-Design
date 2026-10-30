using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Test : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    PlayerManager  charInit;
    IEnumerator Start()
    {

        //have to wait to set playerManager
        SceneManager.LoadScene(1, LoadSceneMode.Additive);

        yield return new WaitForSeconds(1);

        //SceneManager.SetActiveScene(SceneManager.GetSceneAt(1));

        charInit = GameObject.FindFirstObjectByType<PlayerManager>();

        charInit.Test();
    }

}
