

using UnityEngine;

namespace Valari.WhackAMole.Interface
{
    public interface IHittable
    {
        void OnHit(Vector3 hitPoint);
    }
}