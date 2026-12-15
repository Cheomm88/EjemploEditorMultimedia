using UnityEngine;
using TMPro;
public class InfoDetail : MonoBehaviour
{
    public static InfoDetail Instance { get; private set; }
    [SerializeField]
    private TextMeshProUGUI _textInfo;
    [SerializeField]
    private GameObject _panel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (InfoDetail.Instance == null)
        {
            InfoDetail.Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    public void ShowMessage(string text)
    {
        LeanTween.moveY(_panel, -100f, 0.0f);
        LeanTween.moveY(_panel, 165f, 0.5f);
        _textInfo.text = text;
        _panel.SetActive(true);
    }

    public void HideMessage(float animTime)
    {
        LeanTween.moveY(_panel, -100f, animTime).setOnComplete(() => {

            _panel.SetActive(false);
        });
        
    }
}
