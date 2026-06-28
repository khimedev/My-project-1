using System;
using UnityEngine;

namespace ScriptableObjects
{
    [CreateAssetMenu(menuName = "AI/Scream Event Channel")]
    public class ScreamEventChannel : ScriptableObject
    {
        public event Action<GameObject, Vector3> OnScream;

        public void Raise(GameObject source, Vector3 position)
        {
            OnScream?.Invoke(source, position);
        }
    }
}