using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadStory : MonoBehaviour
{
    private AudioSource source;
    [SerializeField] AudioClip selectSound;
    private void Start()
    {
        source = GetComponent<AudioSource>();
    }
    public void Sahur()
    {
        source.PlayOneShot(selectSound);
        StartCoroutine(loadSceneAfterDelay("Sahur 1"));
    }
    public void Ballerina()
    {
        source.PlayOneShot(selectSound);
        StartCoroutine(loadSceneAfterDelay("Ballerina 1"));
    }
    public void Trala()
    {
        source.PlayOneShot(selectSound);
        StartCoroutine(loadSceneAfterDelay("Trala 1"));
    }
    public void Garam()
    {
        source.PlayOneShot(selectSound);
        StartCoroutine(loadSceneAfterDelay("Garam 1"));
    }

    IEnumerator loadSceneAfterDelay(string scene)
    {
        yield return new WaitForSeconds(selectSound.length);
        SceneManager.LoadScene(scene);
    }
}
