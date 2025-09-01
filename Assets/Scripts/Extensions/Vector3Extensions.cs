using UnityEngine;

namespace Extensions
{
    public static class Vector3Extensions
    {
        public static Vector3 ChangeY(this Vector3 pos, float amount)
        {
            pos.y += amount;
            return pos;
        }
    }
}