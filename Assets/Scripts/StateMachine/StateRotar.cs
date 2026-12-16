using UnityEngine;

public class StateRotar : MonoBehaviour, IState
{
    GameObject selectedObject;
    public void Enter(MenuBehaviour brain)
    {
        brain.HideAll();
    }

    public void Excecute(MenuBehaviour brain)
    {
        //No hemos eleigodo el objeto
        if (selectedObject == null)
        {
            SeleccionarObjeto();
        }
        else
        {
            RotarObjeto();
        }

        SoltarObjeto();
        CheckExit(brain);
    }

    public void Exit(MenuBehaviour brain)
    {
        //Cerrar menu inferior.
 
    }

    void RotarObjeto()
    {
        Vector3 newRotation = selectedObject.transform.eulerAngles;
        newRotation.y -= Input.mousePositionDelta.x * Time.deltaTime * 15f;
        
        selectedObject.transform.eulerAngles = newRotation;
    }


    void SoltarObjeto()
    {
        if (Input.GetMouseButtonUp(0))
        {
            selectedObject = null;
            InfoDetail.Instance.ShowMessage("Clica en un objeto para moverlo o pulsa el suelo para salir.");
        }
    }

    void SeleccionarObjeto()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.tag.Equals("Floor") == false)
                {
                    selectedObject = hit.collider.gameObject;
                    InfoDetail.Instance.ShowMessage("Arrastra mueve el ratón a derecha e izquierda para rotar.");

                }
            }
        }
    }

    void CheckExit(MenuBehaviour brain)
    {
        //Si pulsa el suelo salir del estado.
        if (Input.GetMouseButtonUp(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.tag.Equals("Floor") == true)
                {
                    brain.CambiarEstado(new StateMenu());
                }
            }
        }
    }


}
