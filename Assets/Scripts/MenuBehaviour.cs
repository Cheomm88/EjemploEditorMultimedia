using UnityEngine;

public class MenuBehaviour : MonoBehaviour
{
    [SerializeField]
    public GameObject panelMenu;

    [SerializeField]
    public GameObject panelCreate;

    [SerializeField]
    public GameObject panelColors;

    public GameObject selectedPrefab;

    public Material selectedMaterial;

    private IState estadoActual;

    private void Start()
    {
        CambiarEstado(new StateMenu());
    }

    private void Update()
    {
        if (estadoActual != null) {
            estadoActual.Excecute(this);
        }
    }

    public void CambiarEstado(IState estado)
    {
        if (estadoActual != null)
        {
            estado.Exit(this);
        }

        estadoActual = estado;
        estadoActual.Enter(this);
    }


    public void HideAll()
    {
        InfoDetail.Instance.HideNoAnim();
        panelCreate.SetActive(false);
        panelColors.SetActive(false);
        panelMenu.SetActive(false);

    }
    public void ClickCrear()
    {
       CambiarEstado(new StateMenuCrear());
    }
    public void ClickBorrar()
    {
        Debug.Log("Hizo click en borrar");
    }
    public void ClickCustom()
    {
        CambiarEstado(new StateCustom());
    }

    public void ClickRotar()
    {
        CambiarEstado(new StateRotar());
    }
    public void ClickMover()
    {
        CambiarEstado(new StateMover());        
    }

    public void SetPrefab(GameObject prefab)
    { 
        selectedPrefab = prefab; 
    }

    public void SetMaterial(Material mat)
    {
        selectedMaterial = mat;
    }
}
