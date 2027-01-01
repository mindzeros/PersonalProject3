using UnityEngine;
using UnityEngine.InputSystem;

namespace CoreLibs.Utilities
{
    public static class Utilites
    {
        public static Vector3 GetMovePosition()
        {
            return Mouse.current.position.ReadValue();
        }
    }
}
