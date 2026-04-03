using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMainMenu : MonoBehaviour
{
    [SerializeField] KeyCode[] keys = { KeyCode.Escape, KeyCode.JoystickButton1, KeyCode.Mouse1};
    [SerializeField]AudioClip selectSound;
    AudioSource source;

    private void Start()
    {
        source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        foreach (var key in keys)
        {
            if(Input.GetKeyDown(key))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
            }
        }
    }

}
