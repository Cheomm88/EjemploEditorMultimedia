using UnityEngine;

public interface IState
{
    public void Enter(MenuBehaviour brain);
    public void Excecute(MenuBehaviour brain);
    public void Exit(MenuBehaviour brain);

}
