using UnityEngine;

public class StateMenu : IState
{
    public void Enter(MenuBehaviour brain)
    {
        //OCutlar todo 
        brain.HideAll();
        //Mostrar el menú inferior
        brain.panelMenu.SetActive(true);
    }

    public void Excecute(MenuBehaviour brain)
    {
        //NADA
    }

    public void Exit(MenuBehaviour brain)
    {
        //Cerrar menu inferior.
        brain.panelMenu.SetActive(false);
    }

   
}
