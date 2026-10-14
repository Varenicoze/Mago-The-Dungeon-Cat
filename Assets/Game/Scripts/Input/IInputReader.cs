using UnityEngine;

public interface IInputReader
{
    Vector2 Direction { get; }
    bool IsJumpRequested { get; }
    bool IsAttackRequested { get; }
    bool IsNextRequested { get; }
    bool IsPreviousRequested { get; }
}