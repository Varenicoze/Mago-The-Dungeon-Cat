namespace Game.Scripts.Player
{
    public interface IGroundChecker // проверку земли выносим, ибо solid
    {
        bool IsGrounded { get; }
    }
}