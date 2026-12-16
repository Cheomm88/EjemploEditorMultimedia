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
        Debug.Log("Mostrar panel");
        _panel.SetActive(true);

        LeanTween.moveY(_panel, -100f, 0.0f);
        LeanTween.moveY(_panel, 100f, 0.5f);
        _textInfo.text = text;
    }

    public void HideNoAnim()
    {
        _panel.SetActive(false);
    }

    public void HideMessage(float animTime)
    {
        Debug.Log("Mostrar ocultar " + animTime);
        LeanTween.moveY(_panel, -100f, animTime).setOnComplete(() => {

            _panel.SetActive(false);
            Debug.Log("Mostrar desactivar");
        });
        
    }
}
