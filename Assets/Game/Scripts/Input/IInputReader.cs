using UnityEngine;

public interface IInputReader
{
    Vector2 MoveDirection { get; }
    bool IsAttackRequested { get; }
    bool IsNextRequested { get; }
    bool IsPreviousRequested { get; }

    void ConsumeAttackInput();
}