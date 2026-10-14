using System;
using UnityEngine;

namespace Game.Scripts.Projectiles
{
    public interface IProjectile
    {
        GameObject GameObject { get; }
        void Launch(Vector3 position, Quaternion rotation);
        void SetPoolReleaseAction(Action<IProjectile> returnToPool);
    }
}