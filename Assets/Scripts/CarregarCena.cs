using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void Load(string sceneNameToLoad)
    {
        SceneManager.LoadScene(sceneNameToLoad);
    }

}