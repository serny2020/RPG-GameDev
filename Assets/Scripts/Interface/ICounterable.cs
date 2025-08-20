public interface ICounterable
{
    public bool CanBeCountered { get; } // variable used to detected if current object can be counter-attack
    public void HandleCounter();
}