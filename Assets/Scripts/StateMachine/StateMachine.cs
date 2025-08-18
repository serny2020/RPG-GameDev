public class StateMachine
{
    public bool canChangeState;
    public EntityState currentState { get; private set; }


    public void Initialize(EntityState startState)
    {
        canChangeState = true;
        currentState = startState;
        currentState.Enter();
    }

    public void ChangeState(EntityState newState)
    {
        if (canChangeState == false)
            return; // prevent state change
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void UpdateActiveState()
    {
        currentState.Update();
    }

    // avoid state change when in dead state
    public void SwitchOffStateMachine()
    {
        canChangeState = false;
    }
}