using UnityEngine;

namespace Portfolio
{
    public interface IMoveable
    {
        void StartMove();
        void Movement(Vector3 destination);
        void EndMove();
    }
}
