using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentGameObject : MonoBehaviour
{
    private static GameObject instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this.gameObject;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
