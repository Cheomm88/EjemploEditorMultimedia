using UnityEngine;

public class MenuBehaviour : MonoBehaviour
{
    [SerializeField]
    GameObject panelMenu;

    [SerializeField]
    GameObject panelCreate;

    private void Start()
    {
        InfoDetail.Instance.HideMessage(0.0f);
    }
    public void ClickCrear()
    {
        Debug.Log("Hizo click en crear");
    }
    public void ClickBorrar()
    {
        Debug.Log("Hizo click en borrar");
    }
    public void ClickRotar()
    {
        Debug.Log("Hizo click en rotar");
    }
    public void ClickMover()
    {
        Debug.Log("Hizo click en Mover");
        

    }
}
