using UnityEngine;
using UnityEngine.Rendering;

public class StateMenuCrear : MonoBehaviour, IState
{
    GameObject followerObject;
    public void Enter(MenuBehaviour brain)
    {
        brain.HideAll();
        brain.panelCreate.SetActive(true);
    }

    public void Excecute(MenuBehaviour brain)
    {
        //1 comprobar si tenemos objeto seleccionado.
        if (brain.selectedPrefab != null)
        {
            if (followerObject == null)
            {
                followerObject = Instantiate(brain.selectedPrefab);
            }
            else
            {
                //Seguir
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                followerObject.SetActive(false);
                if (Physics.Raycast(ray, out hit)) {
                    followerObject.transform.position = hit.point;
                }
                followerObject.SetActive(true);
            }

            if (followerObject != null && Input.GetMouseButtonDown(0))
            {
                brain.CambiarEstado(new StateMenu());
            }
        }
    }

    public void Exit(MenuBehaviour brain)
    {
        //Cerrar menu inferior.
        brain.selectedPrefab = null;
        brain.HideAll();
 
    }

   
}
