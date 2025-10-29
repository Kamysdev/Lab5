using UnityEngine;

public class StateManager : MonoBehaviour
{
    private IState currentState = null;

    public void StartingState(IState state)
    {
        currentState = state;
        state?.Enter();
    }

    public void ChangeState(IState state)
    {
        if (currentState == state) return;

        currentState?.Exit();
        currentState = state;
        currentState?.Enter();
    }

    public void Update()
    {
        currentState?.Update();
    }
}
