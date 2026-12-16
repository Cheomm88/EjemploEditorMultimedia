using UnityEngine;

public class StateCustom : MonoBehaviour, IState
{
    public void Enter(MenuBehaviour brain)
    {
        brain.HideAll();
        brain.panelColors.SetActive(true);
    }

    public void Excecute(MenuBehaviour brain)
    {
        if (Input.GetMouseButtonUp(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.tag.Equals("Floor") == false)
                {
                    hit.collider.gameObject.GetComponent<MeshRenderer>().material = brain.selectedMaterial;
                }
            }
            else
            {
              //  brain.CambiarEstado(new StateMenu());
            }
        }
    }

    public void Exit(MenuBehaviour brain)
    {
        brain.selectedMaterial = null;
        //Cerrar menu inferior.

    }

   
}
