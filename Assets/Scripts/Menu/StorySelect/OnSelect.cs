using UnityEngine;
using UnityEngine.UI;

public class OnSelect : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject bg;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip navigationSound;
    [SerializeField] Sprite normalImage;
    [SerializeField] Sprite OutlinedImage;
    [SerializeField] Sprite myBgImage;
    [SerializeField] Sprite normalBgImage;

    [Header("Adjustments")]
    [SerializeField] float scale = 1.25f;

    Vector2 InitialScale;
    void Start()
    {
        InitialScale = transform.localScale;
    }
    
    public void onSelection(bool enable)
    {
        transform.localScale = enable ? InitialScale * scale: InitialScale;
        GetComponent<Image>().sprite = enable?OutlinedImage:normalImage;
        bg.GetComponent<Image>().sprite = enable ? myBgImage : normalBgImage;
        if (enable) audioSource.PlayOneShot(navigationSound);
    }
}
