using UnityEngine;

public class StateMover : MonoBehaviour, IState
{
    GameObject followerObject;
    public void Enter(MenuBehaviour brain)
    {
        brain.HideAll();
        InfoDetail.Instance.ShowMessage("Clica en un objeto para moverlo o pulsa el suelo para salir.");
    }

    public void Excecute(MenuBehaviour brain)
    {
        CheckExit(brain);

        //No hemos eleigodo el objeto
        if (followerObject == null)
        {
            SeleccionarObjeto();
        }
        else
        {
            MoverObjeto();
        }

        SoltarObjeto();
    }

    void MoverObjeto()
    {
        if (Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            followerObject.SetActive(false);
            if (Physics.Raycast(ray, out hit))
            {
                followerObject.transform.position = hit.point;
            }
            followerObject.SetActive(true);
        }

    }
    void SoltarObjeto()
    {
        if (Input.GetMouseButtonUp(0))
        {
            followerObject = null;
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
                    followerObject = hit.collider.gameObject;
                    InfoDetail.Instance.ShowMessage("Arrastra el objeto y suelta el click donde quieras dejarlo.");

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
    public void Exit(MenuBehaviour brain)
    {
        //Cerrar menu inferior.
 
    }

   
}
