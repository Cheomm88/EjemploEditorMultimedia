using UnityEngine;

public class StateMenu : IState
{
    void IState.Enter(MenuBehaviour brain)
    {
        //OCutlar todo y mostrar el menú inferior
    }

    void IState.Excecute(MenuBehaviour brain)
    {
        //NADA
    }

    void IState.Exit(MenuBehaviour brain)
    {
        //Cerrar menu inferior.
    }
}
